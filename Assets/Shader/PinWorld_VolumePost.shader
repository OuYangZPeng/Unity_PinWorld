Shader "Hidden/PinWorld/VolumePost"
{
    Properties { _MainTex ("Source", 2D) = "white" {} _ColorRamp ("Color curves", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex, _ColorRamp;
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            float4 _MainTex_TexelSize, _VolumeMix, _Focus, _Lens;

            float CircleOfConfusion(float depth)
            {
                float focalLength = _Focus.y * 0.001;
                float focusDistance = max(_Focus.x, focalLength + 0.001);
                float defocus = (depth - focusDistance) / max(depth, 0.001);
                float scale = focalLength * focalLength / (max(_Focus.z, 0.01) * (focusDistance - focalLength));
                return clamp(defocus * scale * _ScreenParams.y / 0.024, -9, 9);
            }

            half4 frag(v2f_img input) : SV_Target
            {
                float2 uv = input.uv;
                half4 color = tex2D(_MainTex, uv);
                if (_VolumeMix.y > 0)
                {
                    float2 depthUV = uv;
                    #if UNITY_UV_STARTS_AT_TOP
                    if (_MainTex_TexelSize.y < 0) depthUV.y = 1 - depthUV.y;
                    #endif
                    float coc = CircleOfConfusion(LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, depthUV)));
                    float radius = min(9.0, abs(coc) * (coc < 0 ? _Focus.w : _Lens.x));
                    if (radius > 0.2)
                    {
                        half3 sum = color.rgb;
                        float count = 1;
                        float sides = clamp(_Lens.y, 3, 9);
                        float arc = 6.2831853 / sides;
                        [unroll] for (int i = 0; i < 12; i++)
                        {
                            float angle = (i + 0.5) * (6.2831853 / 12);
                            float polygon = cos(arc * 0.5) / cos(fmod(angle, arc) - arc * 0.5);
                            float ring = (i % 2 == 0) ? 1 : 0.55;
                            float theta = angle + _Lens.w;
                            float2 offset = float2(cos(theta), sin(theta)) * abs(_MainTex_TexelSize.xy) * radius * ring * lerp(polygon, 1, _Lens.z);
                            float2 sampleDepthUV = depthUV + offset;
                            #if UNITY_UV_STARTS_AT_TOP
                            if (_MainTex_TexelSize.y < 0) sampleDepthUV.y = depthUV.y - offset.y;
                            #endif
                            float sampleCoc = CircleOfConfusion(LinearEyeDepth(SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, sampleDepthUV)));
                            float weight = saturate(1 + sampleCoc - coc);
                            sum += tex2D(_MainTex, uv + offset).rgb * weight;
                            count += weight;
                        }
                        color.rgb = lerp(color.rgb, sum / count, _VolumeMix.y * saturate(radius));
                    }
                }
                if (_VolumeMix.x > 0)
                {
                    float3 adjusted = color.rgb * exp2(_VolumeMix.z);
                    #ifndef UNITY_COLORSPACE_GAMMA
                    adjusted = LinearToGammaSpace(adjusted);
                    #endif
                    adjusted = (adjusted - 0.5) * (1 + _VolumeMix.w * 0.01) + 0.5;
                    float3 sampleUV = (saturate(adjusted) * 255 + 0.5) / 256;
                    float3 graded = float3(tex2D(_ColorRamp, float2(sampleUV.r, 0.5)).r,
                        tex2D(_ColorRamp, float2(sampleUV.g, 0.5)).g, tex2D(_ColorRamp, float2(sampleUV.b, 0.5)).b);
                    #ifndef UNITY_COLORSPACE_GAMMA
                    graded = GammaToLinearSpace(graded);
                    #endif
                    color.rgb = lerp(color.rgb, graded, _VolumeMix.x);
                }
                return color;
            }
            ENDCG
        }
    }
}
