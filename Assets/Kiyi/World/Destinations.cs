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
            if(mansion) WaterfrontHouse(stone);
            else PalmHouse(stone,trim);

            // A sheltered double door keeps the centre of the path clear.
            s.Box(0,1.48f,.82f,2.72f,2.8f,.28f,DarkWood,true);
            for(int side=-1;side<=1;side+=2)
            {
                s.Box(side*.63f,1.53f,.65f,1.17f,2.42f,.09f,Wood);
                s.Box(side*.63f,1.88f,.58f,.76f,1.31f,.06f,Glass,false,Gloss);
                s.Box(side*.19f,1.38f,.51f,.052f,.87f,.12f,Gold,false,Gloss);
                s.Box(side*1.69f,1.58f,.94f,.49f,3.04f,1.44f,stone,true);
                s.Box(side*1.69f,1.95f,.16f,.25f,.75f,.18f,Ink);
                s.Box(side*1.69f,1.95f,.04f,.15f,.55f,.13f,Ivory,false,Glow);
            }
            s.Box(0,3.1f,.13f,4.46f,.76f,1.12f,Ink);
            s.Sign(mansion?"YALI KONAK":"PALMİYE VİLLA",0,3.12f,-.45f,.34f,Ivory,4.1f);
            s.Box(0,3.52f,.08f,4.82f,.12f,1.84f,trim);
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

        void PalmHouse(string stone,string trim)
        {
            for(int floor=0;floor<2;floor++)
            {
                float x=floor==0?0:-2, w=floor==0?11:9.25f, y=.28f+floor*3.55f;
                s.Box(x,y+1.7f,7,2*w,3.4f,10.75f,stone,true);
                s.Box(x,y+3.51f,6,2*w+1.2f,.33f,13.25f,trim);
                s.Box(x,y+3.32f,6,2*w+.91f,.06f,13.06f,Wood);
                s.Box(x,y+3.27f,-.42f,2*w+.64f,.05f,.11f,Ivory,false,Glow);
                for(int side=-1;side<=1;side+=2)
                {
                    float z=7+side*5.46f;
                    s.Box(x,y+1.68f,z,2*w-.45f,2.93f,.24f,Glass,false,Gloss);
                    for(int k=-4;k<=4;k++)
                        s.Box(x+w*.24f*k,y+1.74f,z+side*.16f,.14f,3.41f,.18f,trim);
                    s.Box(x+w*side,y+1.72f,7,.19f,2.63f,8.42f,Glass,false,Gloss);
                    for(int k=-2;k<=2;k++)
                        s.Box(x+(w+.12f)*side,y+1.72f,7+2.06f*k,.14f,3.12f,.13f,trim);
                }
                for(int k=0;k<14;k++)
                    s.Box(x+w-3.83f+k*.26f,y+1.72f,1.07f,.125f,3.42f,.47f,Wood,false,Solid,-24);
                s.Box(x-w*.72f,y+1.72f,.75f,1.46f,3.45f,1.86f,stone,floor==0);
                if(floor==0) continue;
                s.Box(x,y+.54f,-.5f,2*w,1.08f,.12f,Sky,false,Window);
                s.Box(x,y+1.12f,-.5f,2*w,.08f,.15f,Graphite);
                for(int k=-4;k<=4;k++)
                    s.Box(x+w*.25f*k,y+.54f,-.5f,.06f,1.1f,.14f,Graphite);
            }
            // A tall limestone core anchors the cantilevered sun terrace.
            s.Box(-9.92f,4.5f,3.3f,2.25f,8.58f,5.36f,"DFC5A2",true);
            for(int k=0;k<18;k++)
                s.Box(-9.92f,.48f+k*.47f,.57f,2.28f,.432f,.14f,k%3==0?"E8D4B2":"F5E4C9");
            for(int side=-1;side<=1;side+=2)
            {
                float x=-4+side*4.8f;
                for(int k=0;k<2;k++)
                    s.Box(x,8.68f,1.29f+5*k,.18f,2.6f,.18f,trim);
                s.Box(x,9.92f,3.8f,.26f,.24f,6.34f,trim);
            }
            for(int k=0;k<14;k++) s.Box(-4,10.1f,.82f+k*.46f,10.61f,.17f,.24f,Wood);
            for(int k=0;k<2;k++)
            {
                float x=-7.1f+k*6.1f;
                s.Box(x,7.84f,.9f,3.12f,.74f,.94f,stone);
                for(int j=-1;j<=1;j++)
                    grove.Place(planting,Plant.Agave,new Vector3(x+j,8.18f,.9f),1.1f);
            }
        }

        void WaterfrontHouse(string stone)
        {
            const string shutter="24635F", cedar="884634";
            for(int f=0;f<3;f++)
            {
                float w=f==2?6.8f:15, y=.28f+3.55f*f;
                s.Box(0,y+1.7f,7,2*w,3.4f,10.75f,stone,true);
                s.Box(0,y+3.45f,7,2*w+.82f,.32f,11.55f,cedar);
                s.Box(0,y+3.28f,7,2*w+.49f,.13f,11.03f,Ivory);
                int bays=f==2?1:3;
                for(int j=-bays;j<=bays;j++)
                {
                    float x=j*4.23f;
                    if(j!=0 || f!=0)
                    {
                        bool projecting=f>0 && (f==2?j==0:Mathf.Abs(j)==2);
                        float z=projecting?-.16f:1.59f;
                        if(projecting)
                        {
                            s.Box(x,y+1.69f,.79f,4.02f,3.38f,1.9f,stone);
                            s.Box(x,y,.68f,4.31f,.23f,2.32f,cedar);
                            s.Box(x,y+3.42f,.68f,4.53f,.25f,2.69f,cedar);
                            for(int sign=-1;sign<=1;sign+=2)
                            {
                                float a=x+sign*1.64f;
                                s.Rod(new Vector3(a,y-.92f,1.63f),new Vector3(a,y,-.23f),.125f,cedar,6);
                                s.Box(x+sign*2.02f,y+1.76f,.69f,.09f,2.3f,1.31f,Glass,false,Gloss);
                            }
                        }
                        ManorWindow(x,y,z,shutter);
                    }
                    s.Box(x,y+1.73f,12.41f,2.23f,2.34f,.19f,Glass,false,Gloss);
                    s.Box(x,y+1.73f,12.53f,.11f,2.4f,.08f,Ivory);
                    s.Box(x,y+2.26f,12.54f,2.29f,.09f,.1f,Ivory);
                }
                for(int side=-1;side<=1;side+=2)
                for(int k=-1;k<=1;k++)
                {
                    if(f==2) continue;
                    float z=7+3.42f*k;
                    s.Box(w*side,y+1.74f,z,.15f,2.34f,2.24f,Glass,false,Gloss);
                    s.Box((w+.09f)*side,y+1.74f,z,.15f,2.39f,.12f,Ivory);
                    s.Box((w+.09f)*side,y+2.26f,z,.15f,.09f,2.33f,Ivory);
                    s.Box((w+.13f)*side,y+.51f,z,.36f,.15f,2.61f,cedar);
                }
                if(f==0) continue;
                // Overlapping courses of terracotta narrow towards a ridge.
                int rows=f==1?12:20;
                for(int j=0;j<rows;j++)
                {
                    string tile=j%3==1?"B75540":"C46547";
                    float roofY=y+3.67f+j*.123f, depth=12.57f-j*.62f;
                    if(f==2)
                        s.Box(0,roofY,7,2*w+1.64f-j*.62f,.158f,depth,tile);
                    else
                    {
                        // The inner edges meet the upper storey below its side windows.
                        for(int side=-1;side<=1;side+=2)
                            s.Box(side*(11.26f-j*.155f),roofY,7,9.12f-j*.31f,.158f,depth,tile);
                    }
                }
                if(f==1) continue;
                s.Box(0,y+6.1f,7,3.57f,.23f,.65f,cedar);
                for(int side=-1;side<=1;side+=2)
                {
                    s.Box(side*5.1f,12.05f,9.45f,.98f,2.71f,.93f,stone);
                    s.Box(side*5.1f,13.42f,9.45f,1.28f,.24f,1.26f,cedar);
                }
            }
        }

        void ManorWindow(float x,float y,float z,string shutter)
        {
            s.Box(x,y+1.74f,z-.05f,2.49f,2.49f,.17f,DarkWood);
            s.Box(x,y+1.74f,z-.15f,2.28f,2.31f,.08f,Glass,false,Gloss);
            s.Box(x,y+2.18f,z-.22f,2.32f,.085f,.09f,Ivory);
            s.Box(x,y+.46f,z-.14f,3.02f,.14f,.46f,Ivory);
            for(int side=-1;side<=1;side+=2)
            {
                s.Box(x+side*.39f,y+1.74f,z-.22f,.08f,2.37f,.09f,Ivory);
                float a=x+side*1.56f;
                s.Box(a,y+1.74f,z-.11f,.54f,2.44f,.22f,shutter);
                for(int k=0;k<7;k++) s.Box(a,y+.82f+k*.3f,z-.23f,.43f,.065f,.08f,"42867B");
            }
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
                // Matching arches frame the two ends of each striped canopy.
                for(int k=0;k<17;k++)
                {
                    float u=(k-8)/8f;
                    float roof=4.04f+1.12f*(1-u*u);
                    s.Box(p.x+u*3.6f,roof,p.z,.451f,.32f,7.7f,k%2==0?c:Ivory);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    float z=p.z+side*3.86f;
                    s.Box(p.x,3.8f,z,7.76f,.56f,.21f,Ink);
                    s.Box(p.x,3.54f,z,7.78f,.07f,.24f,c,false,Lit);
                    s.Sign("PERON   0"+(j+1),p.x,3.83f,z+side*.13f,.27f,White,4,side<0?0:180);
                    Vector3 prev=new Vector3(p.x-3.83f,4.01f,z);
                    for(int k=1;k<=16;k++)
                    {
                        float u=(k-8)/8f;
                        var next=new Vector3(p.x+3.83f*u,4.01f+1.12f*(1-u*u),z);
                        s.Rod(prev,next,.11f,Ink,6);
                        if(k%2==0 && k<16)
                            s.Box(next.x,(next.y+4)*.5f,z,.077f,next.y-4,.1f,Steel);
                        prev=next;
                    }
                    float x=p.x+side*3.1f;
                    s.Box(x,3.93f,p.z,.17f,.28f,7.83f,Ink);
                    s.Rod(new Vector3(x,2.62f,p.z+3),new Vector3(x,3.87f,p.z-.76f),.086f,Steel,6);
                    s.Box(x,3.77f,p.z,.1f,.065f,5.3f,Ivory,false,Glow);
                    s.Box(x,.52f,p.z+3,.32f,.96f,.32f,Ink);
                    s.Box(x,.86f,p.z+3,.34f,.14f,.34f,c,false,Lit);
                }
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
                // Cantilevered shade over the stepped grandstands.
                s.Box(14*side,5.84f,5.3f,7.77f,.24f,11.37f,Graphite);
                s.Box(14*side,5.8f,-.4f,7.8f,.5f,.18f,Sun);
                for(int k=0;k<3;k++)
                {
                    float z=.21f+k*5.1f;
                    s.Box(17.21f*side,2.92f,z,.22f,5.8f,.22f,Steel);
                    s.Rod(new Vector3(17.21f*side,4.24f,z),new Vector3(13*side,5.78f,z),.12f,Steel,6);
                    s.Box(14*side,5.67f,z,6.5f,.08f,.19f,Ivory,false,Glow);
                }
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
            // Timing booth above two scrutineering bays. The approach stays open.
            s.Box(0,2.1f,12.5f,15.4f,4.2f,.4f,Graphite,true);
            s.Box(0,4.32f,8.8f,15.8f,.36f,8.4f,Ivory);
            s.Box(0,5.64f,9.48f,12.6f,2.36f,4.75f,Ink);
            s.Box(0,5.71f,7.04f,12.12f,1.61f,.1f,Glass,false,Gloss);
            for(int pane=-3;pane<=3;pane++) s.Box(pane*1.76f,5.71f,6.94f,.096f,1.7f,.12f,Steel);
            s.Box(0,6.94f,9.21f,13.59f,.28f,5.9f,Sun);
            s.Box(0,4.27f,4.49f,15.77f,.74f,.26f,Ink);
            for(int post=-1;post<=1;post++)
            {
                s.Box(post*7.43f,2,8.89f,.46f,4,7.84f,Steel,true);
                s.Box(post*7.43f,1.99f,4.89f,.5f,4,.18f,Sun);
                for(int n=0;n<4;n++) s.Box(post*7.43f,.32f+n*.43f,4.77f,.51f,.17f,.09f,Ink);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float x=3.72f*side;
                s.Sign(side<0?"01   KAYIT":"02   KONTROL",x,4.29f,4.33f,.39f,Ivory,5.6f);
                s.Box(x,3.95f,8.4f,.2f,.08f,5.8f,White,false,Glow);
                s.Box(x,1.84f,12.14f,5.84f,3.58f,.18f,Steel);
                for(int n=0;n<13;n++) s.Box(x,.22f+n*.264f,12.02f,5.8f,.043f,.09f,Graphite);
                for(int edge=-1;edge<=1;edge+=2) s.Box(x+edge*1.8f,.081f,5,.12f,.018f,10,Gold);
            }
        }
    }
}
