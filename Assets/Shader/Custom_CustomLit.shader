Shader "Custom/CustomLit" {
	Properties {
		_WorkflowMode ("WorkflowMode", Float) = 1
		_BaseMap ("Albedo", 2D) = "white" {}
		_BaseColor ("Color", Vector) = (1,1,1,1)
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_FaderCutoff ("Fader Cutoff", Range(0, 1)) = 0
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		_SmoothnessTextureChannel ("Smoothness texture channel", Float) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		_MetallicGlossMap ("Metallic", 2D) = "white" {}
		_SpecColor ("Specular", Vector) = (0.2,0.2,0.2,1)
		_SpecGlossMap ("Specular", 2D) = "white" {}
		[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _EnvironmentReflections ("Environment Reflections", Float) = 1
		_GlossyEnvironmentIntensity ("Glossy Environment Intensity", Range(0, 3)) = 1
		_AdditionalSpecularIntensity ("Additional Specular Intensity", Range(0, 3)) = 1
		_AdditionalSpecularSmoothnessMultiplier ("Additional Specular Smoothness Multiplier", Range(0.1, 10)) = 1
		_LightmapIntensity ("Lightmap Intensity", Range(0, 1)) = 1
		_BumpScale ("Scale", Float) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_Parallax ("Scale", Range(0.005, 0.08)) = 0.005
		_ParallaxMap ("Height Map", 2D) = "black" {}
		_OcclusionStrength ("Strength", Range(0, 1)) = 1
		_OcclusionMap ("Occlusion", 2D) = "white" {}
		[HDR] _EmissionColor ("Color", Vector) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_DetailMask ("Detail Mask", 2D) = "white" {}
		_DetailAlbedoMapScale ("Scale", Range(0, 2)) = 1
		_DetailAlbedoMap ("Detail Albedo x2", 2D) = "linearGrey" {}
		_DetailNormalMapScale ("Scale", Range(0, 2)) = 1
		[Normal] _DetailNormalMap ("Normal Map", 2D) = "bump" {}
		[HideInInspector] _ClearCoatMask ("_ClearCoatMask", Float) = 0
		[HideInInspector] _ClearCoatSmoothness ("_ClearCoatSmoothness", Float) = 0
		_Surface ("__surface", Float) = 0
		_Blend ("__blend", Float) = 0
		_Cull ("__cull", Float) = 2
		[ToggleUI] _AlphaClip ("__clip", Float) = 0
		[HideInInspector] _SrcBlend ("__src", Float) = 1
		[HideInInspector] _DstBlend ("__dst", Float) = 0
		[HideInInspector] _SrcBlendAlpha ("__srcA", Float) = 1
		[HideInInspector] _DstBlendAlpha ("__dstA", Float) = 0
		[HideInInspector] _ZWrite ("__zw", Float) = 1
		[HideInInspector] _BlendModePreserveSpecular ("_BlendModePreserveSpecular", Float) = 1
		[HideInInspector] _AlphaToMask ("__alphaToMask", Float) = 0
		[ToggleUI] _ReceiveShadows ("Receive Shadows", Float) = 1
		_QueueOffset ("Queue offset", Float) = 0
		[HideInInspector] _MainTex ("BaseMap", 2D) = "white" {}
		[HideInInspector] _Color ("Base Color", Vector) = (1,1,1,1)
		[HideInInspector] _GlossMapScale ("Smoothness", Float) = 0
		[HideInInspector] _Glossiness ("Smoothness", Float) = 0
		[HideInInspector] _GlossyReflections ("EnvironmentReflections", Float) = 0
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			// PinWorld: built-in pipeline needs engine-bound matrices (UnityCG); loose float4x4 globals are never set.
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _Color;
			// Scene-driven pool of light (set globally by reconstructed scene controllers, e.g. the Chest menu spotlight).
			// _PinWorldSpot: xyz centre, w inner radius. _PinWorldSpotParams: x strength (0 = off), y falloff width, z floor, w gain.
			float4 _PinWorldSpot;
			float4 _PinWorldSpotParams;
			float4 _PinWorldSpotTint;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float3 normal : NORMAL;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float3 normal : TEXCOORD1;
				float3 world : TEXCOORD2;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = TRANSFORM_TEX(input.uv, _MainTex);
				output.normal = UnityObjectToWorldNormal(input.normal);
				output.world = mul(unity_ObjectToWorld, input.pos).xyz;
				output.pos = UnityObjectToClipPos(input.pos);
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				// Approximate soft key light (top-front) so the room reads in 3D without the original lighting model.
				float ndl = saturate(dot(normalize(input.normal), normalize(float3(0.3, 0.8, 0.5))));
				float4 col = tex2D(_MainTex, input.uv) * _Color;
				col.rgb *= 0.65 + 0.45 * ndl;
				if (_PinWorldSpotParams.x > 0)
				{
					float d = distance(input.world.xz, _PinWorldSpot.xz);
					float pool = 1 - smoothstep(_PinWorldSpot.w, _PinWorldSpot.w + _PinWorldSpotParams.y, d);
					float lit = lerp(_PinWorldSpotParams.z, _PinWorldSpotParams.w, pool);
					col.rgb *= lerp(float3(1, 1, 1), lit * _PinWorldSpotTint.rgb, _PinWorldSpotParams.x);
				}
				return col;
			}

			ENDCG
		}
	}
	Fallback "Hidden/Universal Render Pipeline/FallbackError"
	//CustomEditor "CustomLitNamespace.CustomLitShaderEditor"
}