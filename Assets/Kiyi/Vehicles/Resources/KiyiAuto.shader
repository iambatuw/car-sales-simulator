Shader "Kiyi/Automotive"
{
    Properties
    {
        [MainColor] _Paint("Body colour", Color) = (1,1,1,1)
        _PlateDigits("Registration", Vector) = (0,0,1,0)
        _Condition("Dirt, brake, headlamps, reverse", Vector) = (0,0,0,0)
        _PlateType("Plate lettering", 2D) = "black" {}
        [HideInInspector] _Cull("Cull", Float) = 2
        [HideInInspector] _ZWrite("Depth", Float) = 1
        [HideInInspector] _AlphaClip("Cut", Float) = 0
        [HideInInspector] _BaseMap("Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            Name "Cila"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Back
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
                half4 _Paint;
                float4 _PlateDigits;
                half4 _Condition;
            CBUFFER_END
            float _KiyiNight;
            TEXTURE2D(_PlateType);
            SAMPLER(sampler_PlateType);

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 tint : COLOR;
                float4 properties : TEXCOORD0;
            };

            struct Surface
            {
                float4 positionCS : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half3 baseColour : TEXCOORD2;
                float4 properties : TEXCOORD3;
                float3 local : TEXCOORD4;
            };

            Surface Vert(Attributes v)
            {
                Surface o;
                o.local = v.positionOS;
                o.world = TransformObjectToWorld(v.positionOS);
                o.positionCS = TransformWorldToHClip(o.world);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.properties = v.properties;
                o.baseColour = v.tint.rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    o.baseColour = SRGBToLinear(o.baseColour);
                #endif
                if (abs(v.properties.x - 1) < .1) o.baseColour *= _Paint.rgb;
                return o;
            }

            // A world-aligned coastal sky with sky cards and a darker waterline.
            // Reflections follow the camera even without a dynamic probe per car.
            half3 Coast(half3 ray, half gloss)
            {
                half y = ray.y;
                half width = lerp(.156h, .018h, gloss);
                half wave = ray.z * .105h + ray.x * .233h;
                half haze = smoothstep(-.082h, .193h, y);
                half3 high = lerp(half3(.889h, .95h, 1), half3(.112h, .363h, .745h), saturate(y));
                half3 low = lerp(half3(.08h, .101h, .142h), half3(.148h, .156h, .168h), saturate(-y));
                // Break the horizon with distant rooftops and reflect two broad streaks of cloud.
                half azimuth = dot(ray.xz, half2(11.7h, 8.9h));
                half block = frac(floor(azimuth) * .618h);
                half roof = .027h + .174h * block;
                half silhouette = 1 - smoothstep(roof - width, roof + width, y);
                half3 sky = lerp(low, high, haze * (1 - .76h * silhouette));
                half cloud = y + .28h * ray.x - .43h * ray.z;
                half streak = smoothstep(.47h,.54h,cloud) - smoothstep(.57h,.67h,cloud);
                streak += .46h * (smoothstep(.73h,.75h,cloud) - smoothstep(.76h,.82h,cloud));
                sky += streak * half3(.62h,.58h,.47h) * saturate(2 * y);
                half level = y + wave;
                half card = smoothstep(.136h - width, .136h + width, level)
                          - smoothstep(.21h - width, .21h + width, level);
                half shine = saturate(1 - abs(y - .044h) * 17) * saturate(.42h + .78h * ray.x);
                sky += half3(.485h, .643h, .742h) * card + half3(.969h, .743h, .436h) * shine;
                return sky * lerp(half3(1,1,1), half3(.106h,.163h,.275h), _KiyiNight);
            }

            // Project seat backs, head restraints and dash behind the front glass.
            // The offset changes with the viewing angle without a transparency pass.
            half3 Cabin(half2 uv, half3 view)
            {
                half3 direction = TransformWorldToObjectDir(view);
                half2 p = uv - direction.xy * half2(.35h,.76h);
                p.x = abs(p.x - .5h);
                half2 head = max(abs(p - half2(.27h,.63h)) - half2(.061h,.082h), 0);
                half rest = 1 - smoothstep(.028h,.05h,length(head * half2(1.5h,1)));
                half seat = 1 - smoothstep(.13h,.15h,abs(p.x - .27h) + max(0,p.y - .335h) * .45h);
                seat *= 1 - smoothstep(.442h,.47h,p.y);
                half posts = (1 - smoothstep(.006h,.012h,abs(abs(p.x-.27h)-.042h))) * step(p.y,.54h);
                half cabin = max(max(rest,seat),posts);
                half dash = 1 - smoothstep(.13h,.17h,uv.y + .17h * direction.y);
                half light = smoothstep(.029h,.19h,min(uv.x,1 - uv.x)) * (1 - smoothstep(.72h,1,uv.y));
                return lerp(half3(.009h,.018h,.028h), half3(.064h,.122h,.15h), light * (1 - max(cabin,dash)));
            }

            // The side panes run from tail to nose on both sides. Project the
            // front seat into that space, leaving a light gap under the roof.
            half SideCabin(half2 uv, half3 view)
            {
                half3 dir = TransformWorldToObjectDir(view);
                half2 p = uv - dir.zy * half2(.19h, .56h);
                half2 head = max(abs(p - half2(.58h,.655h)) - half2(.032h,.095h), 0);
                half pad = 1 - smoothstep(.019h,.05h,length(head * half2(1.9h,1)));
                half backrest = 1 - smoothstep(.042h,.069h,abs(p.x + p.y * .113h - .627h));
                backrest *= 1 - smoothstep(.417h,.49h,p.y);
                half frame = smoothstep(0,.147h,min(uv.y,1 - uv.y));
                frame *= smoothstep(0,.086h,min(uv.x,1 - uv.x));
                return frame * (1 - max(pad,backrest)) * smoothstep(-.16h,.34h,p.y);
            }

            half Glyph(float code, float2 uv)
            {
                float2 tex = float2((code + saturate(uv.x)) * .0625, saturate(uv.y));
                return SAMPLE_TEXTURE2D_LOD(_PlateType, sampler_PlateType, tex, 0).r;
            }

            half3 Registration(float2 uv)
            {
                float slot = (uv.x - .11) / .108;
                float y = (uv.y - .088) * 1.224;
                float code = 0;
                float x = 0;
                if (slot < 2.23)
                {
                    code = slot < 1 ? 3 : 5;
                    x = slot - (slot < 1 ? 0 : 1);
                }
                else if (slot < 4.73)
                {
                    slot -= 2.45;
                    code = slot < 1 ? 10 : 11;
                    x = slot - (slot < 1 ? 0 : 1);
                }
                else
                {
                    slot -= 4.91;
                    code = slot < 1 ? _PlateDigits.x : slot < 2 ? _PlateDigits.y : _PlateDigits.z;
                    x = slot - (slot < 1 ? 0 : slot < 2 ? 1 : 2);
                }
                half3 plate = lerp(half3(.896h,.922h,.909h), half3(.004h,.009h,.017h), Glyph(code, float2(x,y)));
                if (uv.x < .088)
                {
                    float s = uv.x * 22.72;
                    half mark = Glyph(s < 1 ? 12 : 13, float2(frac(s), (uv.y - .122) * 4.1));
                    plate = lerp(half3(.004h,.036h,.393h), half3(.9h,.92h,1), mark);
                }
                return plate;
            }

            float DustHash(float2 p)
            {
                float3 v = frac(p.xyx * float3(.1031, .1030, .0973));
                v += dot(v, v.yzx + 33.33);
                return frac((v.x + v.y) * v.z);
            }

            half Dust(float3 local)
            {
                float2 p = float2(abs(local.x) * 1.11 + local.z, local.y * 1.39 + local.x * .18);
                float coarse = DustHash(floor(p * 23));
                float fine = DustHash(floor(p * 139));
                half mud = saturate(1 - local.y * 1.69 + .38 * coarse + .31 * fine);
                return _Condition.x * (.061h + mud * (.19h + .49h * _Condition.x) * (.56h + .57h * fine));
            }

            half4 Frag(Surface i) : SV_Target
            {
                half3 n = normalize(i.normalWS);
                half3 view = GetWorldSpaceNormalizeViewDir(i.world);
                half3 ray = reflect(-view, n);
                half facing = saturate(dot(n, view));
                half f = 1 - facing;
                half fresnel = f * f * f;
                float4 shadow = TransformWorldToShadowCoord(i.world);
                Light key = GetMainLight(shadow, i.world, half4(1,1,1,1), true, false);
                half sun = saturate(dot(n, key.direction) * .91h + .09h) * key.shadowAttenuation;
                half3 bounce = lerp(half3(.236h, .204h, .219h), half3(.486h, .607h, .736h), n.y * .5h + .5h);
                bounce *= lerp(half3(1,1,1), half3(.207h, .27h, .405h), _KiyiNight);
                half3 light = bounce + key.color * (.827h * sun);
                half gloss = i.properties.y;
                half finish = floor(i.properties.x + .5h);
                half3 baseColour = i.baseColour;
                half3 emission = 0;
                half dirt = 0;

                if (finish == 1 && _Condition.x > .001h)
                {
                    dirt = Dust(i.local);
                    baseColour = lerp(baseColour, half3(.263h,.177h,.108h), dirt);
                    gloss *= 1 - dirt;
                }
                else if (finish == 7)
                {
                    float2 tread = i.properties.zw;
                    half groove = abs(frac(tread.x * 4) - .5h);
                    half lug = abs(frac(tread.y * 41 + .72h * abs(tread.x - .5h)) - .5h);
                    baseColour *= .43h + .57h * smoothstep(.034h, .09h, min(groove,lug));
                }
                else if (finish == 8)
                {
                    baseColour = Registration(i.properties.zw);
                    emission = baseColour * _KiyiNight * .254h;
                }
                else if (finish == 9)
                {
                    // Rotor grooves follow the axle. The calliper remains fixed
                    // relative to the suspension even as the tire rolls.
                    float2 brake = i.properties.zw;
                    half vents = step(.82h, frac(brake.y * 24)) * step(.68h, frac(brake.x * 3));
                    baseColour *= 1 - .7h * vents;
                    half3 radial = TransformObjectToWorldDir(float3(0, i.local.yz));
                    half3 axle = TransformObjectToWorldDir(float3(1,0,0));
                    half arm = dot(cross(half3(0,1,0), axle), radial);
                    half caliper = smoothstep(.77h,.805h,arm) * (1 - smoothstep(.72h,.77h,brake.x));
                    half bevel = smoothstep(.8h,.9h,arm) * (1 - smoothstep(.55h,.72h,brake.x));
                    baseColour = lerp(baseColour, half3(.95h,.056h,.012h) * (.45h + bevel), caliper);
                }

                half3 sky = Coast(ray, gloss);
                half3 result = baseColour * light;
                if (finish == 1)
                {
                    // Metallic basecoat darkens as it rolls below the horizon.
                    // A long soft reflection follows the shoulders as the car turns.
                    half skySide = smoothstep(-.23h,.37h,ray.y);
                    half sweep = ray.y + .165h * ray.x - .11h * ray.z;
                    half ribbon = smoothstep(.24h,.35h,sweep) - smoothstep(.39h,.57h,sweep);
                    result *= (.75h + .31h * skySide) * (1 - fresnel * .32h);
                    result += (sky * (.068h + .61h * fresnel)
                        + ribbon * (.095h * sky + .14h * result)) * gloss * gloss;
                    result *= .62h + .38h * smoothstep(.071h, .891h, i.local.y);
                }
                else if (finish == 10)
                {
                    half shade = smoothstep(.64h,.99h,i.properties.w);
                    result = Cabin(i.properties.zw,view) * (1 - .84h * _KiyiNight);
                    result += sky * half3(.54h,.75h,.88h) * (.105h + .61h * fresnel);
                    result *= 1 - .51h * shade;
                }
                else if (finish == 11)
                {
                    float2 cell = i.local.xy * float2(23,26.56);
                    half fade = saturate(1.4 - max(fwidth(cell.x),fwidth(cell.y)) * 2);
                    cell.x += frac(floor(cell.y) * .5);
                    float2 q = abs(frac(cell) - .5);
                    float dist = max(q.x, .5 * q.x + .75 * q.y);
                    half edge = smoothstep(.373,.465,dist);
                    result += light * lerp(.012h, edge * .038h, fade);
                }
                else if (finish == 2 || finish == 12)
                {
                    if (finish == 12)
                        result *= .32h + 2.1h * SideCabin(i.properties.zw,view);
                    else
                        result *= .57h;
                    result += sky * half3(.395h,.684h,.837h) * (.164h + .49h * fresnel);
                    half reflection = ray.y + ray.x * .235h - ray.z * .419h;
                    half band = smoothstep(.367h, .387h, reflection) - smoothstep(.506h,.536h,reflection);
                    result += half3(.023h,.043h,.061h) * band * (1 - .77h * _KiyiNight);
                }
                else if (finish == 3)
                {
                    result = result * .48h + baseColour * sky * (.97h + .32h * fresnel);
                }
                else if (finish == 4)
                    emission = baseColour * (.73h + 2.69h * max(_Condition.z, _KiyiNight));
                else if (finish == 5)
                    emission = baseColour * (.249h + .811h * max(_Condition.z, _KiyiNight) + 2.91h * _Condition.y);
                else if (finish == 6)
                    emission = baseColour * (2.21h * _Condition.w);
                else
                    result += sky * (.036h + .219h * fresnel) * gloss * gloss;

                half highlight = pow(saturate(dot(ray, key.direction)), 161);
                result += key.color * highlight * key.shadowAttenuation * gloss * gloss;
                result += emission;
                return half4(BlendDistanceFog(result, i.positionCS), 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
