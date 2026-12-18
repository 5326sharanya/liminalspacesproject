Shader "BlockchainGuide/WaterWaveVideoUI"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _WaveProgress ("Wave Progress", Range(0, 1)) = 1.0
        _RippleStrength ("Ripple Strength", Float) = 0.045
        _EdgeColor ("Water Edge Glow", Color) = (0.35, 0.96, 1.0, 1.0)
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _WaveProgress;
            float _RippleStrength;
            fixed4 _EdgeColor;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                float t = _Time.y;
                float intensity = (1.0 - _WaveProgress);
                float4 v = IN.vertex;
                // Gentle watery vertex undulation as it rises/sinks
                v.x += sin(v.y * 0.025 + t * 6.5) * 28.0 * intensity;
                v.z += cos(v.x * 0.020 + t * 5.2) * 22.0 * intensity;
                OUT.vertex = UnityObjectToClipPos(v);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.texcoord;
                float t = _Time.y;
                float p = saturate(_WaveProgress);
                float amp = (1.0 - p) * _RippleStrength + 0.0025;

                // Multi-frequency liquid wave distortion
                float waveX = sin(uv.y * 22.0 - t * 6.0) * amp + cos(uv.y * 37.0 + t * 4.2) * amp * 0.45;
                float waveY = cos(uv.x * 18.0 + t * 5.0) * amp * 0.6;
                float2 ruv = clamp(uv + float2(waveX, waveY), 0.001, 0.999);

                fixed4 col = tex2D(_MainTex, ruv) * IN.color;

                // Rising/draining watery meniscus line
                float waveLine = p + sin(uv.x * 14.0 + t * 5.5) * 0.045 * (1.0 - p * 0.8);
                float mask = smoothstep(uv.y - 0.06, uv.y + 0.02, waveLine);
                float rim = smoothstep(0.08, 0.0, abs(uv.y - waveLine)) * (1.0 - p * 0.75);

                col.rgb = lerp(col.rgb, _EdgeColor.rgb * 1.35, saturate(rim * 0.85));
                col.a *= mask * smoothstep(0.0, 0.18, p);
                return col;
            }
            ENDCG
        }
    }
}
