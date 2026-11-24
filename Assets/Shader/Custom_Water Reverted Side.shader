Shader "Custom/Water Reverted Side" {
	Properties {
		[Toggle(_Simplified)] _Simplified ("Simplified", Float) = 0
		[TCP2HeaderHelp(Base)] _Color ("Color", Vector) = (1,1,1,1)
		[TCP2Separator2] [TCP2HeaderHelp(Height Maps)] [NoScaleOffset] _HeightMap0 ("[S] Height Map 1", 2D) = "black" {}
		[NoScaleOffset] _HeightMap1 ("[S] Height Map 2", 2D) = "black" {}
		_HeightMapAmplitude ("[S] Height Map Amplitude", Float) = 0.05
		_HeightMapUVScale0 ("[S] Height Map Scale 1", Float) = 1
		_HeightMapUVScale1 ("[S] Height Map Scale 2", Float) = 1
		_HeightMapUVSpeed ("[S] Height Map UV Speed (XY and ZW)", Vector) = (0,0,0,0)
		[TCP2HeaderHelp(Wave Ripples)] [NoScaleOffset] _WaveSimulationHeightMap ("[S] Wave Simulation Height Map", 2D) = "black" {}
		[NoScaleOffset] _WaveSimulationHeightAmplitude ("[S] Wave Simulation Height Amplitude", Float) = 1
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