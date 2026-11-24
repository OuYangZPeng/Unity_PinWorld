Shader "Custom/WaterCausticsPlane" {
	Properties {
		[TCP2HeaderHelp(Base)] _Color ("Color", Vector) = (1,1,1,1)
		[Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (default = Back)", Float) = 2
		[TCP2HeaderHelp(Caustics)] [NoScaleOffset] _CausticMap0 ("Caustic Map 1", 2D) = "black" {}
		[NoScaleOffset] _CausticMap1 ("Caustic Map 2", 2D) = "black" {}
		_CausticScale0 ("Caustic Map Scale 1", Float) = 1
		_CausticScale1 ("Caustic Map Scale 2", Float) = 1
		_CausticMapScrollSpeed ("Caustic Map Scroll Speed (XY and ZW)", Vector) = (0,0,0,0)
		[NoAlpha] _CausticsColor ("Caustics Color", Vector) = (1,1,1,1)
		_CausticsStrength ("Caustic Strength", Range(0, 2)) = 0.01
		_CausticAlphaStrength ("Caustic Alpha Strength", Range(0, 3)) = 1
		_CausticColorMin ("Caustic Color Min", Range(0, 1)) = 0
		_CausticColorMax ("Caustic Color Max", Range(0, 2)) = 1
		_CausticColorPower ("Caustic Color Power", Range(0, 3)) = 1
		[TCP2Separator2] [ToggleOff(_RECEIVE_SHADOWS_OFF)] _ReceiveShadowsOff ("Receive Shadows", Float) = 1
		[HideInInspector] _ShadowsColor ("Shadows Color", Vector) = (0,0,0,1)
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