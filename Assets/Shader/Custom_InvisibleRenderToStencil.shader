Shader "Custom/InvisibleRenderToStencil" {
	Properties {
		[HideInInspector] _MainTex ("Main Texture", 2D) = "white" {}
		_StencilMask ("Stencil mask", Float) = 0
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			// PinWorld: the exported pass drew the sprite (black with unset matrices). Original is invisible: stencil only.
			ColorMask 0
			ZWrite Off
			Stencil
			{
				Ref [_StencilMask]
				Comp Always
				Pass Replace
			}

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			float4 vert(float4 pos : POSITION) : SV_POSITION { return UnityObjectToClipPos(pos); }
			float4 frag() : SV_TARGET { return 0; }

			ENDCG
		}
	}
}