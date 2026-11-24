Shader "Custom/WaterBubble" {
	Properties {
		[TCP2HeaderHelp(Base)] _Color ("Color", Vector) = (1,1,1,1)
		[TCP2Separator2] _WaterPlaneY ("Water Plane Pos Y", Float) = 1
		_DisplacementNoiseOffsetScale ("Displacement Noise Offset Scale", Float) = 1
		_DisplacementAnimSpeed ("Displacement Anim Speed", Range(-5, 5)) = 1
		_DisplacementAmplitude ("Displacement Anim Amplitude", Range(0, 1)) = 0.1
		_DisplacementAnimMinValue ("Displacement Anim Min Value", Range(0, 1)) = 0
		_DisplacementAnimMaxValue ("Displacement Anim Max Value", Range(0, 1)) = 1
		_SpreadDistance ("Spread Distance", Float) = 1
		_SpreadIntensity ("Spread Intensity", Float) = 1
		[Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (default = Back)", Float) = 2
		[TCP2Separator2] [TCP2HeaderHelp(Specular)] _SpecularIntensity ("Specular Intensity", Range(0, 1)) = 1
		_SelfShadowIntensity ("Self Shadow Intensity", Range(0, 1)) = 1
		[NoAlpha] _BottomLightColor ("Bottom Light Color", Vector) = (0,0,0,1)
		_BottomLightNormalOffset ("Bottom Light Normal Offset", Range(-1, 1)) = 0
		[PowerSlider(1.5)] _SpecularSmoothness ("Specular Smoothness", Range(1, 300)) = 0
		[TCP2Separator2] [Toggle(_UseRefraction)] _UseRefraction ("Refraction", Float) = 1
		[Toggle(_UseOtherBlendMethod)] _UseOtherBlendMethod ("Use Other Blend Method", Float) = 0
		_RefractionOffsetMin ("Refraction Offset Min", Range(-0.4, 0.4)) = 0.01
		_RefractionOffsetMax ("Refraction Offset Max", Range(-0.4, 0.4)) = 0.01
		[TCP2Separator2] [ToggleOff(_RECEIVE_SHADOWS_OFF)] _ReceiveShadowsOff ("Receive Shadows", Float) = 1
		[NoAlpha] _ShadowsColor ("Shadows Color", Vector) = (0,0,0,1)
		[HideInInspector] __dummy__ ("unused", Float) = 0
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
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

			float4 _Color;

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return _Color; // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/InternalErrorShader"
	//CustomEditor "ToonyColorsPro.ShaderGenerator.MaterialInspector_Universal"
}