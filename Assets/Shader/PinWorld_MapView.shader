Shader "PinWorld/MapView" {
	// Reconstructed map look: the painted "Villade base" render shown as warm white-model duotone, with the
	// unlocked level area (reveal mask) kept in colour. Tone stops were fitted to the original map screen.
	Properties {
		_MainTex ("Map", 2D) = "white" {}
		_RevealTex ("Reveal Mask", 2D) = "black" {}
		_Reveal ("Reveal Amount", Range(0, 1)) = 1
		_Dark ("Shadow", Color) = (0.659, 0.514, 0.416, 1)
		_Mid ("Mid", Color) = (0.714, 0.647, 0.569, 1)
		_Light ("Light", Color) = (0.757, 0.753, 0.702, 1)
		_High ("Highlight", Color) = (0.788, 0.800, 0.757, 1)
		_Water ("Water", Color) = (0.69, 0.84, 0.78, 1)
		_Brightness ("Brightness", Float) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" }
		ZWrite Off ZTest Always Cull Off
		Blend SrcAlpha OneMinusSrcAlpha
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex, _RevealTex;
			float _Reveal, _Brightness;
			float4 _Dark, _Mid, _Light, _High, _Water;

			float4 frag(v2f_img i) : SV_Target
			{
				float4 c = tex2D(_MainTex, i.uv);
				// Tone stops were fitted on display (gamma) values; evaluate in gamma space in either colour space.
				float3 g = c.rgb;
				#if !defined(UNITY_COLORSPACE_GAMMA)
				g = LinearToGammaSpace(c.rgb);
				#endif
				float lum = dot(g, float3(0.3, 0.59, 0.11));
				float3 tone = lerp(_Dark.rgb, _Mid.rgb, smoothstep(0.15, 0.35, lum));
				tone = lerp(tone, _Light.rgb, smoothstep(0.35, 0.55, lum));
				tone = lerp(tone, _High.rgb, smoothstep(0.55, 0.8, lum));
				float water = saturate((g.b - g.r) * 4) * saturate((g.g - g.r) * 3);
				tone = lerp(tone, _Water.rgb * (0.82 + 0.3 * lum), water);
				tone *= _Brightness;
				float m = tex2D(_RevealTex, i.uv).r * _Reveal;
				float3 o = lerp(tone, c.rgb, m);
				#if !defined(UNITY_COLORSPACE_GAMMA)
				// Drawn through IMGUI (Graphics.DrawTexture in OnGUI), which writes without sRGB conversion.
				o = LinearToGammaSpace(o);
				#endif
				return float4(o, c.a);
			}
			ENDCG
		}
	}
}
