using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static Kiyi.Palette;

namespace Kiyi
{
    public sealed class Daylight
    {
        readonly Light sun;
        UniversalRenderPipelineAsset pipeline;
        float previousScale,previousDistance;
        readonly Material sky;
        readonly Sites sites;
        readonly UniversalAdditionalCameraData data;
        readonly Volume volume;
        readonly Color blue=Hex("087BFA"), dark=Hex("070F2A"), sea=Hex("82E3FF"), dusk=Hex("FFAA82");
        readonly Color nightHorizon=Hex("263F6A"), lateSky=Hex("4967BE"), moon=Hex("A9C4FE"), noon=Hex("FFF1DB");
        public float Night {get; private set;}
        public bool IsNight => Night>.45f;
        public Daylight(Camera cam,Sites sites,Transform world)
        {
            this.sites=sites;
            sun=new GameObject("Güneş ve ay").AddComponent<Light>();
            sun.transform.SetParent(world);
            sun.type=LightType.Directional;
            sun.shadows=LightShadows.Soft;
            sun.shadowStrength=.86f;
            sun.shadowBias=.07f;
            sun.shadowNormalBias=.29f;
            RenderSettings.sun=sun;
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Exponential;
            RenderSettings.fogDensity=.00265f;
            sky=new Material(Resources.Load<Shader>("KiyiSky"));
            RenderSettings.skybox=sky;
            data=cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing=true;
            data.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
            volume=new GameObject("Akdeniz renkleri").AddComponent<Volume>();
            volume.transform.SetParent(world);
            volume.isGlobal=true;
            volume.priority=12;
            var profile=volume.profile;
            profile.Add<Tonemapping>().mode.Override(TonemappingMode.Neutral);
            var bloom=profile.Add<Bloom>();
            bloom.intensity.Override(.25f); bloom.threshold.Override(1.12f);
            var color=profile.Add<ColorAdjustments>();
            color.contrast.Override(13);
            color.saturation.Override(23);
            color.postExposure.Override(.24f);
            var vignette=profile.Add<Vignette>();
            vignette.intensity.Override(.12f);
            vignette.smoothness.Override(.37f);
        }

        public void Quality(int tier)
        {
            data.renderPostProcessing=tier!=0;
            if(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
            {
                if(!pipeline)
                {
                    pipeline=urp;
                    previousScale=urp.renderScale;
                    previousDistance=urp.shadowDistance;
                }
                urp.renderScale=tier==0?.75f:tier==1?.9f:1;
                urp.shadowDistance=tier==0?32:tier==1?55:84;
            }
        }

        public void Set(float hour)
        {
            float a=(hour-6)*Mathf.PI/12f;
            float rise=Mathf.Sin(a);
            float t=Mathf.InverseLerp(-.18f,.24f,rise);
            Night=1-Mathf.SmoothStep(0,1,t);
            float sunset=Mathf.Pow(1-Mathf.Clamp01(Mathf.Abs(rise)*2.48f),1.35f);
            var dir=new Vector3(Mathf.Cos(a),rise*.88f,-rise*.51f-.09f).normalized;
            var lightDir=dir*(rise>=0?1:-1);
            lightDir.y=Mathf.Max(.11f,lightDir.y);
            sun.transform.rotation=Quaternion.LookRotation(-lightDir,Vector3.up);
            sun.intensity=Mathf.Lerp(.32f,1.51f,1-Night)*(1-.48f*sunset);
            sun.color=Color.Lerp(Color.Lerp(noon,dusk,sunset),moon,Night);
            var top=Color.Lerp(Color.Lerp(blue,lateSky,sunset),dark,Night);
            var horizon=Color.Lerp(Color.Lerp(sea,dusk,sunset),nightHorizon,Night);
            sky.SetColor("_Zenith",top);
            sky.SetColor("_Horizon",horizon);
            sky.SetColor("_Disc",Color.Lerp(noon,dusk,sunset));
            sky.SetVector("_SunDirection",dir);
            RenderSettings.fogColor=horizon;
            RenderSettings.ambientSkyColor=Color.Lerp(Hex("BCD9F4"),Hex("5F779F"),Night);
            RenderSettings.ambientEquatorColor=Color.Lerp(Hex("B6D1DB"),Hex("516789"),Night);
            RenderSettings.ambientGroundColor=Color.Lerp(Hex("BC9D82"),Hex("403956"),Night);
            Shader.SetGlobalFloat("_KiyiNight",Night);
            sites.SetNight(Night);
        }

        public void Dispose()
        {
            if(RenderSettings.skybox==sky) RenderSettings.skybox=null;
            if(pipeline)
            {
                pipeline.renderScale=previousScale;
                pipeline.shadowDistance=previousDistance;
            }
            Object.Destroy(sky);
        }
    }
}
