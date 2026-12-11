Shader "Custom/UnlitVertColor" {
	Properties {
		[Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
	}
	// PinWorld: the exported dummy rendered opaque and discarded the vertex alpha, turning every
	// Lines/* splash, outline and hint arrow into a solid black blob. Vertex color alpha is the
	// whole point of this shader, so blend it like the original unlit transparent pass.
	SubShader{
		Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
		LOD 200

		Pass
		{
			// PinWorld: use engine-bound matrices (UnityCG); loose float4x4 globals are not bound per draw.
			ZTest [_ZTest]
			ZWrite Off
			Blend SrcAlpha OneMinusSrcAlpha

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
