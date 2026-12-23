Shader "Kiyi/Showroom Glass"
{
    Properties { _BaseColor ("Glass",Color) = (.65,.85,1,.17) }
    SubShader
    {
        Tags {"RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent"}
        Pass
        {
            Tags {"LightMode"="UniversalForwardOnly"}
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Back
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END
            float _KiyiNight;
            struct V {float4 position:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1;};
            V vert(float3 pos:POSITION, float3 normal:NORMAL)
            {
                V o;
                o.world = TransformObjectToWorld(pos);
                o.position = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(normal);
                return o;
            }
            half4 frag(V i):SV_Target
            {
                half3 v = GetWorldSpaceNormalizeViewDir(i.world);
                half3 r = reflect(-v,normalize(i.normal));
                half fresnel = pow(1-saturate(abs(dot(i.normal,v))),3);
                half sky = smoothstep(-.13,.16,r.y);
                float stripe = frac(dot(i.world.xz,float2(.155,.157))+i.world.y*.11);
                float sheen = smoothstep(.28,.30,stripe)*(1-smoothstep(.37,.39,stripe));
                half3 col = lerp(half3(.05,.17,.26),_BaseColor.rgb,sky) + sheen*.34;
                return half4(col*(1-.68*_KiyiNight),_BaseColor.a+.33*fresnel+.12*sheen);
            }
            ENDHLSL
        }
    }
}
