Shader "BlockchainGuide/HoloTerminalGlass"
{
    Properties
    {
        _Color ("Main Color", Color) = (0.08, 0.78, 1.0, 0.24)
        _RimColor ("Fresnel Rim Color", Color) = (0.35, 0.95, 1.0, 1.0)
        _RimPower ("Fresnel Power", Range(0.5, 6.0)) = 2.2
        _GridScale ("Circuit Grid Scale", Float) = 14.0
        _GridStrength ("Grid Line Strength", Range(0, 1.5)) = 0.48
        _ScanSpeed ("Scanline Speed", Float) = 1.6
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            fixed4 _RimColor;
            float _RimPower;
            float _GridScale;
            float _GridStrength;
            float _ScanSpeed;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 viewDir : TEXCOORD1;
                float3 localPos : TEXCOORD2;
                float2 uv : TEXCOORD3;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.viewDir = normalize(_WorldSpaceCameraPos - worldPos);
                o.localPos = v.vertex.xyz;
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.worldNormal);
                float3 v = normalize(i.viewDir);
                float fresnel = pow(1.0 - saturate(abs(dot(n, v))), _RimPower);

                // Subtle holographic grid + scanline
                float2 g = abs(frac(i.uv * _GridScale - 0.5) - 0.5) / fwidth(i.uv * _GridScale);
                float gridLine = 1.0 - min(min(g.x, g.y), 1.0);
                float scan = 0.85 + 0.15 * sin(i.localPos.y * 28.0 - _Time.y * _ScanSpeed);

                fixed3 col = lerp(_Color.rgb, _RimColor.rgb, saturate(fresnel * 1.15 + gridLine * _GridStrength));
                col *= scan;
                float alpha = saturate(_Color.a + fresnel * 0.65 + gridLine * _GridStrength * 0.45);
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
    Fallback Off
}
