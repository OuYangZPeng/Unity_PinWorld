Shader "Skybox Gradient" {
	Properties {
		_Top ("Top", Vector) = (1,1,1,0)
		_Bottom ("Bottom", Vector) = (0,0,0,0)
		[Toggle(_USE_POWER)] _UsePower ("Use Power", Float) = 1
		[ShowIfKeywordEnabled(_USE_POWER)] _mult ("Multiplier", Float) = 1
		[ShowIfKeywordEnabled(_USE_POWER)] _pwer ("Power", Float) = 1
		[Toggle(_SCREENSPACE_ON)] _Screenspace ("Screen space", Float) = 0
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
		Cull Off ZWrite Off

		Pass
		{
			// PinWorld: reconstructed gradient skybox (exported body was a dummy with unbound matrices).
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature_local _USE_POWER
			#pragma shader_feature_local _SCREENSPACE_ON
			#include "UnityCG.cginc"

			float4 _Top;
			float4 _Bottom;
			float _mult;
			float _pwer;

			struct appdata
			{
				float4 vertex : POSITION;
			};

			struct v2f
			{
				float4 pos : SV_POSITION;
				float3 dir : TEXCOORD0;
				float4 screenPos : TEXCOORD1;
			};

			v2f vert(appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.dir = v.vertex.xyz;
				o.screenPos = ComputeScreenPos(o.pos);
				return o;
			}

			float4 frag(v2f i) : SV_TARGET
			{
				#if defined(_SCREENSPACE_ON)
				float t = i.screenPos.y / i.screenPos.w;
				#else
				float t = normalize(i.dir).y * 0.5 + 0.5;
				#endif
				#if defined(_USE_POWER)
				t = pow(saturate(t * _mult), _pwer);
				#endif
				t = saturate(t);
				return float4(lerp(_Bottom.rgb, _Top.rgb, t), 1.0);
			}

			ENDCG
		}
	}
}
