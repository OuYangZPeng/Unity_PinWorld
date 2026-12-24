Shader "Custom/BlendToWhiteTexture" {
	Properties {
		_ColorTex ("Colored Albedo", 2D) = "white" {}
		_ColorTint ("Colored Tint", Color) = (1,1,1,1)
		_GrayTex ("Locked Albedo", 2D) = "white" {}
		_GrayTint ("Locked Tint", Color) = (1,1,1,1)
		_BlendFactor ("Blend Factor", Range(0, 1)) = 0
		_BaseMap ("Albedo", 2D) = "white" {}
		_BaseColor ("Color", Vector) = (1,1,1,1)
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		_SmoothnessTextureChannel ("Smoothness texture channel", Float) = 0
		_Metallic ("Metallic", Range(0, 1)) = 0
		_MetallicGlossMap ("Metallic", 2D) = "white" {}
		_SpecColor ("Specular", Vector) = (0.2,0.2,0.2,1)
		_SpecGlossMap ("Specular", 2D) = "white" {}
		[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _EnvironmentReflections ("Environment Reflections", Float) = 1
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
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_local __ _EMISSION
			#include "UnityCG.cginc"

			sampler2D _ColorTex, _GrayTex, _EmissionMap;
			float4 _ColorTex_ST, _GrayTex_ST, _ColorTint, _GrayTint, _EmissionColor;
			float _BlendFactor;

			struct Varyings
			{
				float4 position : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 normal : TEXCOORD1;
			};

			Varyings vert(appdata_base input)
			{
				Varyings output;
				output.position = UnityObjectToClipPos(input.vertex);
				output.uv = input.texcoord.xy;
				output.normal = UnityObjectToWorldNormal(input.normal);
				return output;
			}

			float4 frag(Varyings input) : SV_Target
			{
				float2 colorUV = TRANSFORM_TEX(input.uv, _ColorTex);
				float4 colored = tex2D(_ColorTex, colorUV) * _ColorTint;
				float4 gray = tex2D(_GrayTex, TRANSFORM_TEX(input.uv, _GrayTex)) * _GrayTint;
				float4 surface = lerp(gray, colored, _BlendFactor);
				float light = saturate(dot(normalize(input.normal), normalize(float3(0.3, 0.8, 0.5))));
				surface.rgb *= 0.65 + 0.45 * light;
				#if defined(_EMISSION)
				surface.rgb += tex2D(_EmissionMap, colorUV).rgb * _EmissionColor.rgb * _BlendFactor;
				#endif
				return surface;
			}
			ENDCG
		}
	}
	Fallback Off
	//CustomEditor "UnityEditor.Rendering.Universal.ShaderGUI.LitShader"
}