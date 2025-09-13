Shader "Custom/EnergyDome_BlinkFade"
{
    Properties
    {
        _Color ("Wave Color", Color) = (0,1,1,1)
        _BaseColor ("Base Color", Color) = (0,0.3,0.4,0.2)
        _WaveFrequency ("Wave Frequency", Float) = 1.5
        _WaveSpeed ("Wave Speed", Float) = 1.0
        _WaveThickness ("Wave Thickness", Float) = 0.1
        _Transparency ("Transparency", Range(0,1)) = 0.5
        _DistortionStrength ("Distortion Strength", Float) = 0.5
        _GlowRadius ("Glow Radius", Float) = 0.3
        _GlowIntensity ("Glow Intensity", Float) = 1.5
        _Health ("Health 0-1", Range(0,1)) = 1
        _BlinkSpeed ("Blink Speed", Float) = 10
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 100
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            fixed4 _BaseColor;
            float _WaveFrequency;
            float _WaveSpeed;
            float _WaveThickness;
            float _Transparency;
            float _DistortionStrength;
            float _GlowRadius;
            float _GlowIntensity;
            float _Health;
            float _BlinkSpeed;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            float hash(float2 p) { return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453); }
            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float a = hash(i);
                float b = hash(i + float2(1,0));
                float c = hash(i + float2(0,1));
                float d = hash(i + float2(1,1));
                float2 u = f*f*(3-2*f);
                return lerp(lerp(a,b,u.x), lerp(c,d,u.x), u.y);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 pos = i.worldPos;
                float distortion = noise(float2(pos.x,pos.z)*2.0 + _Time.y*0.5) * _DistortionStrength;
                float waveY = pos.y + distortion;
                float wave = abs(sin(waveY*_WaveFrequency + _Time.y*_WaveSpeed));
                float intensity = smoothstep(1.0-_WaveThickness, 1.0, wave);

                float3 topCenter = float3(0,1,0);
                float distToTop = distance(normalize(pos), normalize(topCenter));
                float glow = smoothstep(_GlowRadius, 0.0, distToTop);

                float blink = 1.0;
                if (_Health < 0.3)
                    blink = abs(sin(_Time.y*_BlinkSpeed));

                fixed4 waveColor = _Color * intensity * blink;
                waveColor.a = _Transparency * intensity;

                fixed4 glowColor = _Color * _GlowIntensity * glow;
                glowColor.a = _Transparency * glow;

                fixed4 result = _BaseColor + waveColor + glowColor;

                result.a *= _Health;

                clip(result.a - 0.01);

                return result;
            }
            ENDCG
        }
    }
    FallBack "Transparent/Diffuse"
}
