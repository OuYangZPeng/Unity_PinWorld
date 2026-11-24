Shader "Custom/UnlitVertColor" {
	Properties {
		[Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			// Woodo: use engine-bound matrices (UnityCG); loose float4x4 globals are not bound per draw.
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float4 color : COLOR;
			};

			struct Vertex_Stage_Output
			{
				float4 color : COLOR;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = UnityObjectToClipPos(input.pos);
				output.color = input.color;
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return input.color;
			}

			ENDCG
		}
	}
}