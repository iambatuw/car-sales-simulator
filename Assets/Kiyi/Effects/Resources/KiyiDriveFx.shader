Shader "Kiyi/Race and road effects"
{
    Properties
    {
        _FxClock("Simulation time", Float) = 0
        _Opacity("Visibility", Range(0,1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            Blend One OneMinusSrcAlpha
            Offset -1, -1

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _FxClock;
                half _Opacity;
            CBUFFER_END
            float _KiyiNight;

            struct Vertex
            {
                float3 positionOS : POSITION;
                float4 props : TEXCOORD0;
                half4 tone : COLOR;
            };
            struct Surface
            {
                float4 positionCS : SV_POSITION;
                float4 props : TEXCOORD0;
                half4 tone : TEXCOORD1;
            };

            Surface Vert(Vertex v)
            {
                Surface o;
                float3 p = TransformObjectToWorld(v.positionOS);
                half mode = v.props.z;
                if (mode == 5 || mode == 6 || mode == 10)
                    p += TransformViewToWorldDir(float3(v.props.xy, 0)) * v.props.w;
                o.positionCS = TransformWorldToHClip(p);
                o.tone = v.tone;
                #ifndef UNITY_COLORSPACE_GAMMA
                    o.tone.rgb = SRGBToLinear(o.tone.rgb);
                #endif
                // Give the corners a slight animated sweep, but leave the
                // number, turn symbol and flags motionless for legibility.
                if (mode == 3)
                {
                    half pulse = .5h + .5h * cos(6.2831853 * (_FxClock * 1.37 - v.props.w));
                    o.tone.rgb *= 1.06h + .92h * pulse * pulse;
                    o.tone.a *= .742h + .258h * pulse;
                }
                o.tone.a *= _Opacity;
                o.props = v.props;
                return o;
            }

            half4 Frag(Surface i) : SV_Target
            {
                half2 uv = i.props.xy;
                half2 q = abs(uv);
                half mode = floor(i.props.z + .5);
                half alpha = i.tone.a;
                half3 tint = i.tone.rgb;
                half fill = 1;
                half r2 = dot(uv,uv);
                if (mode == 1)
                {
                    half g = saturate(1 - r2);
                    alpha *= g * g;
                    fill = .17h;
                }
                else if (mode == 2)
                {
                    half centre = saturate(1 - q.x);
                    alpha *= smoothstep(0,.23h,centre);
                    tint = lerp(tint * 1.53h, half3(1.83h, 2.94h, 2.59h), .351h * centre);
                }
                else if (mode == 4 || mode == 10)
                {
                    half core = saturate(1 - 6 * r2);
                    half star = saturate(1 - q.x * q.y * 48) * saturate(1 - r2);
                    alpha *= max(core * core, star * star);
                    tint *= 2.82h;
                    fill = .28h;
                }
                else if (mode == 5)
                {
                    // A succession of overlapping soft lobes at the rear axle.
                    half cloud = 1 - r2;
                    half2 d = uv + half2(.32h,-.23h);
                    half2 e = uv + half2(-.36h,.076h);
                    cloud = saturate(.58h * cloud + .28h * saturate(1 - dot(d,d) * 2.84h) +
                                     .33h * saturate(1 - dot(e,e) * 4));
                    alpha *= cloud * cloud;
                    tint *= 1 - .685h * _KiyiNight;
                }
                else if (mode == 6)
                {
                    half2 d = uv - half2(-.298h,.436h);
                    half glint = saturate(1 - dot(d,d) * 32);
                    half rim = smoothstep(.41h,.794h,r2);
                    alpha *= (.246h + .53h * rim + glint) * (1 - smoothstep(.791h, 1, r2));
                    tint = lerp(tint * half3(.37h,.72h,.98h), tint, rim) + glint;
                }
                else if (mode == 7)
                {
                    alpha *= saturate(1 - q.x) * saturate(1 - q.y * q.y);
                    fill = .36h;
                }
                else if (mode == 8)
                {
                    half tread = smoothstep(.023h, .132h, abs(frac(q.x * 2.4h) - .63h));
                    alpha *= (.77h + .23h * tread) * (1 - smoothstep(.697h,1,q.x));
                    tint *= .344h;
                }
                else if (mode == 9)
                {
                    alpha *= saturate(1 - abs(r2 - .732h) * 8.5h);
                    fill = .56h;
                }
                else if (mode == 11)
                {
                    half ramp = frac(uv.y * 2.34h - _FxClock * 6.72h + i.props.w);
                    alpha *= saturate(1 - q.x) * (.471h + .529h * ramp);
                    tint *= 1.242h;
                    fill = .77h;
                }
                return half4(tint * alpha, saturate(alpha * fill));
            }
            ENDHLSL
        }
    }
}
