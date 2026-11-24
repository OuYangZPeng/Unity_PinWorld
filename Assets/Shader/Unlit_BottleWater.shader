Shader "Unlit/BottleWater" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_InsideColor ("Inside Color", Vector) = (1,1,1,1)
		_FoamColor ("Foam Color", Vector) = (1,1,1,1)
		_FoamSize ("Foam Size", Range(0.0001, 10)) = 1
		_SpecularIntensity ("Specular Intensity", Range(0, 1)) = 1
		_SelfShadowIntensity ("Self Shadow Intensity", Range(0, 1)) = 1
		[PowerSlider(1.5)] _SpecularSmoothness ("Specular Smoothness", Range(1, 300)) = 1
		_ShadowsColor ("Shadows Color", Vector) = (0,0,0,1)
		_RimPower ("Rim Power", Range(0.01, 10)) = 1
		_RimColor ("Rim Color", Vector) = (1,1,1,1)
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
}