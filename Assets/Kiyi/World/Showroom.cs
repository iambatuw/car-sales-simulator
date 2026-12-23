using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Structures;

namespace Kiyi
{
    public sealed partial class Sites
    {
        void Showroom(int i,Business game,Decor decor)
        {
            bool open=i==game.activeShop;
            float half=9+i*2.95f;
            string accent=i==0?Aqua:i==1?Sun:Gold;
            string wall=Walls[decor.wall];
            float back=14+i*1.5f;
            float d=back-5;
            float cz=(back+5)*.5f;
            float h=4.15f+.52f*i;

            Pavement(38,0,36,Floors[decor.floor],decor.pattern);
            Gardens();
            Pylon(17.1f,-14,"KIYI",open?"AÇIK":game.Owns(i)?"MÜLK":"SATILIK",accent);
            if(!open) Board(i,game.Owns(i));

            // Split glazed facade leaves a walk-through centre aisle.
            s.Box(0,h/2,back,2*half,h,.24f,wall,true);
            s.Box(0,.19f,back-.16f,2*half,.25f,.16f,Graphite);
            s.Box(0,h-.15f,back-.2f,2*half,.23f,.15f,Ink);
            for(int side=-1;side<=1;side+=2)
            {
                float x=half*side;
                s.Box(x,h/2,cz,.26f,h,d,wall,true);
                s.Box(x-.18f*side,.16f,cz,.18f,.24f,d,Graphite);
                for(int j=0;j<7+3*i;j++)
                {
                    float pos=x+side*(.08f+.22f*j);
                    s.Box(pos,h*.5f,4.9f,.135f,h,.66f,j%3==0?DarkWood:Wood);
                }
                s.Box(x+side*.7f,h*.5f,5.15f,1.52f,h,.5f,DarkWood,true);
                s.Box(x,h*.5f,5,.32f,h,.72f,Ink);
                s.Box(x*.56f+side*.17f,.22f,5,half-1.5f,.32f,.21f,Steel);
                float size=half-1.45f;
                s.Box(side*(1.45f+size*.5f),h*.5f,5,size,h,.045f,Sky,true,Window);
                for(int j=0;j<=3+i;j++)
                    s.Box(side*(1.45f+size*j/(3+i)),h*.5f,4.95f,.085f,h,.16f,Ink);
                s.Box(side*(1.45f+size*.5f),h*.76f,4.94f,size,.07f,.19f,Ink);
                s.Box(side*(1.45f+size*.5f),1.35f,4.955f,size,.047f,.05f,White);
                s.Box(side*1.46f,1.56f,4.745f,.07f,3.1f,.15f,accent,false,Lit);
                Pot((half-1.4f)*side,3.98f,1.3f);
                Pot((half-1.4f)*side,back-1.4f,1.2f);
                s.Box(x*.5f,h-.06f,cz,.17f,.1f,d-.65f,White,false,Glow);
            }

            s.Box(0,3.17f,4.97f,2.92f,.29f,.35f,Ink);
            s.Sign("OFİS",0,3.17f,4.775f,.176f,Aqua,2.3f);
            s.Box(0,h+.08f,cz-.66f,2*half+4.28f,.26f,d+2.5f,Graphite,true);
            s.Box(0,h+.93f,4.13f,2*half+4.35f,1.83f,1.18f,Ink);
            s.Box(0,h+.115f,3.435f,2*half+4.4f,.085f,.32f,accent,false,Lit);
            s.Box(0,h+1.8f,4.1f,2*half+4.68f,.17f,1.6f,White);
            Logo(-4.31f,h+1.01f,3.35f,.89f);
            s.Sign("KIYI",-1.99f,h+1.04f,3.48f,1.07f,White,2.65f);
            s.Box(-.12f,h+.98f,3.45f,.037f,1.01f,.1f,accent,false,Lit);
            s.Sign("OTO GALERİ",2.57f,h+1.01f,3.48f,.54f,accent,4.69f);

            for(int j=0;j<2+i;j++)
            {
                float z=6.35f+j*2.3f;
                s.Box(0,h-.08f,z,half*1.72f,.1f,.08f,White,false,Glow);
            }
            if(i!=0)
            {
                float yy=h+1.99f;
                s.Box(0,yy+1.85f,cz+1.5f,half*1.89f,3.66f,d-.67f,Graphite);
                s.Box(0,yy+1.84f,6.8f,half*1.86f,2.85f,.24f,Glass,false,Gloss);
                for(int j=-6;j<=6;j++)
                    s.Box(half*j*.144f,yy+1.8f,6.61f,.19f,3.65f,.35f,Steel);
                s.Box(0,yy+3.71f,cz+.6f,half*2.05f,.35f,d+.65f,wall);
                s.Box(0,yy+.19f,6.56f,half*1.94f,.085f,.1f,accent,false,Lit);
                // The upper storey steps back to make room for a planted sun terrace.
                s.Box(0,yy,5.39f,half*1.96f,.23f,3.56f,DarkWood);
                s.Box(0,yy+.98f,4.03f,half*1.94f,.082f,.095f,Steel);
                for(int post=-8;post<=8;post++)
                    s.Box(post*half*.12f,yy+.52f,4.03f,.06f,.96f,.08f,Graphite);
                foreach(int side in new[]{-1,1})
                {
                    float x=side*half*.66f;
                    s.Box(x,yy+.29f,4.74f,4.82f,.4f,.81f,Ivory);
                    for(int j=-3;j<=3;j++)
                        grove.Place(planting,j%2==0?Plant.Agave:Plant.Amber,new Vector3(x+j*.62f,yy+.5f,4.74f),.9f);
                    if(i==1)
                    {
                        // The boulevard branch has cedar sun screens and striped awnings.
                        for(int j=0;j<8;j++)
                            s.Box(side*(7.44f+j*.48f),yy+1.98f,6.18f,.14f,3.18f,.82f,Wood,false,Solid,29);
                        for(int j=0;j<15;j++)
                            s.Box(side*(.35f+j*.46f),yy+3.02f,5.24f,.46f,.14f,2.62f,j%2==0?Ivory:Sun);
                    }
                    else
                    {
                        s.Box(x,yy+3.4f,5.15f,7.66f,.2f,3.28f,White);
                        for(int j=-2;j<=2;j++)
                            s.Box(x+1.56f*j,yy+3.25f,5.15f,.095f,.11f,3.17f,Gold);
                    }
                }
                if(i==2)
                {
                    s.Box(-8,yy+5.45f,12,10,3.2f,7.2f,wall);
                    s.Box(-8,yy+5.3f,8.3f,9.2f,2.2f,.12f,Glass,false,Gloss);
                    s.Box(-8,yy+7.05f,12,11,.23f,8.5f,Graphite);
                    s.Box(-8,yy+6.8f,7.84f,10.9f,.09f,.28f,Gold,false,Lit);
                    for(int j=-3;j<=3;j++)
                        s.Box(-8+j*1.5f,yy+5.31f,8.14f,.094f,2.32f,.2f,Graphite);
                    s.Box(5,yy+4.07f,8,12,.43f,.86f,White);
                    for(int j=0;j<5;j++)
                        grove.Place(planting,Plant.Cypress,new Vector3(1+2*j,yy+4.26f,8),.32f);
                }
            }

            // Vehicle bay stripes and stops. The centre lane stays clear.
            for(int j=0;j<Property.All[i].slots;j++)
            {
                var p=TownMap.Slot(i,j)-TownMap.Centre(i);
                for(int k=-1;k<=1;k+=2)
                {
                    s.Box(p.x+1.87f*k,.061f,p.z,.063f,.009f,5.7f,White);
                    s.Box(p.x+1.67f*k,.061f,p.z-2.83f,.44f,.012f,.062f,White);
                    s.Box(p.x+1.87f*k,.062f,p.z-2.63f,.105f,.012f,.44f,accent);
                }
                WheelStop(p.x,p.z+2.73f);
            }
            if(open)
            {
                s.Box(-17.85f,.063f,8.52f,3.18f,.02f,5.9f,Graphite);
                s.Box(-17.85f,1.16f,12.4f,.12f,2.3f,.14f,Ink,true);
                s.Box(-17.85f,2.6f,12.4f,3.2f,.7f,.22f,Ink);
                s.Sign("ARAÇ ALIM",-17.85f,2.6f,12.27f,.31f,Aqua,2.9f);
            }
            GalleryPrints(plots[i],half,back);
            Office(back,half,h,accent,plots[i]);
        }

        void WheelStop(float x,float z)
        {
            const string rubber="29333B";
            s.Box(x,.084f,z,1.84f,.058f,.247f,"1D2730");
            s.Box(x,.134f,z,1.78f,.064f,.21f,rubber);
            s.Box(x,.181f,z,1.72f,.04f,.156f,"39434B");
            foreach(int side in new[]{-1,1})
            {
                float anchor=x+side*.66f;
                s.Rod(new(anchor,.2f,z),new(anchor,.204f,z),.054f,Night,12);
                s.Rod(new(anchor,.205f,z),new(anchor,.214f,z),.028f,Steel,6,-1,Gloss);
                for(int j=0;j<3;j++)
                {
                    float dx=x+side*(.175f+j*.139f);
                    s.Box(dx,.202f,z,.093f,.006f,.151f,"FFBA34");
                    s.Box(dx,.138f,z-.107f,.093f,.047f,.008f,"FFAA29");
                    s.Box(dx,.138f,z+.107f,.093f,.047f,.008f,"FFAA29");
                }
                s.Box(x+side*.792f,.137f,z-.108f,.088f,.036f,.009f,Ivory,false,Lit);
            }
        }

        void Office(float back,float half,float h,string accent,Transform plot)
        {
            // Brushed brass reveals, timber cornices and a recessed sign surround.
            const string brass="E8B870", walnut="724434";
            for(int side=-1;side<=1;side+=2)
            {
                float length=back-5.3f,mid=5+length*.5f;
                s.Box(side*(half-.22f),.34f,mid,.16f,.045f,length,brass,false,Gloss);
                s.Box(side*(half-.22f),.69f,mid,.17f,.57f,length,walnut);
                s.Box(side*(half-.23f),1,mid,.24f,.075f,length,Wood);
                for(int j=1;j<14;j++)
                    s.Box(side*(half-.31f),.69f,5+j*length/14,.032f,.56f,.044f,Wood);
                s.Box(side*(half-.35f),h-.24f,mid,.44f,.32f,length,Graphite);
                s.Box(side*(half-.42f),h-.415f,mid,.24f,.035f,length,Ivory,false,Glow);
                s.Box(side*3.96f,2,back-.31f,.055f,3.55f,.07f,brass,false,Gloss);
                s.Box(side*3.83f,2,back-.31f,.026f,3.55f,.07f,accent,false,Lit);
                s.Box(0,2+side*1.77f,back-.31f,7.9f,.045f,.07f,brass,false,Gloss);
            }
            s.Box(0,h-.2f,back-.4f,2*half-.8f,.29f,.56f,Graphite);
            s.Box(0,h-.365f,back-.56f,2*half-.8f,.04f,.13f,Ivory,false,Glow);

            // Reception desk, leather writing mat and ribbed fascia.
            float x=-2.35f,z=9.5f;
            s.Box(x,.53f,z,3.35f,.92f,1.34f,Graphite,true);
            s.Box(x,.57f,z-.69f,3.12f,.7f,.065f,Wood);
            for(int j=-10;j<=10;j++)
                s.Box(x+j*.143f,.57f,z-.733f,.105f,.69f,.054f,j%3==0?"AD6646":"BB7950");
            s.Box(x,.55f,z-.777f,2.74f,.18f,.056f,Ink);
            s.Box(x,.55f,z-.808f,2.63f,.045f,.018f,accent,false,Lit);
            s.Box(x,.94f,z,3.53f,.043f,1.51f,brass,false,Gloss);
            s.Box(x,.139f,z,3.38f,.05f,1.37f,brass,false,Gloss);
            s.Box(x,1.04f,z,3.58f,.12f,1.5f,"E3AB72");
            // The employee sits on the +Z side, looking toward the forecourt.
            s.Box(x-.13f,1.107f,z+.404f,1.52f,.012f,.55f,"23515A");
            s.Box(x,1.126f,z-.095f,.51f,.05f,.32f,Steel,false,Gloss);
            s.Box(x,1.396f,z-.16f,.1f,.53f,.074f,Graphite);
            s.Box(x,1.621f,z-.103f,1.1f,.42f,.115f,Graphite);
            s.Box(x,1.657f,z-.043f,1.49f,.878f,.06f,"142537");
            s.Box(x,1.66f,z-.079f,1.446f,.83f,.018f,"354961");
            s.Box(x,1.66f,z-.012f,1.444f,.814f,.008f,Night);
            s.Sign("KIYI",x,1.727f,z-.17f,.097f,Ivory,.52f);
            for(int k=-12;k<=12;k++)
                s.Box(x+k*.037f,1.493f,z-.164f,.017f,.047f,.009f,Night);
            s.Box(x-.644f,1.242f,z-.01f,.04f,.01f,.009f,Aqua,false,Glow);
            s.Box(x,1.129f,z+.391f,.752f,.033f,.286f,Ink);
            for(int row=0;row<5;row++)for(int key=0;key<14;key++)
            {
                if(row==4 && key>=4 && key<=9)continue;
                s.Box(x+.338f-key*.052f,1.153f,z+.284f+row*.052f,.046f,.019f,.045f,
                    row==0 && key==0?Sun:row==0||key==13?Steel:"DBE4E1");
            }
            s.Box(x,1.153f,z+.492f,.303f,.019f,.045f,Ivory);
            var mouse=new Vector3(x-.536f,1.116f,z+.409f);
            s.Dome(mouse,new Vector3(.068f,.061f,.107f),Ivory);
            s.Rod(mouse+new Vector3(-.009f,.057f,-.033f),mouse+new Vector3(.009f,.057f,-.033f),.018f,Ink,14);
            for(int j=0;j<5;j++)
                s.Box(x-1.14f,1.116f+j*.03f,z-.16f,.45f,.03f,.61f,j%2==0?"FFFEF1":Sun,false,0,j*6);
            s.Rod(new Vector3(x+1,1.1f,z),new Vector3(x+1,1.38f,z),.11f,Ivory,12,.13f);
            s.Rod(new Vector3(x+1,1.38f,z),new Vector3(x+1,1.395f,z),.117f,DarkWood,12);
            Seating.Place(plot,palette[Solid],new Vector3(x,.058f,10.95f),new Vector3(4.89f,.089f,11.38f));
            s.Box(0,2.04f,back-.18f,8.45f,3.95f,.22f,Ink);
            Logo(-1.6f,2.37f,back-.42f,1);
            s.Sign("KIYI",.66f,2.4f,back-.34f,.96f,White,2.55f);
            s.Sign("OTO GALERİ",0,1.29f,back-.34f,.29f,accent,3.64f);
            for(int r=-1;r<=1;r+=2)
                for(int j=0;j<10;j++)
                    s.Box(r*(4.44f+j*.24f),1.97f,back-.25f,.155f,3.9f,.36f,j%2==0?Wood:DarkWood);
            // Bordered kilim under the lounge, inset diamonds and striped ends.
            const float lounge=4.89f;
            s.Box(lounge,.064f,10,4.94f,.023f,4.07f,Ink);
            s.Box(lounge,.078f,10,4.8f,.008f,3.93f,Ivory);
            s.Box(lounge,.085f,10,4.67f,.008f,3.8f,"28646B");
            for(int k=-1;k<=1;k+=2)
            {
                for(int j=0;j<3;j++)
                    s.Box(lounge,.092f,10+k*(1.56f+.097f*j),4.61f,.005f,.05f,j==1?Sun:Ivory);
                for(int j=-3;j<=3;j++)
                {
                    float rz=10+j*.425f;
                    s.Box(lounge+k*1.97f,.092f,rz,.228f,.005f,.228f,Ivory,false,Solid,45);
                    s.Box(lounge+k*1.97f,.098f,rz,.146f,.005f,.146f,j%2==0?Sun:Ink,false,Solid,45);
                }
            }
            s.Collider(new Vector3(lounge,.42f,11.38f),new Vector3(3.48f,.29f,1.13f));
            // Nesting round tables clear the visitor's standing position.
            for(int j=0;j<2;j++)
            {
                float tx=5.36f-j*1.07f,tz=9.56f+j*.19f,r=.72f-.26f*j,top=.6f-.14f*j;
                void Round(float y,float thickness,float radius,string tint) =>
                    s.Rod(new(tx,y,tz),new(tx,y+thickness,tz),radius,tint,24,-1,Gloss);
                Round(.093f,.045f,r*.61f,Ink);
                Round(.129f,top-.13f,.086f,brass);
                Round(top-.08f,.04f,r,brass);
                Round(top-.04f,.061f,r,j==0?Ivory:walnut);
            }
            s.Box(5.19f,.644f,9.48f,.44f,.042f,.56f,Graphite,false,Solid,12);
            s.Box(5.19f,.68f,9.48f,.395f,.03f,.514f,Sun,false,Solid,-9);
            s.Box(5.19f,.7f,9.6f,.33f,.011f,.105f,Ivory,false,Solid,-9);
            s.Rod(new(5.7f,.624f,9.7f),new(5.7f,.81f,9.7f),.074f,Glass,14,.106f);
            s.Rod(new(5.7f,.81f,9.7f),new(5.7f,.816f,9.7f),.09f,walnut,14);
            // Projected walnut slats end at back-.43. Keep the entire sign in front.
            s.Box(4.87f,2.66f,back-.525f,3.54f,.88f,.155f,brass,false,Gloss);
            s.Box(4.87f,2.66f,back-.614f,3.47f,.81f,.04f,"113843");
            s.Sign("ARAÇ ALIM",4.87f,2.759f,back-.645f,.257f,Ivory,3.06f);
            s.Sign("DANIŞMA",4.87f,2.447f,back-.645f,.108f,"F5C773",1.52f);
            for(int k=-1;k<=1;k+=2)
            {
                s.Box(4.87f+k*1.05f,2.446f,back-.64f,.61f,.017f,.01f,brass);
                for(int j=-1;j<=1;j+=2)
                    s.Rod(new(4.87f+k*1.625f,2.66f+j*.309f,back-.638f),new(4.87f+k*1.625f,2.66f+j*.309f,back-.653f),.022f,brass,8);
            }
            for(int j=-1;j<=1;j++)
            {
                float px=2.9f*j;
                s.Rod(new Vector3(px,h,8.8f),new Vector3(px,h-.75f,8.8f),.016f,Ink);
                s.Rod(new Vector3(px,h-.75f,8.8f),new Vector3(px,h-1.1f,8.8f),.085f,Graphite,15,.38f);
                s.Rod(new Vector3(px,h-1.1f,8.8f),new Vector3(px,h-1.14f,8.8f),.36f,Ivory,15,-1,Glow);
            }
        }
    }
}
