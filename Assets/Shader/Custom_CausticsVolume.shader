Shader "Custom/CausticsVolume" {
	Properties {
		[NoScaleOffset] _CausticMap0 ("Caustic Map 1", 2D) = "black" {}
		[NoScaleOffset] _CausticMap1 ("Caustic Map 2", 2D) = "black" {}
		_CausticScale0 ("Caustic Map Scale 1", Float) = 1
		_CausticScale1 ("Caustic Map Scale 2", Float) = 1
		_CausticMapScrollSpeed ("Caustic Map Scroll Speed (XY and ZW)", Vector) = (0,0,0,0)
		[NoAlpha] _CausticsColor ("Caustics Color", Vector) = (1,1,1,1)
		_CausticsStrength ("Caustic Strength", Range(0, 2)) = 0.5
		_CausticAlphaStrength ("Caustic Alpha Strength", Range(0, 3)) = 1
		_CausticsNormalAffection ("Caustic Normal Affection", Range(0, 20)) = 0.1
		_CausticsNormalAdd ("Caustic Normal Add", Range(0, 1)) = 0.1
		_CausticsNormalPow ("Caustic Normal Power", Range(0.1, 10)) = 1
		_CausticColorMin ("Caustic Color Min", Range(0, 1)) = 0
		_CausticColorMax ("Caustic Color Max", Range(0, 2)) = 1
		_CausticColorPower ("Caustic Color Power", Range(0.1, 3)) = 1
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