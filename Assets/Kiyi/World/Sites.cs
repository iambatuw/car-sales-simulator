using System.Collections.Generic;
using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Structures;

namespace Kiyi
{
    public sealed partial class Sites
    {
        const string Wood="C98A55", DarkWood="8C523C", Steel="869FAB", Sky="72D5EB", Lawn="63AD73";
        readonly Transform world;
        readonly Material[] palette;
        readonly Transform[] plots = new Transform[9];
        readonly List<Transform> brushes = new List<Transform>();
        Structures s;
        public Sites(Transform world,Business game)
        {
            this.world=world;
            var shader=Resources.Load<Shader>("KiyiColor");
            var glass=Resources.Load<Shader>("KiyiGlass");
            palette = new [] {
                new Material(shader){name="Mimari"},
                new Material(shader){name="Tabela"},
                new Material(shader){name="Cila"},
                new Material(glass){name="Cam"},
                new Material(shader){name="Aydınlatma"}
            };
            palette[Gloss].SetFloat("_Smoothness",.74f);
            palette[Gloss].SetFloat("_Metallic",.2f);
            palette[Window].SetColor("_BaseColor",Alpha("93D6ED",.16f));
            for(int i=0;i<plots.Length;i++) Build(i,game);
            SetNight(0);
        }

        public void SetNight(float night)
        {
            palette[Lit].SetColor("_EmissionColor",new Color(.07f,.1f,.1f)*(.38f+night*2.1f));
            palette[Glow].SetColor("_EmissionColor",new Color(1,.92f,.68f)*(.32f+night*1.3f));
        }

        public void Tick(float dt)
        {
            for(int i=0;i<brushes.Count;i++) brushes[i].Rotate(0,dt*(i%2==0?145:-145),0);
        }

        public void Build(int index,Business game,Decor preview=null)
        {
            if(plots[index])
            {
                var old=plots[index].gameObject;
                old.SetActive(false);
                foreach(var f in old.GetComponentsInChildren<MeshFilter>(true)) Object.Destroy(f.sharedMesh);
                Object.Destroy(old);
            }
            var t=plots[index]=new GameObject(TownMap.Places[index]).transform;
            t.SetParent(world,false);
            t.position=TownMap.Centre(index);
            s=new Structures(t,palette);
            if(index<3) Showroom(index,game,preview??game.styles[index]);
            else if(index<5) Villa(index,game.Owns(index));
            else if(index==TownMap.Market) Market(game.MarketOpen);
            else if(index==TownMap.Race) Race();
            else Workshop(index==TownMap.Wash,t);
            s.Finish();
            s=null;
        }

        void Pot(float x,float z,float scale=1)
        {
            Vector3 pos=new Vector3(x,.045f,z);
            s.Rod(pos,pos+Vector3.up*(.55f*scale),.28f*scale,"E4E6DA",8,.38f*scale);
            s.Rod(pos+Vector3.up*.55f*scale,pos+Vector3.up*.61f*scale,.38f*scale,Wood,10);
            for(int j=0;j<10;j++)
            {
                float a=j*2.4f;
                float height=1.0f+j*.087f;
                var leaf=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(.4f-j*.018f);
                Vector3 bend=pos+(leaf*.56f+Vector3.up*(height*.86f))*scale;
                string col=j%3==0?"67B966":j%3==1?Jade:"448456";
                s.Rod(pos+Vector3.up*.6f*scale,bend,.046f*scale,col,5,.115f*scale);
                s.Rod(bend,pos+(leaf*1.55f+Vector3.up*height)*scale,.115f*scale,col,5,.006f);
            }
        }

        void Palm(float x,float z,float scale)
        {
            Vector3 start=new Vector3(x,.04f,z), peak=start+new Vector3(.45f,5.2f,.36f)*scale;
            s.Rod(start,peak,.23f*scale,"8F6850",9,.135f*scale);
            for(int i=0;i<11;i++)
            {
                float a=i*2.4f;
                var dir=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                var bend=peak+(dir*1.34f+Vector3.up*(.42f+i*.082f))*scale;
                var tip=peak+(dir*(3-i*.071f)+Vector3.up*(i*.22f-1.22f))*scale;
                var col=i%3==0 ? "56B16D" : i%3==1 ? "259368" : "217655";
                s.Rod(peak,bend,.095f*scale,col,5,.36f*scale);
                s.Rod(bend,tip,.36f*scale,col,5,.02f);
            }
        }

        void Gardens()
        {
            for(int i=-1;i<2;i+=2)
            {
                float x=20.5f*i;
                s.Box(x,.19f,1.4f,2.4f,.34f,32,Ivory,true);
                s.Box(x,.39f,1.4f,2.1f,.12f,31.8f,Lawn);
                for(int j=0;j<4;j++) Palm(x,-12+j*9,.87f+.17f*(j%2));
                for(int j=0;j<23;j++)
                {
                    var a=new Vector3(x+.54f*Mathf.Sin(4.8f*j),.42f,-14+j*1.37f);
                    s.Rod(a,a+Vector3.up*.43f,.56f,j%3==1?"74B659":Jade,7,.4f);
                    s.Rod(a+Vector3.up*.4f,a+Vector3.up*.68f,.32f,j%3==1?"FF7A82":"F6C765",6,.1f);
                }
            }
        }

        void Logo(float x,float y,float z,float scale)
        {
            for(int j=0;j<3;j++)
                s.Rod(new Vector3(x+(j*.46f-.64f)*scale,y-.49f*scale,z),
                      new Vector3(x+(j*.46f-.23f)*scale,y+.49f*scale,z),.164f*scale,j==2?Sun:Aqua,4,-1,Lit);
        }

        void Board(int i,bool owned)
        {
            float z=i<3 ? -10.4f : -7.9f;
            s.Box(0,1.1f,z,.15f,2.1f,.15f,Ink,true);
            s.Box(0,1.65f,z,3.4f,1.4f,.12f,Ink,true);
            s.Box(0,2.3f,z,3.42f,.1f,.13f,owned?Aqua:Sun);
            s.Sign(owned?"MÜLKÜM":"SATILIK",0,1.85f,z-.07f,.36f,owned?Aqua:Ivory,3);
            string subtitle=i<3 ? Property.All[i].slots+" ARAÇ" : Property.All[i].size+" M2";
            s.Sign(subtitle,0,1.32f,z-.07f,.21f,White);
        }

        void Pylon(float x,float z,string top,string bottom,string accent)
        {
            s.Box(x,.34f,z,2.9f,.65f,1.32f,Ink,true);
            s.Box(x,3.2f,z,1.6f,5.8f,.55f,Graphite,true);
            s.Box(x,5.85f,z,3.44f,2.9f,.66f,Ink,true);
            for(int k=-1;k<=1;k+=2)
            {
                s.Box(x+k*.69f,2.47f,z-.31f,.044f,3.73f,.07f,accent,false,Lit);
                s.Box(x+k*1.66f,5.85f,z,.13f,2.9f,.7f,accent,false,Lit);
            }
            s.Box(x,5.84f,z-.35f,2.8f,.055f,.06f,accent,false,Lit);
            s.Sign(top,x,6.46f,z-.36f,.67f,White,2.87f);
            s.Sign(bottom,x,5.18f,z-.36f,.48f,accent,2.87f);
            s.Sign(top,x,6.46f,z+.36f,.67f,White,2.87f,180);
            s.Sign(bottom,x,5.18f,z+.36f,.48f,accent,2.87f,180);
        }

        void Pavement(float w,float z,float d,string baseColor,int pattern)
        {
            s.Box(0,.04f,z,w,.02f,d,baseColor,false,Gloss);
            float pitch=pattern==1?1.6f:2;
            for(float i=-w*.5f;i<w*.5f;i+=pitch)
                s.Box(i,.052f,z,.022f,.002f,d,Graphite);
            for(float k=-d*.5f;k<d*.5f;k+=pitch)
                s.Box(0,.052f,z+k,w,.002f,.022f,Graphite);
            if(pattern==1)
                for(float i=-w*.5f;i<=w*.5f-pitch+.01f;i+=pitch)
                for(float j=-d*.5f;j<=d*.5f-pitch+.01f;j+=pitch)
                    if(Mathf.RoundToInt((i+j)/pitch)%2==0)
                        s.Box(i+pitch*.5f,.054f,j+z+pitch*.5f,pitch-.04f,.003f,pitch-.04f,"CFDADB",false,Gloss);
            if(pattern==2)
                for(float i=-w*.5f+1;i<w*.5f;i+=2)
                for(float j=-d*.5f+1;j<d*.5f;j+=2)
                    s.Box(i,.054f,j+z,.73f,.003f,.73f,Ink,false,Gloss,45);
        }
    }
}
