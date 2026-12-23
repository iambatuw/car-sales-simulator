Shader "Kiyi/Coastal Color"
{
    Properties
    {
        _BaseColor("Tint",Color)=(1,1,1,1)
        [HDR] _EmissionColor("Emission",Color)=(0,0,0,0)
        _Smoothness("Smoothness",Range(0,1))=0.14
        _Metallic("Metal",Range(0,1))=0
        [HideInInspector] _Cull("Cull",Float)=2
        [HideInInspector] _ZWrite("Depth",Float)=1
        [HideInInspector] _AlphaClip("Cut",Float)=0
        [HideInInspector] _BaseMap("Texture",2D)="white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Name "Coast"
            Tags {"LightMode"="UniversalForwardOnly"}
            Cull [_Cull]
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

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _EmissionColor;
                half _Smoothness;
                half _Metallic;
            CBUFFER_END
            float _KiyiNight;
            struct Vertex
            {
                float3 position : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
            };
            struct Surface
            {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normal : TEXCOORD1;
                half3 color : TEXCOORD2;
            };

            Surface Vert(Vertex v)
            {
                Surface o;
                o.world = TransformObjectToWorld(v.position);
                o.position = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(v.normal);
                o.color = v.color.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    o.color = SRGBToLinear(o.color);
                #endif
                o.color *= _BaseColor.rgb;
                return o;
            }

            half4 Frag(Surface i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half3 view = GetWorldSpaceNormalizeViewDir(i.world);
                float4 shadow = TransformWorldToShadowCoord(i.world);
                Light key = GetMainLight(shadow,i.world,half4(1,1,1,1),true,false);
                half sun = saturate(dot(n,key.direction)*.87h+.13h)*key.shadowAttenuation;
                half t = n.y*.5h+.5h;
                half3 bounce = lerp(half3(.306,.25,.225),half3(.47,.57,.68),t);
                bounce = lerp(bounce,half3(.085,.117,.195)*(.68+t*.58),_KiyiNight);
                half3 light = bounce + key.color*sun*.83h;
                half3 r = reflect(-view,n);
                half shine = pow(saturate(dot(r,key.direction)),lerp(9,100,_Smoothness));
                half edge = pow(1-saturate(dot(n,view)),4);
                half3 environment = lerp(half3(.052,.072,.09),half3(.54,.76,1.0),smoothstep(-.1,.4,r.y));
                half3 specular = environment * (_Metallic*.40h+edge*.29h)*(1-_KiyiNight*.73h);
                specular += key.color*key.shadowAttenuation*shine*.68h;
                half3 outputColor = i.color*light + specular*_Smoothness*_Smoothness + _EmissionColor.rgb;
                return half4(BlendDistanceFog(outputColor,i.position),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}

