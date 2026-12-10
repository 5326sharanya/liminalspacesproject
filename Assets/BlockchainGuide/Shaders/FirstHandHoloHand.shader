Shader "FirstHand/HoloHandURP"
{
    Properties
    {
        _InnerColor ("Inner Hologram Color", Color) = (0.05, 0.36, 0.94, 0.44)
        _RimColor ("Rim Outline Color", Color) = (0.22, 0.92, 1.0, 1.0)
        _RimPower ("Rim Sharpness", Range(0.8, 6.0)) = 2.2
        _RimIntensity ("Rim Brightness", Range(0.5, 6.0)) = 2.6
        _GridTex ("Grid / Detail Texture", 2D) = "white" {}
        _GridStrength ("Grid Overlay Strength", Range(0.0, 2.0)) = 0.45
        _ScanSpeed ("Scan Pulse Speed", Range(0.0, 8.0)) = 2.5
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+50" "RenderType" = "Transparent" }

        // Pass 1: Clean silhouette depth pre-pass so back finger joints never bleed awkwardly through front armor
        Pass
        {
            Name "DepthPrepass"
            ZWrite On
            ColorMask 0
            Cull Back

            HLSLPROGRAM
            #pragma vertex vertDepth
            #pragma fragment fragDepth
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionHCS : SV_POSITION; };

            Varyings vertDepth(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                return OUT;
            }

            half4 fragDepth(Varyings IN) : SV_Target { return 0; }
            ENDHLSL
        }

        // Pass 2: Glowing translucent blue hologram interior + electric cyan Fresnel outline
        Pass
        {
            Name "HoloForward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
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

            TEXTURE2D(_GridTex);
            SAMPLER(sampler_GridTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _InnerColor;
                float4 _RimColor;
                float _RimPower;
                float _RimIntensity;
                float4 _GridTex_ST;
                float _GridStrength;
                float _ScanSpeed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(OUT.positionWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _GridTex);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(GetWorldSpaceViewDir(IN.positionWS));
                float fresnel = pow(1.0 - saturate(dot(N, V)), _RimPower);

                half gridSample = SAMPLE_TEXTURE2D(_GridTex, sampler_GridTex, IN.uv).r;
                float scan = 0.85 + 0.15 * sin(IN.positionWS.y * 55.0 - _Time.y * _ScanSpeed);

                half3 inner = _InnerColor.rgb * scan + _RimColor.rgb * (gridSample * _GridStrength * 0.45);
                half3 rim = _RimColor.rgb * (fresnel * _RimIntensity);
                half3 finalRgb = inner + rim;

                half alpha = saturate(_InnerColor.a + fresnel * 0.72 + gridSample * _GridStrength * 0.15);
                return half4(finalRgb, alpha);
            }
            ENDHLSL
        }
    }
}
