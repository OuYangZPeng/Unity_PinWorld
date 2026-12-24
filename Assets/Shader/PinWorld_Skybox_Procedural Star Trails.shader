Shader "PinWorld/Skybox/Procedural Star Trails" {
	Properties {
		[Header(Simple Animation Controls)] _SkyBrightness ("Background Brightness (0-100%)", Range(0, 1)) = 1
		_StarBrightness ("Star Brightness (0-100%)", Range(0, 1)) = 1
		_ArcLengthScale ("Arc Length (0-100%)", Range(0, 1)) = 1
		[Header(Quality)] [KeywordEnum(SwitchSafe, Balanced, High)] _TrailQuality ("Trail Quality", Float) = 1
		[Header(Sky)] [HDR] _ZenithColor ("Zenith Color", Vector) = (0.003,0.012,0.07,1)
		[HDR] _HorizonColor ("Horizon Color", Vector) = (0.075,0.035,0.18,1)
		[HDR] _GroundColor ("Ground Color", Vector) = (0.0002,0.0003,0.003,1)
		_HorizonHeight ("Horizon Height", Range(-0.5, 0.5)) = -0.08
		_HorizonSoftness ("Horizon Softness", Range(0.001, 0.5)) = 0.12
		_GradientPower ("Sky Gradient Power", Range(0.1, 8)) = 1.5
		_GroundFade ("Ground Fade", Range(0.01, 1)) = 0.24
		[HDR] _HorizonGlowColor ("Horizon Glow Color", Vector) = (0.12,0.06,0.3,1)
		_HorizonGlowWidth ("Horizon Glow Width", Range(0.005, 0.5)) = 0.16
		_HorizonGlowIntensity ("Horizon Glow Intensity", Range(0, 4)) = 0.65
		_Exposure ("Exposure", Range(0, 8)) = 1
		[Header(Trail Layout)] _Seed ("Seed", Range(0, 1000)) = 6
		_PoleDirection ("Celestial Pole Direction", Vector) = (0,-0.2,1,0)
		_TrailDensity ("Trail Density", Range(32, 1024)) = 360
		[HideInInspector] _MinimumTrailRadius ("Minimum Trail Radius", Range(0, 0.5)) = 0.015
		[HideInInspector] _MaximumTrailRadius ("Maximum Trail Radius", Range(0.1, 1)) = 1
		_MinimumArcLength ("Minimum Arc Length", Range(0.005, 1)) = 0.025
		_MaximumArcLength ("Maximum Arc Length", Range(0.005, 1)) = 0.11
		_SegmentsPerRing ("Segments Per Ring", Range(1, 12)) = 6
		_EndpointSoftness ("Endpoint Softness", Range(0.001, 0.25)) = 0.035
		_TrailHorizon ("Trail Horizon", Range(-0.5, 0.5)) = -0.06
		_TrailHorizonFade ("Trail Horizon Fade", Range(0.001, 0.5)) = 0.18
		[Header(Trail Appearance)] _ThinWidthPixels ("Thin Width (pixels)", Range(0.25, 4)) = 0.65
		_ThickWidthPixels ("Thick Width (pixels)", Range(0.25, 6)) = 2.1
		_WidthBias ("Thin Line Bias", Range(0.25, 8)) = 1.8
		_FaintBrightness ("Faint Brightness", Range(0, 4)) = 0.1
		_BrightBrightness ("Bright Brightness", Range(0, 8)) = 1.2
		_BrightnessBias ("Bright Trail Rarity", Range(0.25, 8)) = 3.2
		_ColorSaturation ("Color Saturation", Range(0, 2)) = 0.88
		[HDR] _BlueColor ("Blue", Vector) = (0.34,0.72,3.2,1)
		[HDR] _CyanColor ("Cyan", Vector) = (0.15,1.1,3.8,1)
		[HDR] _VioletColor ("Violet", Vector) = (0.8,0.36,2.6,1)
		[HDR] _WarmColor ("Warm", Vector) = (2.2,0.78,0.48,1)
		[Header(Motion)] _Rotation ("Sky Rotation", Range(0, 360)) = 116
		_RotationSpeed ("Sky Rotation Speed (degrees per second)", Range(-5, 5)) = 0.12
		_ArcFlowSpeed ("Arc Flow Speed", Range(-0.05, 0.05)) = 0.0015
		_PulseAmount ("Brightness Pulse Amount", Range(0, 1)) = 0.055
		_PulseSpeed ("Brightness Pulse Speed", Range(0, 4)) = 0.16
	}
	SubShader {
		Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
		Cull Off ZWrite Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"

			float _SkyBrightness, _StarBrightness, _ArcLengthScale, _Exposure;
			float _Seed, _TrailDensity, _MinimumArcLength, _MaximumArcLength, _WidthBias;
			float _ThinWidthPixels, _ThickWidthPixels, _SegmentsPerRing, _BrightnessBias;
			float _FaintBrightness, _BrightBrightness, _Rotation, _RotationSpeed, _ArcFlowSpeed;
			float _HorizonHeight, _HorizonSoftness, _GradientPower, _GroundFade;
			float4 _ZenithColor, _HorizonColor, _GroundColor, _PoleDirection;
			float4 _BlueColor, _CyanColor, _VioletColor, _WarmColor;

			struct Varyings { float4 position : SV_POSITION; float3 direction : TEXCOORD0; };

			Varyings vert(float4 vertex : POSITION) {
				Varyings output;
				output.position = UnityObjectToClipPos(vertex);
				output.direction = vertex.xyz;
				return output;
			}

			float hash(float2 cell) {
				return frac(sin(dot(cell, float2(127.1, 311.7)) + _Seed) * 43758.5453);
			}

			float4 frag(Varyings input) : SV_Target {
				float3 ray = normalize(input.direction);
				float height = ray.y - _HorizonHeight;
				float gradient = pow(saturate(height), _GradientPower);
				float3 sky = lerp(_HorizonColor.rgb, _ZenithColor.rgb, gradient);
				sky = lerp(_GroundColor.rgb, sky, smoothstep(-_GroundFade, _HorizonSoftness, height));

				float3 pole = normalize(_PoleDirection.xyz);
				float3 axis = normalize(cross(abs(pole.y) > 0.99 ? float3(1, 0, 0) : float3(0, 1, 0), pole));
				float angle = atan2(dot(ray, cross(pole, axis)), dot(ray, axis)) / (2.0 * UNITY_PI);
				float rings = max(8.0, round(_TrailDensity / max(1.0, _SegmentsPerRing)));
				float segments = max(1.0, round(_SegmentsPerRing));
				float radial = acos(clamp(dot(ray, pole), -1.0, 1.0)) / UNITY_PI;
				float ring = min(floor(radial * rings), rings - 1.0);
				float along = frac(angle + (_Rotation + _RotationSpeed * _Time.y) / 360.0 + _ArcFlowSpeed * _Time.y + hash(float2(ring, 0))) * segments;
				float2 cell = float2(ring, floor(along));
				float across = abs(frac(radial * rings) - lerp(0.2, 0.8, hash(cell + 3.0)));
				float pixel = max(fwidth(radial) * rings, 0.001);
				float width = min(0.12, pixel * lerp(_ThinWidthPixels, _ThickWidthPixels, pow(hash(cell + 7.0), _WidthBias)));
				float stripe = 1.0 - smoothstep(width, width + pixel, across);
				float arc = max(fwidth(angle) * segments, lerp(_MinimumArcLength, _MaximumArcLength, hash(cell + 2.0)) * _ArcLengthScale);
				float trail = stripe * (1.0 - smoothstep(arc, arc + 0.025, abs(frac(along) - 0.5)));
				float intensity = lerp(_FaintBrightness, _BrightBrightness, pow(hash(cell + 4.0), _BrightnessBias));
				float tint = hash(cell + 5.0);
				float3 star = tint < 0.5 ? lerp(_BlueColor.rgb, _CyanColor.rgb, tint * 2.0) : lerp(_VioletColor.rgb, _WarmColor.rgb, tint * 2.0 - 1.0);
				return float4((sky * _SkyBrightness + star * trail * intensity * _StarBrightness * smoothstep(-0.12, 0.08, height)) * _Exposure, 1.0);
			}
			ENDCG
		}
	}
}