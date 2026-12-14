Shader "BlockchainGuide/PinkSunsetCloudsSkybox"
{
    Properties
    {
        _ZenithColor ("Zenith Color", Color) = (0.16, 0.20, 0.42, 1)
        _MidSkyColor ("Mid Sky Color", Color) = (0.64, 0.42, 0.62, 1)
        _HorizonColor ("Horizon Color", Color) = (0.98, 0.60, 0.64, 1)
        _GroundColor ("Ground Haze Color", Color) = (0.36, 0.24, 0.34, 1)
        _SunDir ("Sun Direction", Vector) = (0.34, 0.30, 0.89, 0)
        _SunColor ("Sun Glow Color", Color) = (1.0, 0.92, 0.78, 1)
        _SunIntensity ("Sun Brightness", Float) = 2.4
        _CloudLitColor ("Cloud Lit Color", Color) = (1.0, 0.80, 0.82, 1)
        _CloudShadowColor ("Cloud Shadow Color", Color) = (0.48, 0.32, 0.48, 1)
        _CloudSpeed ("Cloud Drift Speed", Float) = 0.012
        _CloudScale ("Cloud Scale", Float) = 1.65
        _CloudDensity ("Cloud Coverage", Range(0, 1)) = 0.54
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _ZenithColor;
            fixed4 _MidSkyColor;
            fixed4 _HorizonColor;
            fixed4 _GroundColor;
            float4 _SunDir;
            fixed4 _SunColor;
            float _SunIntensity;
            fixed4 _CloudLitColor;
            fixed4 _CloudShadowColor;
            float _CloudSpeed;
            float _CloudScale;
            float _CloudDensity;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            float hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float noise2D(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                float a = hash21(i);
                float b = hash21(i + float2(1.0, 0.0));
                float c = hash21(i + float2(0.0, 1.0));
                float d = hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, u.x), lerp(c, d, u.x), u.y);
            }

            float fbm(float2 p)
            {
                float v = 0.0;
                float amp = 0.5;
                float2x2 rot = float2x2(0.80, -0.60, 0.60, 0.80);
                for (int i = 0; i < 5; i++)
                {
                    v += amp * noise2D(p);
                    p = mul(rot, p) * 2.03 + float2(17.1, 31.7);
                    amp *= 0.5;
                }
                return v;
            }

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float y = d.y;

                // Sky gradient
                float up = saturate(y);
                fixed3 sky = lerp(_HorizonColor.rgb, _MidSkyColor.rgb, smoothstep(0.0, 0.28, up));
                sky = lerp(sky, _ZenithColor.rgb, smoothstep(0.22, 0.85, up));

                // Below horizon soft haze
                float down = saturate(-y);
                sky = lerp(sky, _GroundColor.rgb, smoothstep(0.0, 0.25, down));

                // Bright radiant sun disc, corona, and warm atmospheric scatter
                float3 sunDir = normalize(_SunDir.xyz);
                float sunDot = max(0.0, dot(d, sunDir));
                float sunHalo = pow(sunDot, 4.0) * 0.55 + pow(sunDot, 22.0) * 0.85 + pow(sunDot, 140.0) * 1.4;
                float sunDisc = smoothstep(0.9965, 0.9988, sunDot);
                sky += _SunColor.rgb * (sunHalo + sunDisc * _SunIntensity);

                // Layered FBM clouds above horizon
                if (y > 0.015)
                {
                    float2 cloudUV = d.xz / (y + 0.16) * _CloudScale;
                    float t = _Time.y * _CloudSpeed;

                    float n1 = fbm(cloudUV + float2(t, t * 0.35));
                    float n2 = fbm(cloudUV * 2.15 - float2(t * 1.4, -t * 0.5) + float2(4.2, 9.1));
                    float cloudNoise = n1 * 0.68 + n2 * 0.32;

                    float threshold = 1.0 - _CloudDensity;
                    float cloudAlpha = smoothstep(threshold, threshold + 0.26, cloudNoise);

                    // Fade clouds smoothly near the horizon
                    float horizonFade = smoothstep(0.015, 0.18, y);
                    cloudAlpha *= horizonFade * 0.92;

                    // Cloud self-shadowing / sun-facing rim
                    float2 sunStep = sunDir.xz * 0.08;
                    float nShadow = fbm(cloudUV + sunStep + float2(t, t * 0.35));
                    float litFactor = saturate(0.55 + (cloudNoise - nShadow) * 2.6 + pow(sunDot, 3.0) * 0.45);
                    fixed3 cloudCol = lerp(_CloudShadowColor.rgb, _CloudLitColor.rgb, litFactor);
                    cloudCol += _SunColor.rgb * pow(sunDot, 8.0) * 0.35;

                    sky = lerp(sky, cloudCol, cloudAlpha);
                }

                return fixed4(sky, 1.0);
            }
            ENDCG
        }
    }
    Fallback Off
}
