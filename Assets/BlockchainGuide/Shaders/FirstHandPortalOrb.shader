Shader "FirstHand/PortalOrbURP"
{
    Properties
    {
        _BaseTint ("Primary Orb Tint", Color) = (0.14, 0.68, 1.0, 1.0)
        _SecondaryTint ("Secondary Swirl Tint", Color) = (0.68, 0.25, 1.0, 1.0)
        _SwirlTex ("Swirl Caustic Texture", 2D) = "white" {}
        _SwirlTiling ("Swirl Tiling", Float) = 1.6
        _SwirlSpeed ("Swirl Speed", Float) = 0.10
        _SwirlBoost ("Swirl Brightness", Range(0.2, 5.0)) = 2.1
        _RimPower ("Fresnel Rim Power", Range(0.8, 5.0)) = 2.0
        _RimIntensity ("Iridescent Rim Intensity", Range(0.2, 5.0)) = 2.2
        _IridescenceShift ("Iridescence Hue Shift", Range(0.0, 1.0)) = 0.15
        _CenterAlpha ("Glass Center Opacity", Range(0.02, 0.6)) = 0.16
        _SpecStrength ("Gloss Specular Strength", Range(0.0, 4.0)) = 1.8
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" }

        Pass
        {
            Name "PortalOrbForward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float2 uv : TEXCOORD2;
            };

            TEXTURE2D(_SwirlTex);
            SAMPLER(sampler_SwirlTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseTint;
                float4 _SecondaryTint;
                float4 _SwirlTex_ST;
                float _SwirlTiling;
                float _SwirlSpeed;
                float _SwirlBoost;
                float _RimPower;
                float _RimIntensity;
                float _IridescenceShift;
                float _CenterAlpha;
                float _SpecStrength;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(OUT.positionWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _SwirlTex);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));
                float ndotv = saturate(dot(N, V));
                float fresnel = pow(1.0 - ndotv, _RimPower);

                // Dual opposing fluid cosmic aurora swirls across the glass orb
                float2 uv1 = IN.uv * _SwirlTiling + float2(_Time.y * _SwirlSpeed, _Time.y * _SwirlSpeed * 0.65);
                float2 uv2 = IN.uv.yx * (_SwirlTiling * 1.35) - float2(_Time.y * _SwirlSpeed * 0.75, _Time.y * _SwirlSpeed * 1.1);
                half3 s1 = SAMPLE_TEXTURE2D(_SwirlTex, sampler_SwirlTex, uv1).rgb;
                half3 s2 = SAMPLE_TEXTURE2D(_SwirlTex, sampler_SwirlTex, uv2).rgb;
                half3 swirlSample = s1 * 0.65 + s2 * 0.55;
                half swirlMask = saturate(dot(swirlSample, half3(0.33, 0.45, 0.33)));

                // Thin-film iridescent rainbow rim shift (cyan -> cobalt -> magenta -> gold)
                float phase = fresnel * 0.85 + swirlMask * 0.45 + _IridescenceShift + _Time.y * 0.04;
                half3 irid = 0.5 + 0.5 * cos(6.28318 * (phase + half3(0.0, 0.33, 0.67)));
                half3 tintMix = lerp(_BaseTint.rgb, _SecondaryTint.rgb, saturate(swirlSample.r * 0.65 + fresnel * 0.35));

                // Glossy upper-front spherical specular reflection
                float3 L = normalize(float3(0.35, 0.85, -0.40));
                float3 H = normalize(L + V);
                float spec = pow(saturate(dot(N, H)), 64.0) * _SpecStrength;

                half3 color = tintMix * (0.45 + swirlSample * _SwirlBoost)
                            + irid * (fresnel * _RimIntensity)
                            + half3(0.95, 0.98, 1.0) * spec;

                half alpha = saturate(_CenterAlpha + fresnel * 0.72 + swirlMask * 0.42 + spec * 0.65);
                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
