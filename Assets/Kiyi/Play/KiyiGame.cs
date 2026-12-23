using System.IO;
using UnityEngine;

namespace Kiyi
{
    [DefaultExecutionOrder(-50)]
    public sealed partial class KiyiGame : MonoBehaviour
    {
        public Business Game {get; private set;}
        public Camera View {get; private set;}
        public Daylight Sun {get; private set;}
        public Sites Sites {get; private set;}
        public ShowroomActors Actors {get; private set;}
        GameStore store;
        Transform city;
        Terrace terrace;
        Grove grove;
        Seabirds birds;
        static readonly Vector3 Eye = new Vector3(0,1.69f,0);
        float atmosphere;
        const int ActorsLayer = 8, GroundLayer = 9;
        const int WorldMask = 1<<0;
        const int WalkMask = WorldMask | (1<<ActorsLayer);

        void Awake()
        {
            Application.targetFrameRate=60;
            string profile=Application.isEditor?"KiyikentEditor":"Kiyikent";
            if(System.Array.Exists(System.Environment.GetCommandLineArgs(),arg=>arg=="-kiyi-practice"))
                profile="KiyikentPractice";
            store=new GameStore(Path.Combine(Application.persistentDataPath,profile));
            Game=Business.Showcase();
            city=new GameObject("Kıyıkent • Dünya").transform;
            city.SetParent(transform,false);
            var ground=new GameObject("Zemin");
            ground.transform.SetParent(city);
            ground.layer=GroundLayer;
            var plane=ground.AddComponent<BoxCollider>();
            plane.size=new Vector3(440,.2f,440);
            plane.center=new Vector3(0,-.1f,0);
            grove=new Grove();
            CityArt.Build(city,grove);
            terrace=new Terrace(city);
            birds=new Seabirds(city);
            Sites=new Sites(city,Game,grove);
            View=new GameObject("Main Camera").AddComponent<Camera>();
            View.gameObject.tag="MainCamera";
            View.gameObject.AddComponent<AudioListener>();
            View.transform.SetParent(transform,false);
            View.clearFlags=CameraClearFlags.Skybox;
            View.nearClipPlane=.055f;
            View.farClipPlane=900;
            View.allowHDR=true;
            View.fieldOfView=59;
            View.transform.position=new Vector3(-6,2.42f,-13.8f);
            View.transform.LookAt(new Vector3(0,1.82f,1));
            Sun=new Daylight(View,Sites,city);
            LightTime();
            Actors=new ShowroomActors(city,Game);
            SetupPlay();
        }

        void LightTime()
        {
            Sun.Set(Game.minutes/60f);
            CityArt.SetNight(Sun.Night);
        }

        void Update()
        {
            float dt=Mathf.Min(Time.unscaledDeltaTime,.08f);
            atmosphere+=dt;
            Shader.SetGlobalFloat("_KiyiTime",atmosphere);
            TickPlay(dt);
        }

        void OnDestroy()
        {
            DisposePlay();
            birds?.Dispose();
            terrace?.Dispose();
            Sun?.Dispose();
            Sites?.Dispose();
            grove?.Dispose();
            Cursor.lockState=CursorLockMode.None;
            Cursor.visible=true;
        }

        partial void SetupPlay();
        partial void TickPlay(float dt);
        partial void DisposePlay();
    }
}
