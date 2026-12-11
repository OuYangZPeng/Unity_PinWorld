Shader "Universal Render Pipeline/Particles/Lit" {
	Properties {
		_BaseMap ("Base Map", 2D) = "white" {}
		_BaseColor ("Base Color", Vector) = (1,1,1,1)
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_MetallicGlossMap ("Metallic Map", 2D) = "white" {}
		[Gamma] _Metallic ("Metallic", Range(0, 1)) = 0
		_Smoothness ("Smoothness", Range(0, 1)) = 0.5
		_BumpScale ("Scale", Float) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		[HDR] _EmissionColor ("Color", Vector) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		[ToggleUI] _ReceiveShadows ("Receive Shadows", Float) = 1
		_SoftParticlesNearFadeDistance ("Soft Particles Near Fade", Float) = 0
		_SoftParticlesFarFadeDistance ("Soft Particles Far Fade", Float) = 1
		_CameraNearFadeDistance ("Camera Near Fade", Float) = 1
		_CameraFarFadeDistance ("Camera Far Fade", Float) = 2
		_DistortionBlend ("Distortion Blend", Range(0, 1)) = 0.5
		_DistortionStrength ("Distortion Strength", Float) = 1
		_Surface ("__surface", Float) = 0
		_Blend ("__mode", Float) = 0
		_Cull ("__cull", Float) = 2
		[ToggleUI] _AlphaClip ("__clip", Float) = 0
		[HideInInspector] _BlendOp ("__blendop", Float) = 0
		[HideInInspector] _SrcBlend ("__src", Float) = 1
		[HideInInspector] _DstBlend ("__dst", Float) = 0
		[HideInInspector] _SrcBlendAlpha ("__srcA", Float) = 1
		[HideInInspector] _DstBlendAlpha ("__dstA", Float) = 0
		[HideInInspector] _ZWrite ("__zw", Float) = 1
		[HideInInspector] _BlendModePreserveSpecular ("_BlendModePreserveSpecular", Float) = 1
		[HideInInspector] _AlphaToMask ("__alphaToMask", Float) = 0
		_ColorMode ("_ColorMode", Float) = 0
		[HideInInspector] _BaseColorAddSubDiff ("_ColorMode", Vector) = (0,0,0,0)
		[ToggleOff] _FlipbookBlending ("__flipbookblending", Float) = 0
		[ToggleUI] _SoftParticlesEnabled ("__softparticlesenabled", Float) = 0
		[ToggleUI] _CameraFadingEnabled ("__camerafadingenabled", Float) = 0
		[ToggleUI] _DistortionEnabled ("__distortionenabled", Float) = 0
		[HideInInspector] _SoftParticleFadeParams ("__softparticlefadeparams", Vector) = (0,0,0,0)
		[HideInInspector] _CameraFadeParams ("__camerafadeparams", Vector) = (0,0,0,0)
		[HideInInspector] _DistortionStrengthScaled ("Distortion Strength Scaled", Float) = 0.1
		_QueueOffset ("Queue offset", Float) = 0
		[HideInInspector] _FlipbookMode ("flipbook", Float) = 0
		[HideInInspector] _Glossiness ("gloss", Float) = 0
		[HideInInspector] _Mode ("mode", Float) = 0
		[HideInInspector] _Color ("color", Vector) = (1,1,1,1)
		[HideInInspector] _PinWorldSoftDot ("PinWorld soft round mask", Float) = 1
	}
	//DummyShaderTextExporter
	SubShader{
		// PinWorld: exported body drew every particle as an opaque flat-white quad with unbound matrices.
		// Reconstructed as a transparent particle shader: texture * _BaseColor * vertex colour, honouring the
		// material's serialized blend/zwrite state. The original dust/flare textures are missing from the
		// export, so a soft radial falloff restores the round, translucent mote shape.
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" }
		LOD 200

		Pass
		{
			Blend [_SrcBlend] [_DstBlend]
			ZWrite [_ZWrite]
			Cull [_Cull]

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _BaseMap;
			float4 _BaseMap_ST;
			float4 _BaseColor;
			float _PinWorldSoftDot;

			struct appdata
			{
				float4 vertex : POSITION;
				float4 color : COLOR;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
				float4 color : COLOR;
				float2 uv : TEXCOORD0;
				float2 quad : TEXCOORD1;
			};

			v2f vert(appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.color = v.color * _BaseColor;
				o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
				o.quad = v.uv;
				return o;
			}

			float4 frag(v2f i) : SV_TARGET
			{
				float4 col = tex2D(_BaseMap, i.uv) * i.color;
				float r = length(i.quad - 0.5) * 2.0;
				col.a *= lerp(1.0, saturate(1.0 - r * r), _PinWorldSoftDot);
				clip(col.a - 0.01); // keeps opaque-blend particle materials round too
				return col;
			}

			ENDCG
		}
	}
	Fallback Off
	//CustomEditor "UnityEditor.Rendering.Universal.ShaderGUI.ParticlesLitShader"
}