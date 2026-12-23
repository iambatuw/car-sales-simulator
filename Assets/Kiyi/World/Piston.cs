using UnityEngine;
using static Kiyi.Palette;
using static Kiyi.Structures;

namespace Kiyi
{
    public sealed partial class Sites
    {
        void PistonShop(Transform root)
        {
            const string red="D43B29", enamel="FFF0CD", petrol="163744", zinc="64808A";
            Gardens();
            Pavement(38,0,37,"495463",0);
            WorkshopProps(root,false);

            // Split-height roof with a raised daylight monitor over the lift.
            s.Box(0,2.55f,12,30,5.1f,.6f,enamel,true);
            s.Box(0,1,11.66f,29,2,.12f,petrol);
            s.Box(0,2.08f,11.65f,29,.16f,.13f,red);
            s.Box(0,6.13f,12,10.6f,2.2f,.42f,petrol);
            s.Box(0,7.29f,3.4f,11.35f,.33f,18.65f,Ink,true);
            s.Box(0,7.48f,3.4f,11.45f,.12f,18.75f,enamel);
            s.Sign("PİSTON",0,6.18f,12.25f,1.23f,enamel,9,180);
            for(int i=-9;i<=9;i++)
                s.Box(i*1.55f,2.5f,12.36f,.13f,5,.14f,zinc);
            s.Box(0,2.64f,12.5f,30,.72f,.19f,red);
            s.Sign("MODİFİYE   /   OTO SERVİS",0,2.64f,12.62f,.39f,enamel,16,180);

            for(int side=-1;side<=1;side+=2)
            {
                float x=side*10.1f;
                s.Box(x,5.16f,4,10.25f,.36f,17.6f,petrol,true);
                s.Box(side*14.75f,2.5f,4,.5f,5,16,enamel,true);
                s.Box(side*14.75f,.8f,4,.55f,1.6f,16,petrol);
                s.Box(side*14.75f,1.74f,4,.56f,.18f,16,red);
                s.Box(side*15,5.42f,4, .53f,.46f,17.66f,red);
                for(int j=0;j<4;j++)
                {
                    float z=-2+j*4;
                    s.Box(side*14.75f,3.38f,z,.59f,2.16f,3.55f,Ink);
                    s.Box(side*14.75f,3.38f,z,.63f,1.94f,3.34f,Glass,false,Gloss);
                    s.Box(side*14.75f,3.82f,z,.67f,.065f,3.45f,zinc);
                    s.Box(side*14.75f,2.26f,z,.87f,.13f,3.68f,petrol);
                    s.Box(side*5.23f,6.04f,z,.1f,2.17f,4,Sky,false,Window);
                    s.Box(side*5.23f,6.04f,z-2,.24f,2.24f,.19f,petrol);
                    for(int k=-1;k<=1;k++)
                    {
                        s.Box(side*14.75f,3.38f,z+k*.88f,.68f,2,.066f,zinc);
                        s.Box(side*5.23f,6.04f,z+k,.13f,2.2f,.07f,petrol);
                    }
                    s.Collider(new Vector3(side*(7+1.8f*j),2.26f,1.6f),new Vector3(.84f,4.51f,1.24f));
                }
                s.Box(side*5.23f,6.03f,-4.72f,.25f,2.2f,1.48f,red);
                s.Box(side*5.23f,2.53f,4,.36f,5.06f,16,petrol,true);
                s.Box(side*5.23f,1,4,.4f,2,15.96f,zinc);
                s.Box(side*5.23f,2.12f,4,.41f,.16f,16,red);
                s.Box(side*5.23f,4.64f,4,.57f,.46f,16,Ink);
                s.Box(side*4.92f,4.42f,4,.12f,.1f,15.84f,enamel,false,Glow);

                // Enamel fascia backs the wheel emblems included in WorkshopProps.
                s.Box(x,5.65f,-4.7f,10.48f,1.49f,.66f,red);
                s.Box(x,6.42f,-4.72f,10.6f,.15f,.86f,enamel);
                s.Box(x,4.91f,-4.89f,10.6f,.14f,.66f,Ink);
                s.Box(x,4.82f,-4.94f,10.55f,.05f,.32f,Warm,false,Glow);
                s.Sign(side<0?"OFİS":"JANT",side*8.54f,5.67f,-5.065f,.78f,enamel,4.67f);
                for(int j=0;j<3;j++)
                    s.Box(side*13.92f,5.45f+j*.23f,-5.055f,1.15f+.27f*j,.108f,.065f,enamel);
                foreach(float post in new[]{5.23f,14.75f})
                {
                    float p=post*side;
                    s.Box(p,2.5f,-4.17f,.74f,5,.84f,enamel,true);
                    s.Box(p,.8f,-4.17f,.82f,1.6f,.94f,petrol);
                    s.Box(p,1.68f,-4.17f,.83f,.16f,.95f,red);
                    s.Box(p,3.28f,-4.61f,.31f,2,.1f,Ink);
                    s.Box(p,3.28f,-4.68f,.15f,1.79f,.05f,enamel,false,Glow);
                }

                s.Box(x,2.49f,2.36f,8.98f,4.98f,.24f,zinc,true);
                s.Box(x,4.49f,1.49f,8.95f,.67f,1.56f,petrol);
                s.Sign(side<0?"KAPLAMA":"SÜSPANSİYON",x,4.5f,.67f,.36f,enamel,7);
                s.Box(x,4.13f,.82f,8.9f,.052f,.24f,White,false,Glow);
                s.Box(x,.064f,-.92f,8.84f,.026f,6.2f,"88979B",false,Tile+1);
                s.Box(x,4.91f,-2.5f,6.76f,.1f,.2f,enamel,false,Glow);

                // Approach and two-post hoist with adjustable arms.
                float u=2.65f*side;
                s.Box(u,.063f,-10.39f,.12f,.022f,13.18f,Gold);
                for(int j=0;j<9;j++)
                    s.Box(side*3.08f,.064f,-5.22f-j*1.27f,.77f,.02f,.17f,Gold,false,Solid,side*34);
                s.Box(side*1.32f,.096f,2.95f,.62f,.056f,6.86f,Ink);
                for(int j=0;j<22;j++)
                    s.Box(side*1.32f,.128f,-.24f+j*.305f,.58f,.015f,.061f,zinc);
                s.Box(u,2.25f,2.9f,.41f,4.5f,.64f,red,true);
                s.Box(u,.24f,2.9f,.71f,.38f,.93f,Ink);
                s.Box(u,2.23f,2.54f,.24f,4.11f,.11f,Steel,false,Gloss);
                s.Box(u,1.4f,2.43f,.51f,.78f,.23f,Ink);
                for(int k=0;k<3;k++)
                    s.Box(u,1.19f+k*.2f,2.3f,.22f,.09f,.06f,k==2?Aqua:Gold,false,Lit);
                for(int k=-1;k<=1;k+=2)
                {
                    Vector3 pad=new(side*.89f,.17f,2.9f+k*1.18f);
                    s.Rod(new Vector3(u,.17f,2.9f),pad,.12f,Gold,6);
                    s.Rod(pad,pad+Vector3.up*.15f,.16f,Night);
                }
                for(int k=0;k<3;k++)
                {
                    float z=1+k*4;
                    s.Rod(new Vector3(side*4.97f,4.75f,z),new Vector3(side*3,6.87f,z),.115f,red,6);
                }
            }
            s.Box(0,.067f,3.78f,10,.025f,15.5f,"8B9C9B",false,Tile);
            s.Box(0,4.58f,2.9f,5.91f,.42f,.7f,red);
            s.Sign("01    /    SERVİS",0,4.59f,2.52f,.275f,enamel,5);
            for(int k=0;k<4;k++)
            {
                float z=-3+k*4;
                s.Box(0,6.95f,z,10.49f,.32f,.19f,petrol);
                s.Box(0,6.75f,z,6.2f,.09f,.26f,White,false,Glow);
            }
            // Sectional door with inspection windows.
            s.Box(0,2.45f,11.48f,6.58f,4.9f,.29f,Ink);
            for(int j=0;j<15;j++)
                s.Box(0,.24f+j*.3f,11.28f,6,.28f,.16f,j==4?red:zinc,false,Gloss);
            for(int j=-2;j<=2;j++)
            {
                s.Box(j*1.12f,2.19f,11.16f,1.02f,.54f,.105f,Ink);
                s.Box(j*1.12f,2.19f,11.09f,.91f,.43f,.05f,Glass,false,Gloss);
            }

            PistonCrown();
            PistonCounter();
            PistonTools();
        }

        void PistonCrown()
        {
            const string red="D43B29", enamel="FFF0CD";
            s.Box(0,6.17f,-5.45f,11.1f,2.4f,1.25f,Ink);
            s.Box(0,6.28f,-6.08f,10.94f,2.14f,.19f,enamel);
            s.Box(0,6.47f,-6.2f,10.76f,1.52f,.14f,red);
            s.Sign("PİSTON",0,6.41f,-6.29f,1.19f,enamel,7.48f);
            s.Sign("MODİFİYE VE SERVİS",0,5.46f,-6.2f,.32f,Ink,8,0,Solid);
            s.Box(0,5,-5.47f,11.38f,.19f,1.97f,red);
            s.Box(0,4.87f,-6.28f,11.17f,.074f,.19f,Warm,false,Glow);
            for(int side=-1;side<=1;side+=2)
            {
                for(int k=0;k<3;k++)
                    s.Box(side*4.29f,6.17f+.3f*k,-6.3f,.9f+k*.32f,.13f,.08f,enamel);
                s.Rod(new Vector3(side*5.18f,4.36f,-4.49f),new Vector3(side*5.18f,5,-6.25f),.103f,Ink,6);
            }
            // Roadside roundel with a piston and connecting rod.
            s.Box(-16,2.59f,-13,.45f,5.18f,.48f,Ink,true);
            s.Box(-16,1.22f,-13,.75f,2.43f,.77f,red);
            void Disk(float y,float z,float radius,string c) =>
                s.Rod(new Vector3(-16,y,z),new Vector3(-16,y,z-.13f),radius,c,32);
            Disk(5.4f,-13,1.89f,Ink);
            Disk(5.4f,-13.1f,1.74f,enamel);
            Disk(5.4f,-13.2f,1.62f,red);
            s.Box(-16,5.32f,-13.4f,.26f,1.25f,.16f,enamel);
            Disk(4.68f,-13.44f,.43f,enamel);
            Disk(4.68f,-13.54f,.22f,red);
            s.Box(-16,6.03f,-13.5f,1.42f,.8f,.19f,enamel);
            for(int j=0;j<2;j++) s.Box(-16,6.13f+.14f*j,-13.61f,1.42f,.065f,.06f,red);
            s.Box(-16,3.4f,-13.3f,4.5f,.93f,.63f,Ink);
            s.Sign("PİSTON",-16,3.4f,-13.64f,.64f,enamel,4.2f);
        }

        void PistonCounter()
        {
            s.Box(-10, .61f,-3.13f,6.68f,1.13f,.91f,"922823",true);
            for(int j=0;j<24;j++)
                s.Box(-13.18f+j*.275f,.62f,-3.62f,.2f,1.03f,.12f,"D43B29");
            s.Box(-10,1.21f,-3.13f,6.86f,.14f,1.16f,Ivory);
            s.Box(-10,.65f,-3.72f,4.1f,.71f,.14f,Ink);
            s.Sign("SERVİS KABUL",-10,.65f,-3.81f,.31f,Ivory,3.86f);
            for(int j=0;j<4;j++)
                s.Box(-13.3f+2.2f*j,3.08f,-3.25f,.1f,3.81f,.1f,Ink);
            s.Box(-10,4.06f,-3.25f,6.65f,.11f,.1f,Ink);
            s.Box(-10,4.51f,-3.25f,6.64f,.84f,.04f,Sky,false,Window);
            for(int j=-1;j<=1;j+=2)
                s.Box(-10+j*2.2f,2.65f,-3.25f,2.11f,2.74f,.04f,Sky,false,Window);
            s.Box(-11.54f,1.47f,-3,.13f,.41f,.14f,Steel);
            s.Box(-11.54f,1.77f,-3,.89f,.54f,.12f,Ink);
            s.Box(-11.54f,1.77f,-3.07f,.31f,.06f,.04f,Steel);
            for(int i=0;i<4;i++)
                s.Box(-8.3f+i*.22f,1.54f,-3,.18f,.51f,.32f,i==1?Gold:Graphite);
        }

        void PistonTools()
        {
            // Rolling chest and hanging combination spanners.
            s.Box(7.96f,.76f,-2.41f,3.61f,1.15f,.83f,"D43B29",true);
            s.Box(7.96f,1.39f,-2.4f,3.76f,.14f,.98f,Steel);
            s.Box(7.96f,2.29f,-2.02f,3.6f,1.72f,.12f,Graphite,true);
            for(int i=0;i<3;i++)
            {
                float x=6.77f+1.19f*i;
                s.Rod(new Vector3(x,.19f,-2.63f),new Vector3(x,.19f,-2.79f),.14f,Night);
                for(int j=0;j<4;j++)
                {
                    float y=.39f+.26f*j;
                    s.Box(x,y,-2.85f,1.09f,.221f,.08f,"922823");
                    s.Box(x,y+.061f,-2.92f,.91f,.044f,.071f,Steel);
                }
            }
            for(int j=0;j<9;j++)
            {
                float x=6.54f+j*.35f,y=1.79f+j*.085f;
                s.Rod(new Vector3(x,y,-2.16f),new Vector3(x,2.83f,-2.16f),.045f,Steel,8);
                s.Rod(new Vector3(x,2.83f,-2.1f),new Vector3(x,2.83f,-2.2f),.115f,White);
                s.Rod(new Vector3(x,2.83f,-2.19f),new Vector3(x,2.83f,-2.22f),.064f,Ink);
                for(int a=-1;a<=1;a+=2)
                    s.Rod(new Vector3(x,y,-2.16f),new Vector3(x+a*.093f,y-.137f,-2.16f),.04f,White,6);
            }
            for(int i=0;i<2;i++)
            for(int j=0;j<4-i;j++)
            {
                float x=12.27f+i*1.24f,y=.08f+j*.36f;
                s.Rod(new Vector3(x,y,-3),new Vector3(x,y+.345f,-3),.57f,Night,24);
                s.Rod(new Vector3(x,y+.14f,-3),new Vector3(x,y+.18f,-3),.575f,Graphite,24);
                s.Rod(new Vector3(x,y+.34f,-3),new Vector3(x,y+.36f,-3),.33f,Ink,24);
            }
            s.Collider(new Vector3(12.89f,.7f,-3),new Vector3(2.35f,1.4f,1.14f));
        }
    }
}
