Shader "Kiyi/Aegean Sky"
{
    Properties
    {
        _Zenith ("Zenith",Color)=(.12,.58,.89,1)
        _Horizon ("Horizon",Color)=(.8,.9,1,1)
        _Disc ("Sun",Color)=(1,.88,.64,1)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            half3 _Zenith, _Horizon, _Disc;
            float3 _SunDirection;
            float _KiyiNight;
            float _KiyiTime;
            struct Output { float4 position:SV_POSITION; float3 ray:TEXCOORD0; };
            Output Vert(float3 p:POSITION)
            {
                Output o;
                o.position=TransformObjectToHClip(p);
                o.ray=p;
                return o;
            }
            float hash(float2 p) {
                float3 m=frac(float3(p.xyx)*float3(.1031,.103,.0973));
                m+=dot(m,m.yzx+33.33);
                return frac((m.x+m.y)*m.z);
            }
            float noise(float2 p) {
                float2 i=floor(p), f=frac(p); f=f*f*(3-2*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
            }
            half4 Frag(Output i):SV_Target
            {
                float3 d=normalize(i.ray);
                float t=saturate(d.y);
                float2 uv=d.xz/(.095+t)*float2(1.33,2.15)+float2(_KiyiTime*.004,9.2);
                float bands=noise(uv)*.58+noise(uv*2.2)*.25+noise(uv*5.4)*.13+noise(uv*12)*.04;
                half3 c=lerp(_Horizon,_Zenith,pow(t,.58));
                float sun=saturate(dot(d,_SunDirection));
                float moon=saturate(dot(d,-_SunDirection));
                float2 cell=d.xz/(.53+t)*155;
                float stars=step(.983,hash(floor(cell)))*(1-smoothstep(.05,.19,length(frac(cell)-.5)));
                c += stars*.87*_KiyiNight*smoothstep(.02,.35,t);
                c += pow(sun,26)*_Disc*.45+pow(sun,185)*_Disc*1.3;
                c += smoothstep(.99923,.99938,sun)*_Disc*4.4;
                c += (pow(moon,120)*.18 + smoothstep(.99935,.99951,moon)*2.2)*half3(.72,.87,1)*_KiyiNight;
                half3 cloud=lerp(half3(.99,.96,.92),half3(.81,.88,.95),smoothstep(.56,.8,bands));
                cloud*=lerp(half3(1.,1.,1.),half3(.06,.08,.17),_KiyiNight);
                c=lerp(c,cloud,smoothstep(.56,.715,bands)*smoothstep(.046,.22,t)*.78);
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
