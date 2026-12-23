using UnityEngine;
using UnityEngine.UI;

namespace Kiyi
{
    public enum Symbol
    {
        Arrow, Back, Close, Car, Store, Lens, House, Shine, Flag, Map, Tool, Sell, Doc, Coin, Clock, Sun, Moon, Star, Person,
        Bolt, Engine, Speed, Check, Pin, Play, Drop, Gear, Wheel, Monitor, Chart, Plus, Minus, Garage, Key, Stop, List
    }

    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class Icons : MaskableGraphic
    {
        public Symbol icon;
        VertexHelper mesh;
        Rect rect;
        float scale;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            mesh=vh;
            rect=rectTransform.rect;
            scale=Mathf.Min(rect.width,rect.height)/24f;
            switch(icon)
            {
                case Symbol.Arrow: Path(2.3f,3,12,21,12,14,5); Line(21,12,14,19,2.3f);break;
                case Symbol.Back: Path(2.3f,20,12,3,12,10,5);Line(3,12,10,19,2.3f);break;
                case Symbol.Close: Line(5,5,19,19,2.3f);Line(19,5,5,19,2.3f);break;
                case Symbol.Car:
                    Path(1.85f,3,18,3,12,5,10,7,5,17,5,19,10,21,12,21,18,3,18);
                    Line(5,10,19,10);Line(6,14,8,14,2.2f);Line(16,14,18,14,2.2f);
                    Line(5,19,5,21,3);Line(19,19,19,21,3);break;
                case Symbol.Garage: case Symbol.Store:
                    Path(1.85f,3,10,3,21,21,21,21,10);
                    Path(1.9f,2,10,5,3,19,3,22,10,2,10);
                    Line(8,4,7,10);Line(16,4,17,10);
                    Path(1.8f,9,21,9,14,15,14,15,21);break;
                case Symbol.Lens:
                    Path(1.8f,2,7,7,7,9,4,15,4,17,7,22,7,22,20,2,20,2,7);
                    Ring(12,13,4); break;
                case Symbol.House:
                    Path(2.1f,2,11,12,3,22,11);Path(2,5,9,5,21,19,21,19,9);
                    Path(1.9f,10,21,10,14,14,14,14,21);break;
                case Symbol.Shine:
                    Path(1.8f,10,3,12,10,19,12,12,14,10,21,8,14,1,12,8,10,10,3);
                    Line(19,2,19,8);Line(16,5,22,5);break;
                case Symbol.Flag:
                    Line(5,2,5,22,2);
                    Path(1.8f,5,4,12,3,18,5,22,4,22,15,16,15,12,13,5,14);
                    Quad(5,4,9,4,9,9,5,9);Quad(10,8,14,8,14,13,10,13);Quad(14,5,18,5,18,9,14,9);break;
                case Symbol.Map:
                    Path(1.85f,2,5,9,2,15,5,22,2,22,19,15,22,9,19,2,22,2,5);Line(9,2,9,19);Line(15,5,15,22);break;
                case Symbol.Tool:
                    Path(2,21,4,17,8,14,5,17,1,12,2,10,6,11,10,2,19,5,22,14,13,18,14,22,10,21,4);break;
                case Symbol.Sell:
                    Path(2,3,4,13,4,22,13,13,22,3,12,3,4);Ring(8,9,1.6f);break;
                case Symbol.Doc: case Symbol.List:
                    Path(1.85f,5,2,14,2,19,7,19,22,5,22,5,2);Path(1.6f,14,3,14,8,19,8);
                    Line(8,12,16,12); Line(8,16,14,16);break;
                case Symbol.Coin:
                    Ring(12,12,9.4f);Path(2,9,6,9,17,13,17,16,15,17,12);Line(7,11,14,8);Line(7,14,14,11);break;
                case Symbol.Clock:
                    Ring(12,12,9);Path(2,12,5,12,12,17,15);break;
                case Symbol.Sun:
                    Ring(12,12,5);
                    for(int j=0;j<8;j++) {float x=Mathf.Cos(j*.7854f),y=Mathf.Sin(j*.7854f);Line(12+x*8,12+y*8,12+x*11,12+y*11,1.9f);}break;
                case Symbol.Moon:
                    Path(2,13,2,8,3,4,6,2,11,3,16,6,20,11,22,16,21,21,17,22,14,17,15,13,13,10,8,13,2);break;
                case Symbol.Star:
                    Path(1.9f,12,2,15,9,22,9,17,14,19,21,12,17,5,21,7,14,2,9,9,9,12,2);break;
                case Symbol.Person:
                    Ring(12,7,4);Path(2,4,21,4,18,6,15,10,14,14,14,18,15,20,18,20,21);break;
                case Symbol.Bolt:
                    Quad(14,1,4,14,11,14,15,1);Quad(10,10,20,10,10,23,9,23);break;
                case Symbol.Engine:
                    Path(2,4,7,16,7,18,11,22,9,22,19,18,17,15,20,8,20,4,16,4,7);
                    Line(1,9,1,15);Line(1,12,4,12);Line(10,3,10,7);Line(6,3,14,3);break;
                case Symbol.Speed:
                    Path(2,3,18,2,13,4,8,8,5,13,4,18,6,21,10,22,15,21,18);Line(12,15,18,8,2.1f);Ring(12,15,1.6f);break;
                case Symbol.Check:Path(2.8f,3,12,9,18,21,5);break;
                case Symbol.Pin:
                    Path(1.9f,12,22,6,14,4,10,5,6,8,3,12,2,16,3,19,6,20,10,18,14,12,22);Ring(12,10,2.8f);break;
                case Symbol.Play: Quad(6,3,21,12,6,21,6,3);break;
                case Symbol.Drop: Path(2,12,2,6,11,5,15,6,18,9,21,12,22,15,21,18,18,19,15,18,11,12,2);Path(1.7f,9,14,10,17,13,18);break;
                case Symbol.Gear:
                    Ring(12,12,7,2.5f);Ring(12,12,2.45f);
                    for(int j=0;j<8;j++){float a=j*.7854f,u=Mathf.Cos(a),v=Mathf.Sin(a);Line(12+u*7,12+v*7,12+u*10.5f,12+v*10.5f,3.4f);} break;
                case Symbol.Wheel:
                    Ring(12,12,9,2.35f);Ring(12,12,2.5f);Line(3,10,10,12,2);Line(14,12,21,10,2);Line(12,14,12,21,2);break;
                case Symbol.Monitor:
                    Path(2,2,4,22,4,22,17,2,17,2,4);Line(12,17,12,21);Line(7,21,17,21);break;
                case Symbol.Chart:
                    Path(2,3,2,3,21,22,21);Path(2.25f,6,15,12,9,15,12,22,4);Path(2,16,4,22,4,22,10);break;
                case Symbol.Plus: Line(12,4,12,20,2.5f);Line(4,12,20,12,2.5f);break;
                case Symbol.Minus: Line(4,12,20,12,2.5f);break;
                case Symbol.Key:
                    Ring(8,8,5.8f,2);Line(12,12,21,21,2.6f);Line(19,19,22,16,2.4f);Line(16,16,18,14,2.4f);break;
                case Symbol.Stop:Line(8,4,8,20,4);Line(16,4,16,20,4);break;
            }
        }

        void Path(float stroke,params float[] a)
        {
            for(int i=2;i<a.Length;i+=2) Line(a[i-2],a[i-1],a[i],a[i+1],stroke);
        }
        void Ring(float x,float y,float radius,float stroke=1.75f)
        {
            float a=x+radius,b=y;
            for(int j=1;j<=28;j++)
            {
                float c=x+Mathf.Cos(j*(Mathf.PI/14))*radius, d=y+Mathf.Sin(j*(Mathf.PI/14))*radius;
                Line(a,b,c,d,stroke);
                a=c;b=d;
            }
        }
        void Line(float x,float y,float u,float v,float stroke=1.85f)
        {
            var unit=new Vector2(u-x,v-y).normalized;
            float a=unit.y*stroke*.5f, b=-unit.x*stroke*.5f;
            x-=unit.x*.4f; u+=unit.x*.4f;
            y-=unit.y*.4f; v+=unit.y*.4f;
            Quad(x+a,y+b,x-a,y-b,u-a,v-b,u+a,v+b);
        }
        void Quad(float x,float y,float b,float c,float d,float e,float f,float g)
        {
            int offset=mesh.currentVertCount;
            V(x,y);V(b,c);V(d,e);V(f,g);
            mesh.AddTriangle(offset,offset+1,offset+2);mesh.AddTriangle(offset,offset+2,offset+3);
        }
        void V(float x,float y)=>mesh.AddVert(new Vector3(rect.center.x+(x-12)*scale,rect.center.y+(12-y)*scale),color,Vector2.zero);
    }
}
