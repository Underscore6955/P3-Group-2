Shader "Custom/CRTScreenURP"
{
    Properties
    {
        _MainTex ("Screen", 2D) = "white" {}
        _Tint ("Tint", Color) = (0.3, 1, 0.4, 1)

        [Header(Screen)]
        _Pixels ("Pixel Resolution", Vector) = (160, 160, 0, 0)
        _Curve ("Curvature", Range(0,0.3)) = 0.1
        _Brightness ("Brightness", Range(0.5,2)) = 1.1
        _Mono ("Monochrome Amount", Range(0,1)) = 0.6
        _Vignette ("Vignette", Range(0,3)) = 1.5

        [Header(CRT Effects)]
        _ScanlineCount ("Scanlines", Float) = 120
        _ScanlineStrength ("Scanline Strength", Range(0,1)) = 0.35
        _Flicker ("Flicker", Range(0,0.2)) = 0.03
        _Aberration ("Chromatic Aberration", Range(0,0.02)) = 0.004
        _Glow ("Phosphor Glow", Range(0,2)) = 0.6
        _Noise ("Static Noise", Range(0,0.3)) = 0.06
        _Wobble ("Screen Wobble", Range(0,0.01)) = 0.001
        _RollStrength ("Rolling Bar Strength", Range(0,0.5)) = 0.12
        _RollSpeed ("Rolling Bar Speed", Range(0,1)) = 0.15

        [Header(Radar)]
        _SweepCenter ("Sweep Center", Vector) = (0.5, 0.5, 0, 0)
        _SweepSpeed ("Sweep Speed", Range(0,6)) = 1.5
        _SweepTrail ("Sweep Trail Sharpness", Range(1,20)) = 5
        _SweepStrength ("Sweep Strength", Range(0,1)) = 0.35
        _RingCount ("Range Rings", Float) = 8
        _RingWidth ("Ring Width", Range(0.001,0.05)) = 0.01
        _RingStrength ("Ring Strength", Range(0,1)) = 0.15
        _CrossStrength ("Crosshair Strength", Range(0,1)) = 0.12
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        Pass
        {
            Name "Unlit"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Tint;
                float4 _Pixels;
                float _Curve;
                float _Brightness;
                float _Mono;
                float _Vignette;
                float _ScanlineCount;
                float _ScanlineStrength;
                float _Flicker;
                float _Aberration;
                float _Glow;
                float _Noise;
                float _Wobble;
                float _RollStrength;
                float _RollSpeed;
                float4 _SweepCenter;
                float _SweepSpeed;
                float _SweepTrail;
                float _SweepStrength;
                float _RingCount;
                float _RingWidth;
                float _RingStrength;
                float _CrossStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                return OUT;
            }

            float hash21(float2 p)
            {
                return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453);
            }

            half4 frag (Varyings IN) : SV_Target
            {
                const float TAU = 6.2831853;

                // screen curvature
                float2 uv = IN.uv * 2.0 - 1.0;
                uv *= 1.0 + (uv.yx * uv.yx) * _Curve;
                uv = uv * 0.5 + 0.5;

                // slight horizontal wobble
                uv.x += sin(uv.y * 40.0 + _Time.y * 3.0) * _Wobble;

                // black outside the curved edge
                if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0)
                    return half4(0, 0, 0, 1);

                // pixelation (sample from the middle of each "big pixel")
                float2 px = 1.0 / _Pixels.xy;
                float2 puv = floor(uv * _Pixels.xy) / _Pixels.xy + px * 0.5;

                // chromatic aberration: R and B shifted in opposite directions
                float2 ab = (uv - 0.5) * _Aberration;
                float rCh = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, puv + ab).r;
                float gCh = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, puv).g;
                float bCh = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, puv - ab).b;
                float3 rgb = float3(rCh, gCh, bCh);

                // phosphor glow: add a blurry copy of the neighbouring pixels
                float3 blur =
                    SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, puv + float2( px.x, 0)).rgb +
                    SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, puv + float2(-px.x, 0)).rgb +
                    SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, puv + float2(0,  px.y)).rgb +
                    SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, puv + float2(0, -px.y)).rgb;
                rgb += blur * 0.25 * _Glow;

                // monochrome + tint
                float lum = dot(rgb, float3(0.299, 0.587, 0.114));
                rgb = lerp(rgb, float3(lum, lum, lum), _Mono) * _Tint.rgb;

                // ---------- radar overlay ----------
                float2 p = puv - _SweepCenter.xy;
                float radius = length(p);
                float inCircle = 1.0 - smoothstep(0.48, 0.5, radius);

                // rotating sweep with a fading trail
                float angle = atan2(p.y, p.x);
                float sweepAngle = -_Time.y * _SweepSpeed;
                float angDiff = frac((angle - sweepAngle) / TAU);
                float trail = pow(saturate(1.0 - angDiff), _SweepTrail);
                float sweepLine = smoothstep(0.012, 0.0, angDiff);
                float sweep = (trail * 0.8 + sweepLine) * inCircle;

                // range rings
                float rr = frac(radius * _RingCount);
                float ring = smoothstep(_RingWidth, 0.0, min(rr, 1.0 - rr)) * inCircle;

                // crosshair
                float crossHair = (smoothstep(0.004, 0.0, abs(p.x)) + smoothstep(0.004, 0.0, abs(p.y))) * inCircle;

                rgb += _Tint.rgb * (sweep * _SweepStrength + ring * _RingStrength + crossHair * _CrossStrength);

                // ---------- CRT finish ----------
                // scanlines
                float scan = 0.5 + 0.5 * sin(uv.y * _ScanlineCount * TAU);
                rgb *= 1.0 - _ScanlineStrength * scan;

                // rolling refresh bar
                float roll = frac(uv.y - _Time.y * _RollSpeed);
                rgb *= 1.0 + _RollStrength * pow(roll, 8.0);

                // static noise (changes ~24 times per second)
                float n = hash21(puv * 100.0 + floor(_Time.y * 24.0)) - 0.5;
                rgb += n * _Noise;

                // flicker
                rgb *= 1.0 + _Flicker * sin(_Time.y * 60.0);

                // vignette
                float2 d = uv - 0.5;
                rgb *= saturate(1.0 - dot(d, d) * _Vignette);

                rgb *= _Brightness;

                return half4(saturate(rgb), 1);
            }
            ENDHLSL
        }
    }
}