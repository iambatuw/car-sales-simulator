using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Structures;

namespace Kiyi
{
    public sealed partial class Sites
    {
        void Villa(int i,bool owned)
        {
            Gardens();
            bool mansion=i==4;
            float half=mansion?15:11;
            string stone=mansion?"E8E1C9":White;
            string trim=mansion?DarkWood:Graphite;
            s.Box(0,.045f,0,38,.025f,39,Lawn);
            s.Box(0,.066f,-8,4,.025f,23,Steel);
            for(int j=0;j<15;j++) s.Box(0,.085f,1.65f-j*1.43f,3.6f,.03f,1.35f,Concrete);
            s.Box(0,.15f,7,half*2+3,.24f,15,stone);
            for(int f=0;f<(mansion?3:2);f++)
            {
                float x=f==0 ? 0 : f==1?-2:4;
                float w=half-1.75f*f;
                float y=.28f+f*3.55f;
                s.Box(x,y+1.7f,7,2*w,3.4f,10.75f,stone,true);
                s.Box(x,y+1.68f,1.54f,2*w-.45f,2.93f,.24f,Glass,false,Gloss);
                s.Box(x,y+3.51f,6,2*w+1.2f,.33f,13.25f,trim);
                s.Box(x,y+3.4f,.055f,2*w+1.16f,.075f,.18f,Warm,false,Glow);
                s.Box(x,y+.26f,1.25f,2*w,.31f,.73f,stone);
                for(int k=-4;k<=4;k++)
                {
                    s.Box(x+w*.24f*k,y+1.75f,1.34f,.145f,3.45f,.2f,Graphite);
                    if(k==-3||k==2)
                        s.Box(x+w*.24f*k,y+1.75f,.75f,1.26f,3.5f,1.86f,stone);
                }
                for(int k=0;k<14;k++)
                    s.Box(x+w-3.83f+k*.26f,y+1.79f,1.07f,.125f,3.5f,.34f,Wood);
                if(f>0)
                {
                    s.Box(x,y+.54f,-.5f,2*w,1.08f,.12f,Sky,false,Window);
                    s.Box(x,y+1.12f,-.5f,2*w,.08f,.15f,Graphite);
                }
            }
            s.Box(0,1.48f,.82f,2.72f,2.8f,.28f,DarkWood,true);
            s.Box(.99f,1.45f,.57f,.075f,1.51f,.13f,Gold);
            s.Box(0,3.1f,.56f,4.46f,.76f,.4f,Ink);
            s.Sign(mansion?"YALI KONAK":"PALMİYE VİLLA",0,3.12f,.32f,.34f,Ivory,4.1f);
            if(!owned) Board(i,false);
            for(int r=-1;r<2;r+=2) Pot(2.7f*r,-.8f,1.24f);
            s.Box(-9,.13f,-8.5f,11,.24f,12,stone);
            s.Box(-9,.26f,-8.5f,10,.055f,11,"1BAAC6",true,Gloss);
            for(int j=0;j<30;j++)
                s.Box(-9+2.7f*Mathf.Sin(j*7.81f),.302f,-13.3f+j*.34f,1.7f+.64f*Mathf.Sin(j*2.4f),.01f,.047f,Sky);
            for(int j=0;j<3;j++)
            {
                s.Box(-16,.37f,-11+j*3.4f,2.93f,.34f,1.3f,Ivory);
                s.Box(-17,.77f,-11+j*3.4f,.58f,.53f,1.3f,j==1?Sun:Aqua);
            }
            for(int j=0;j<2;j++)
            {
                s.Box(9+j*3.7f,.063f,-9,3.37f,.036f,16,Concrete);
                s.Box(9+j*3.7f,.085f,-9,3.1f,.012f,15.73f,Steel);
            }
            for(int k=0;k<12;k++) s.Box(9.84f,.104f,-15+k*1.16f,8.3f,.014f,.041f,White);
            Palm(5,-11,1.1f);
            Palm(15,-6,1.25f);
        }

        void Market(bool open)
        {
            Gardens();
            Pavement(37,0,36,"768691",0);
            for(int r=-1;r<=1;r+=2)
            {
                s.Box(r*14.5f,3,-15,.58f,6,.58f,Ink,true);
                s.Box(r*14.5f,2.77f,-15.31f,.22f,5.28f,.15f,Sun,false,Lit);
            }
            s.Box(0,5.85f,-15,29.8f,1.9f,1.04f,Ink);
            s.Box(0,6.79f,-15,30,.12f,1.2f,Sun,false,Lit);
            s.Sign("CUMARTESİ   /   OTO PAZARI",0,5.9f,-15.54f,.98f,White,24);
            s.Sign("KIYIKENT",0,5.9f,-14.44f,.98f,White,24,180);
            for(int j=0;j<6;j++)
            {
                Vector3 p=TownMap.Slot(TownMap.Market,j)-TownMap.Centre(TownMap.Market);
                string c=j%2==0 ? Sun : Aqua;
                s.Box(p.x,.069f,p.z,6,.03f,7,Graphite);
                for(int side=-1;side<=1;side+=2)
                {
                    s.Box(p.x+side*2.96f,.1f,p.z,.11f,.03f,7,c);
                    s.Box(p.x+side*3.1f,1.9f,p.z+3,.18f,3.8f,.18f,Steel,true);
                }
                s.Box(p.x,3.89f,p.z,7.5f,.2f,7.67f,White);
                s.Box(p.x,3.65f,p.z-3.77f,7.55f,.65f,.2f,Ink);
                s.Box(p.x,3.94f,p.z-3.92f,7.58f,.085f,.14f,c,false,Lit);
                s.Sign("PERON   0"+(j+1),p.x,3.58f,p.z-3.9f,.26f,White);
                for(int k=0;k<6;k++) s.Box(p.x-3.42f+k*1.27f,4.02f,p.z,.63f,.04f,7.64f,c);
            }
            if(!open)
            {
                s.Box(0,1.22f,-13,7,.92f,.22f,Ink,true);
                s.Sign("HER CUMARTESİ",0,1.25f,-13.13f,.47f,Gold,6.79f);
            }
        }

        void Race()
        {
            Pavement(38,0,36,Road,0);
            Gardens();
            Pylon(15,-13,"LİMAN","YARIŞ",Sun);
            for(int side=-1;side<=1;side+=2)
            {
                for(int j=0;j<14;j++)
                    s.Box(10*side,.47f,-15+2*j,.71f,.93f,1.99f,j%2==0?Ivory:Sun,true);
                s.Box(9*side,3,-5,.46f,6,.52f,Graphite,true);
                for(int j=0;j<5;j++)
                    s.Box(14*side,.68f+j*.53f,1+j*2.16f,7,.69f,2.1f,j%2==0?Ink:Steel);
            }
            s.Box(0,5.91f,-5,19,1.64f,.86f,Ink);
            s.Sign("LİMAN SPRINT",0,6.01f,-5.48f,.85f,White,14);
            s.Box(0,5.14f,-5.48f,19,.08f,.2f,Sun,false,Lit);
            for(int j=0;j<36;j++)
            for(int k=0;k<3;k++)
                s.Box(-8.75f+j*.5f,.079f,-5+k*.5f,.5f,.033f,.5f,(j+k)%2==0?White:Night);
            s.Box(0,2.2f,6,13,4.4f,.5f,Ink,true);
            s.Sign("01   /   02",0,2.24f,5.72f,1.19f,Sun);
        }
    }
}
