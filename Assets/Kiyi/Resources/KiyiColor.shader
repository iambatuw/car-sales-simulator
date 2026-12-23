Shader "Kiyi/Coastal Color"
{
    Properties
    {
        _BaseColor("Tint",Color)=(1,1,1,1)
        [HDR] _EmissionColor("Emission",Color)=(0,0,0,0)
        _Smoothness("Smoothness",Range(0,1))=0.14
        _Metallic("Metal",Range(0,1))=0
        [HideInInspector] _Wind("Breeze",Float)=0
        [HideInInspector] _TileStyle("Floor",Float)=0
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
                half _TileStyle;
                half _Wind;
                float4 _Interior;
            CBUFFER_END
            float _KiyiNight, _KiyiTime;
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
                if(_Wind>0)
                {
                    float phase=dot(o.world.xz,float2(.63,.43)) + _KiyiTime*1.74;
                    float tip=saturate(v.position.y*(_Wind>.05 ? .17 : 1.6));
                    o.world.xz+=_Wind*tip*tip*float2(sin(phase)+.24*sin(phase*3),cos(phase*.84));
                }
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
                if(_Wind>0) n=normalize(float3(n.x,abs(n.y)*.81+.22,n.z));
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
                // Filter the seams with the pixel footprint to avoid broken lines at grazing angles.
                half3 tint = i.color;
                if (_TileStyle > 0.5)
                {
                    float2 uv = i.world.xz / (_TileStyle == 2 ? 1.6 : 2.0) + float2(.5, 0);
                    float2 fw = max(fwidth(uv), .0001);
                    float2 center = abs(frac(uv)-.5);
                    float2 seam = saturate((center-.5+.004)/fw+.5) * saturate(.012/fw);
                    float detail = 1-smoothstep(.14,.55,max(fw.x,fw.y));
                    float2 cell = floor(uv);
                    float grain = frac(dot(cell, float2(.75488,.56984)));
                    tint *= 1 + (grain-.5)*.064*detail;
                    if (_TileStyle == 2)
                        tint = lerp(tint,half3(.75,.83,.86),.88*detail*step(.5,frac((cell.x+cell.y)*.5)));
                    if (_TileStyle == 3)
                        tint = lerp(tint,half3(.012,.047,.082),detail*(1-smoothstep(.23,.26,center.x+center.y)));
                    tint *= 1 - max(seam.x,seam.y)*.52;
                }
                // Approximate contact shade and the warm pools under the showroom pendants.
                if (_Interior.z>0)
                {
                    float2 at=i.world.xz-_Interior.xy;
                    float2 wall=float2(_Interior.z-abs(at.x),_Interior.w-at.y);
                    float inside=smoothstep(3.5,5.3,at.y)*smoothstep(-.35,.15,min(wall.x,wall.y));
                    float h=i.world.y;
                    if (inside>0 && h<4.3)
                    {
                        float2 delta=float2(at.x-clamp(round(at.x/2.9),-1,1)*2.9,at.y-8.8);
                        float spot=exp2(-dot(delta,delta)*.37);
                        float frame=frac((at.y-5.56)*3/(_Interior.w-6.4))-.5;
                        float gallery=exp2(-frame*frame*9-max(0,wall.x)*1.5-(h-2.45)*(h-2.45)*1.32);
                        float3 warm=float3(1,.76,.47);
                        light+=inside*warm*(.13+.23*spot+.55*gallery)*(.9+1.2*_KiyiNight);
                        light*=1-.29*inside*exp2(-max(0,h-.05)*3)*(1-saturate(n.y));
                        if(h<.109)
                        {
                            float2 desk=max(0,abs(at-float2(-2.35,9.5))-float2(1.68,.70));
                            float2 sofa=max(0,abs(at-float2(4.89,11.38))-float2(1.78,.57));
                            float2 table=at-float2(5.36,9.56);
                            float2 smallTable=at-float2(4.29,9.75);
                            float contact=.62*exp2(-dot(desk,desk)*8)+.53*exp2(-dot(sofa,sofa)*6);
                            contact+=.52*exp2(-dot(table,table)*3)+.52*exp2(-dot(smallTable,smallTable)*4.3);
                            contact+=.42*exp2(-min(wall.x,wall.y)*2.3);
                            light*=1-inside*min(.83,contact);
                        }
                    }
                    if(h<.058)
                    {
                        float2 pot=float2(abs(at.x)-(_Interior.z-1.4),at.y-3.98);
                        float2 planter=max(0,abs(float2(abs(at.x)-(_Interior.z-3.48),at.y-4.14))-float2(1.22,.42));
                        light*=1-.50*exp2(-dot(pot,pot)*3)-.52*exp2(-dot(planter,planter)*9);
                    }
                }
                half3 outputColor = tint*light + specular*_Smoothness*_Smoothness + _EmissionColor.rgb;
                return half4(BlendDistanceFog(outputColor,i.position),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
