Shader "Custom/Water" {
	Properties {
		[Toggle(_Simplified)] _Simplified ("Simplified", Float) = 0
		[TCP2HeaderHelp(Base)] _Color ("Color", Vector) = (1,1,1,1)
		[Gradient(256, true)] [NoScaleOffset] _GradientColor ("Depth Gradient", 2D) = "black" {}
		_DepthMax ("Depth Max", Float) = 1
		_WaterPlaneY ("[S] Water Plane Pos Y", Float) = 0
		[Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (default = Back)", Float) = 2
		[TCP2Separator2] [TCP2HeaderHelp(Foam)] [Gradient(256, true)] [NoScaleOffset] _FoamGradientColor ("Foam Gradient", 2D) = "black" {}
		_FoamThickness ("Foam Thickness", Float) = 0.1
		[TCP2Separator2] [Toggle(_UseNoise)] _UseNoise ("Use Noise", Float) = 0
		[NoScaleOffset] _NoiseTex ("Noise Texture", 2D) = "white" {}
		[ShowIfKeywordEnabled(_UseNoise)] _NoiseScale ("Noise Texture Scale", Float) = 1
		[ShowIfKeywordEnabled(_UseNoise)] _NoiseAffect ("Noise Affect", Range(0, 1)) = 1
		[TCP2Separator2] [TCP2HeaderHelp(Normals)] _NormalMapOffset ("Normal Map Offset", Vector) = (0,0,0,1)
		_NormalMapOffsetY ("Normal Map Offset Y", Range(-1, 1)) = 0
		[ShowIfKeywordEnabled(_WAVES_COUNT_0)] [NoScaleOffset] _NormalMap0 ("Normal Map 1", 2D) = "black" {}
		[ShowIfKeywordEnabled(_WAVES_COUNT_0)] [NoScaleOffset] _NormalMap1 ("Normal Map 2", 2D) = "black" {}
		[ShowIfKeywordDisabledDrawer(_WAVES_COUNT_0)] _CalculatedNormalScale ("Calculated Normal Scale", Range(0, 1)) = 1
		[ShowIfKeywordEnabled(_WAVES_COUNT_0)] _NormalScale0 ("Normal Map Scale 1", Float) = 1
		[ShowIfKeywordEnabled(_WAVES_COUNT_0)] _NormalScale1 ("Normal Map Scale 2", Float) = 1
		[ShowIfKeywordEnabled(_WAVES_COUNT_0)] _NormalMapScrollSpeed ("Normal Map Scroll Speed (XY and ZW)", Vector) = (0,0,0,0)
		[TCP2HeaderHelp(Caustics)] [Toggle(_UseCaustics)] _UseCaustics ("Caustics", Float) = 0
		[NoScaleOffset] _CausticMap0 ("Caustic Map 1", 2D) = "black" {}
		[NoScaleOffset] _CausticMap1 ("Caustic Map 2", 2D) = "black" {}
		_CausticScale0 ("Caustic Map Scale 1", Float) = 1
		_CausticScale1 ("Caustic Map Scale 2", Float) = 1
		_CausticMapScrollSpeed ("Caustic Map Scroll Speed (XY and ZW)", Vector) = (0,0,0,0)
		[NoAlpha] _CausticsColor ("Caustics Color", Vector) = (1,1,1,1)
		_CausticsStrength ("Caustic Strength", Range(0, 2)) = 0.01
		_CausticAlphaStrength ("Caustic Alpha Strength", Range(0, 3)) = 1
		_CausticsNormalAffection ("Caustic Normal Affection", Range(0, 200)) = 16
		_CausticColorMin ("Caustic Color Min", Range(0, 1)) = 0
		_CausticColorMax ("Caustic Color Max", Range(0, 2)) = 1
		_CausticColorPower ("Caustic Color Power", Range(0, 3)) = 1
		[TCP2HeaderHelp(Height Maps)] [NoScaleOffset] _HeightMap0 ("[S] Height Map 1", 2D) = "black" {}
		[NoScaleOffset] _HeightMap1 ("[S] Height Map 2", 2D) = "black" {}
		_HeightMapAmplitude ("[S] Height Map Amplitude", Float) = 0.05
		_HeightMapUVScale0 ("[S] Height Map UV Scale 1", Float) = 5.625
		_HeightMapUVScale1 ("[S] Height Map UV Scale 2", Float) = 6.75
		_HeightMapUVSpeed ("[S] Height Map UV Speed (XY and ZW)", Vector) = (0,0,0,0)
		[TCP2HeaderHelp(Wave Ripples)] [NoScaleOffset] _WaveSimulationHeightMap ("[S] Wave Simulation Height Map", 2D) = "black" {}
		[NoScaleOffset] _WaveSimulationNormalMap ("[S] Wave Simulation Normal Map", 2D) = "black" {}
		_WaveNormalUp ("[S] Wave Normal Up", Float) = 1
		_WaveNormalWeight ("[S] Wave Normal Weight", Float) = 1
		_WaveSimulationHeightAmplitude ("[S] Wave Simulation Height Amplitude", Float) = 1
		[TCP2Separator2] [TCP2HeaderHelp(Reflection)] [Toggle(_UseReflection)] _UseReflection ("Use Reflection", Float) = 1
		_ReflectionAlpha ("Reflection Alpha", Range(0, 1)) = 1
		_ReflectionColor ("Reflection Tint", Vector) = (1,1,1,1)
		_ReflectionNormalPower ("Reflection Normal Power", Range(0.1, 3)) = 0.8
		_ReflectionAdditiveSpecular ("Reflection Additive Specular", Range(0, 1)) = 0
		_ReflectionPositionYScale ("Reflection Position Y Scale", Range(0, 100)) = 1
		_ReflectionOffset ("Reflection Offset", Range(0, 2)) = 0.8
		[TCP2Separator2] [TCP2HeaderHelp(Specular)] _SpecularColor ("Specular Color", Vector) = (1,1,1,1)
		_SpecularIntensity ("Specular Intensity", Range(0, 1)) = 1
		_SpecularIntensity2 ("Specular Intensity Horizon", Range(0, 1)) = 1
		[PowerSlider(1.5)] _SpecularSmoothness ("Specular Smoothness", Range(1, 300)) = 0
		[Gradient(256, false)] [NoScaleOffset] _SelfGradientColor ("Self Shadow Gradient Color", 2D) = "white" {}
		[TCP2Separator2] [TCP2HeaderHelp(Refraction)] [Toggle(_UseRefraction)] _UseRefraction ("Refraction", Float) = 1
		[Toggle(_UseOtherBlendMethod)] _UseOtherBlendMethod ("Use Other Blend Method", Float) = 0
		_RefractionOffset ("Refraction Offset", Range(0, 0.2)) = 0.01
		_RefractionMaxDist ("Refraction Max Dist", Float) = 1
		[TCP2Separator2] [ToggleOff(_RECEIVE_SHADOWS_OFF)] _ReceiveShadowsOff ("Receive Shadows", Float) = 1
		[NoAlpha] _ShadowsColor ("Shadows Color", Vector) = (0,0,0,1)
		[TCP2ToggleNoKeyword] _ZWrite ("Depth Write", Float) = 0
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