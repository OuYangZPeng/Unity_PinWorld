Shader "Custom/SimpleSmoke" {
	Properties {
		[Header(Basic)] _Color ("Color", Vector) = (1,1,1,1)
		_FadeDistance ("Fade Distance", Range(0.001, 100)) = 18
		_FadePower ("Fade Power", Range(0.2, 10)) = 1.2
		[Toggle(_EnableFadeByDistance)] _EnableFadeByDistance ("Enable Fade By Distance", Float) = 0
		_RimAngleRange ("Rim Angle Range", Range(0.001, 1)) = 0.1
		_RimPower ("Rim Power", Range(0.2, 10)) = 1.2
		[Header(ZTest)] [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest (default = Disable) _____to improve GPU performance, Set to LessEqual if camera never goes into cube volume, else set to Disable", Float) = 4
		[Header(Cull)] [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (default = Front) _____to improve GPU performance, Set to Back if camera never goes into cube volume, else set to Front", Float) = 1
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