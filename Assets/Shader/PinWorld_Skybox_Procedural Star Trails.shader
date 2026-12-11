Shader "PinWorld/Skybox/Procedural Star Trails" {
	Properties {
		[Header(Simple Animation Controls)] _SkyBrightness ("Background Brightness (0-100%)", Range(0, 1)) = 1
		_StarBrightness ("Star Brightness (0-100%)", Range(0, 1)) = 1
		_ArcLengthScale ("Arc Length (0-100%)", Range(0, 1)) = 1
		[Header(Quality)] [KeywordEnum(SwitchSafe, Balanced, High)] _TrailQuality ("Trail Quality", Float) = 1
		[Header(Sky)] [HDR] _ZenithColor ("Zenith Color", Vector) = (0.003,0.012,0.07,1)
		[HDR] _HorizonColor ("Horizon Color", Vector) = (0.075,0.035,0.18,1)
		[HDR] _GroundColor ("Ground Color", Vector) = (0.0002,0.0003,0.003,1)
		_HorizonHeight ("Horizon Height", Range(-0.5, 0.5)) = -0.08
		_HorizonSoftness ("Horizon Softness", Range(0.001, 0.5)) = 0.12
		_GradientPower ("Sky Gradient Power", Range(0.1, 8)) = 1.5
		_GroundFade ("Ground Fade", Range(0.01, 1)) = 0.24
		[HDR] _HorizonGlowColor ("Horizon Glow Color", Vector) = (0.12,0.06,0.3,1)
		_HorizonGlowWidth ("Horizon Glow Width", Range(0.005, 0.5)) = 0.16
		_HorizonGlowIntensity ("Horizon Glow Intensity", Range(0, 4)) = 0.65
		_Exposure ("Exposure", Range(0, 8)) = 1
		[Header(Trail Layout)] _Seed ("Seed", Range(0, 1000)) = 6
		_PoleDirection ("Celestial Pole Direction", Vector) = (0,-0.2,1,0)
		_TrailDensity ("Trail Density", Range(32, 1024)) = 360
		[HideInInspector] _MinimumTrailRadius ("Minimum Trail Radius", Range(0, 0.5)) = 0.015
		[HideInInspector] _MaximumTrailRadius ("Maximum Trail Radius", Range(0.1, 1)) = 1
		_MinimumArcLength ("Minimum Arc Length", Range(0.005, 1)) = 0.025
		_MaximumArcLength ("Maximum Arc Length", Range(0.005, 1)) = 0.11
		_SegmentsPerRing ("Segments Per Ring", Range(1, 12)) = 6
		_EndpointSoftness ("Endpoint Softness", Range(0.001, 0.25)) = 0.035
		_TrailHorizon ("Trail Horizon", Range(-0.5, 0.5)) = -0.06
		_TrailHorizonFade ("Trail Horizon Fade", Range(0.001, 0.5)) = 0.18
		[Header(Trail Appearance)] _ThinWidthPixels ("Thin Width (pixels)", Range(0.25, 4)) = 0.65
		_ThickWidthPixels ("Thick Width (pixels)", Range(0.25, 6)) = 2.1
		_WidthBias ("Thin Line Bias", Range(0.25, 8)) = 1.8
		_FaintBrightness ("Faint Brightness", Range(0, 4)) = 0.1
		_BrightBrightness ("Bright Brightness", Range(0, 8)) = 1.2
		_BrightnessBias ("Bright Trail Rarity", Range(0.25, 8)) = 3.2
		_ColorSaturation ("Color Saturation", Range(0, 2)) = 0.88
		[HDR] _BlueColor ("Blue", Vector) = (0.34,0.72,3.2,1)
		[HDR] _CyanColor ("Cyan", Vector) = (0.15,1.1,3.8,1)
		[HDR] _VioletColor ("Violet", Vector) = (0.8,0.36,2.6,1)
		[HDR] _WarmColor ("Warm", Vector) = (2.2,0.78,0.48,1)
		[Header(Motion)] _Rotation ("Sky Rotation", Range(0, 360)) = 116
		_RotationSpeed ("Sky Rotation Speed (degrees per second)", Range(-5, 5)) = 0.12
		_ArcFlowSpeed ("Arc Flow Speed", Range(-0.05, 0.05)) = 0.0015
		_PulseAmount ("Brightness Pulse Amount", Range(0, 1)) = 0.055
		_PulseSpeed ("Brightness Pulse Speed", Range(0, 4)) = 0.16
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
}