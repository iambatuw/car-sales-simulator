Shader "Kiyi/Vehicle Contact"
{
    Properties
    {
        _Condition("Dirt, brake, headlamps, reverse", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            ZWrite Off
            Blend One OneMinusSrcAlpha
            Offset -1, -1
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Condition;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 properties : TEXCOORD0;
            };

            struct Surface
            {
                float4 positionCS : SV_POSITION;
                half2 uv : TEXCOORD0;
                half source : TEXCOORD1;
            };

            Surface Vert(Attributes v)
            {
                Surface o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.properties.zw * 2 - 1;
                o.source = v.properties.x;
                return o;
            }

            half4 Frag(Surface i) : SV_Target
            {
                half2 q = abs(i.uv);
                if (i.source > 3)
                {
                    half progress = i.uv.y * .5h + .5h;
                    half reach = smoothstep(.003h, .107h, progress) *
                                  (1 - smoothstep(.172h, 1, progress));
                    if (i.source < 4.5h)
                    {
                        half a = q.x - lerp(.629h, .283h, progress);
                        half b = q.x + lerp(.629h, .283h, progress);
                        half width = lerp(23, 6, progress);
                        half lobes = exp2(-width * a * a) + exp2(-width * b * b);
                        half fade = reach * lobes * (1 - smoothstep(.696h, .997h, q.x));
                        half3 lightTint = lerp(half3(.17h,.186h,.179h), half3(.046h,.073h,.103h), progress);
                        return half4(lightTint * fade * _Condition.z, 0);
                    }
                    half distanceToLamp = q.x - lerp(.632h,.399h, progress);
                    half fade = reach * exp2(-16 * distanceToLamp * distanceToLamp);
                    half3 stop = half3(.237h,.006h,.007h) * _Condition.y;
                    half3 reverseGlow = half3(.129h,.169h,.188h) * _Condition.w;
                    return half4((stop + reverseGlow) * fade * (.28h + .72h * _Condition.z), 0);
                }
                half2 v = saturate((q - half2(.36h, .48h)) * half2(1.56h, 1.92h));
                half body = 1 - smoothstep(.04h, .992h, dot(v,v));
                half2 t = (q - half2(.641h, .492h)) * half2(5.5h, 8.3h);
                half tires = 1 - smoothstep(.115h, 1, dot(t,t));
                return half4(.012h, .022h, .045h, 1) * (.53h * body + .39h * tires);
            }
            ENDHLSL
        }
    }
}
