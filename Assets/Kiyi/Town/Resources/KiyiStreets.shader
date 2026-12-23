Shader "Kiyi/Promenade"
{
    Properties
    {
        [NoScaleOffset] _Grain ("Aggregate", 2D) = "gray" {}
        [HideInInspector] _Cull("Cull", Float) = 2
        [HideInInspector] _ZWrite("Depth", Float) = 1
        [HideInInspector] _AlphaClip("Cut", Float) = 0
    }
    SubShader
    {
        Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry"}
        Pass
        {
            Name "Promenade"
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"

            TEXTURE2D(_Grain);
            SAMPLER(sampler_Grain);
            float _KiyiNight;
            struct Vertex { float3 positionOS : POSITION; half4 color : COLOR; };
            struct Surface { float4 position : SV_POSITION; float3 world : TEXCOORD0; half4 tone : COLOR; };
            Surface Vert(Vertex v)
            {
                Surface o;
                o.world = TransformObjectToWorld(v.positionOS);
                o.position = TransformWorldToHClip(o.world);
                o.tone = half4(v.color.rgb, step(.56h, v.color.r));
                return o;
            }

            half KiyiRoadNoise(float2 uv)
            {
                return SAMPLE_TEXTURE2D(_Grain, sampler_Grain, uv).r - .5h;
            }

            // Antialias both boundaries with world-space pixel coverage.
            float Band(float value, float center, float radius, float aa)
            {
                return saturate(.5 + (radius - abs(value - center)) / aa);
            }

            half4 Frag(Surface i) : SV_Target
            {
                float2 p = i.world.xz;
                float2 size = max(fwidth(p), .001);
                float2 block = (frac(p / 60 + .5) - .5) * 60;
                float2 offset = (frac(p / 60) - .5) * 60;
                float2 axis = abs(offset);
                float vertical = step(axis.x, axis.y);
                float r = min(axis.x, axis.y);
                float k = max(axis.x, axis.y);
                float aa = lerp(size.y, size.x, vertical);
                float ak = lerp(size.x, size.y, vertical);
                half aggregate = KiyiRoadNoise(p * .227);
                half patches = KiyiRoadNoise(p * .0043);
                half grit = KiyiRoadNoise(p * .034);
                half3 base = i.tone.rgb;
                if (i.tone.a > .5h)
                {
                    float edge = max(abs(block.x), abs(block.y));
                    float2 tile = p / float2(1.14, .76);
                    tile.x += floor(tile.y) * .5;
                    float2 grout = .5 - abs(frac(tile) - .5);
                    float2 joints = saturate(.5 + (.009 - grout) / size);
                    float seam = max(joints.x, joints.y) * (1 - smoothstep(.05, .65, max(size.x, size.y)));
                    base *= 1 - .155 * seam;
                    base *= 1 + .07 * patches + .054 * grit + .085 * aggregate;
                    base = lerp(base, half3(.77,.608,.46), Band(edge, 20.92, .12, aa) * .65);
                    base *= 1 - .16 * Band(edge, 23.59, .056, aa);
                    base = lerp(base, half3(.91,.876,.775), Band(edge, 23.8, .181, aa) * .98);
                }
                else
                {
                    float dash = Band(frac(k / 6), .5, .249, ak / 6) * step(12, k);
                    float nearCrossing = Band(k, 10.76, 1.97, ak);
                    float stripe = Band(r, 0, .082, aa) * saturate(nearCrossing + dash);
                    float edge = Band(r, 5.43, .073, aa) * step(8.84, k);
                    float zebra = Band(k, 7.47, 1.024, ak) * Band(frac(r), .5, .282, aa) * step(r, 5);
                    float incoming = step(0, offset.x * offset.y * (1 - vertical * 2));
                    float stop = Band(k, 9.39, .143, ak) * Band(r, 2.73, 2.657, aa) * incoming;
                    float arrow = Band(k, 15.53, 1.04, ak) * Band(r, 2.71, .127, aa);
                    arrow += Band(k, 14.01, .618, ak) * Band(r, 2.71, saturate(k - 13.387) * .56, aa);
                    arrow *= incoming * (1 - smoothstep(.35, 1.26, ak));
                    float paint = saturate(stripe + zebra + stop + arrow + edge);
                    float tires = Band(abs(r - 2.74), .818, .276, aa + .43) * smoothstep(6, 14, k);
                    base *= 1 + .263 * aggregate + .116 * grit + .132 * patches - .083 * tires;
                    base *= 1 - .21 * smoothstep(5.54, 5.99, r);
                    half3 paintColor = lerp(half3(.9,.907,.838), half3(.966,.76,.364), edge);
                    half wear = saturate(.89 + .43 * aggregate + .23 * grit);
                    base = lerp(base, paintColor, paint * wear);
                }

                #ifndef UNITY_COLORSPACE_GAMMA
                    base = SRGBToLinear(base);
                #endif
                float4 shadow = TransformWorldToShadowCoord(i.world);
                Light key = GetMainLight(shadow, i.world, half4(1,1,1,1), true, false);
                half sun = saturate(key.direction.y * .87h + .13h) * key.shadowAttenuation;
                half3 ambient = lerp(half3(.47,.57,.68), half3(.107,.147,.245), _KiyiNight);
                half3 color = base * (ambient + key.color * sun * .83h);

                // Light pools at both sides of the road follow the actual eight-by-eight grid.
                float2 along = float2(lerp(offset.y, offset.x, vertical), lerp(-block.x, block.y, vertical));
                float2 l = along + float2(7,-13.4);
                float2 m = along - float2(7,-13.4);
                float pool = saturate(1 - min(dot(l,l), dot(m,m)) * .0118);
                color += (base + .096h) * half3(.56,.325,.12) * pool * pool * _KiyiNight;
                return half4(BlendDistanceFog(color, i.position),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
