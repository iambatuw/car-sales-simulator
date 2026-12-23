Shader "Kiyi/Gulf"
{
    Properties
    {
        [NoScaleOffset] _Grain ("Waves", 2D) = "gray" {}
        [HideInInspector] _Cull("Cull", Float) = 2
        [HideInInspector] _ZWrite("Depth", Float) = 1
        [HideInInspector] _AlphaClip("Cut", Float) = 0
    }
    SubShader
    {
        Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry"}
        Pass
        {
            Name "Gulf"
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DistanceFog.hlsl"

            TEXTURE2D(_Grain);
            SAMPLER(sampler_Grain);
            float _KiyiNight;
            struct Vertex { float3 positionOS : POSITION; };
            struct Surface { float4 position : SV_POSITION; float3 world : TEXCOORD0; };
            Surface Vert(Vertex v)
            {
                Surface o;
                o.world = TransformObjectToWorld(v.positionOS);
                o.position = TransformWorldToHClip(o.world);
                return o;
            }

            half4 Frag(Surface i) : SV_Target
            {
                float2 p = i.world.xz;
                float t = _Time.y;
                float2 drift = float2(.0008,-.0017) * t;
                float2 ripple = float2(.0017,.013);
                half a = SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p * ripple + drift).r - .5h;
                half b = SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p * ripple * 2.3 - drift + .00062 * a).r - .5h;
                half swell = sin(p.y * 1.92 + t * 1.14 + a * .75h) * .036h;
                half3 normal = normalize(half3(.15h * a,1,.23h * b + swell));
                half3 view = GetWorldSpaceNormalizeViewDir(i.world);
                Light key = GetMainLight();
                half3 reflected = reflect(-view,normal);
                half edge = pow(1 - saturate(dot(view,normal)), 4);
                half shallow = saturate((p.y + 293) * .013h);
                half3 water = lerp(half3(.012,.173,.298), half3(.017,.552,.535), shallow);
                half3 sky = half3(.327,.651,.75);
                half3 color = lerp(water, sky, edge * .54h) * (1 + .23 * (a + b));
                color *= lerp(half3(.29,.39,.5) + .49h * key.color,half3(.083,.119,.2),_KiyiNight);
                half sparkle = pow(saturate(dot(reflected, key.direction)), 147);
                color += (sparkle * .91h + .58h * smoothstep(.47,.72,a + b)) * key.color;
                half foam = saturate((p.y + 220.49) + a + b);
                color += half3(.168,.368,.358) * foam * (1 - .8h * _KiyiNight);
                return half4(BlendDistanceFog(color, i.position), 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
