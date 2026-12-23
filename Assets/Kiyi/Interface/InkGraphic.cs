using UnityEngine;
using UnityEngine.UI;

namespace Kiyi
{
    // Rounded panels, slanted stripes and softly shaded menu backgrounds share a single UI draw material.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class InkGraphic : MaskableGraphic
    {
        public float radius;
        public float skew;
        public Color end;
        public bool gradient;
        public bool vertical;
        public float outline;
        public float arc=1;
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r=rectTransform.rect;
            if(r.width<.01f||r.height<.01f) return;
            float rad=Mathf.Min(radius,r.width*.5f,r.height*.5f);
            int steps=rad<=0 ? 0:rad>24?16:5;
            void V(float x,float y)
            {
                float t=(y-r.yMin)/r.height;
                var c=gradient?Color.Lerp(color,end,vertical?1-t:(x-r.xMin)/r.width):color;
                vh.AddVert(new Vector3(x+skew*t,y),c,Vector2.zero);
            }
            if(outline==0) V(r.center.x,r.center.y);
            int idx=0;
            for(int corner=0;corner<4;corner++)
            for(int j=0;j<=steps;j++)
            {
                float a=(corner+(steps==0?0:j/(float)steps))*Mathf.PI*.5f;
                float co=Mathf.Cos(a),si=Mathf.Sin(a);
                float x=corner==0||corner==3?r.xMax-rad:r.xMin+rad;
                float y=corner<2?r.yMax-rad:r.yMin+rad;
                V(x+rad*co,y+rad*si);
                if(outline>0) V(x+(rad-outline)*co,y+(rad-outline)*si);
                idx++;
            }
            for(int i=0;i<idx*arc;i++)
            {
                int next=(i+1)%idx;
                if(outline==0) vh.AddTriangle(0,next+1,i+1);
                else
                {
                    vh.AddTriangle(i*2,i*2+1,next*2);
                    vh.AddTriangle(next*2,i*2+1,next*2+1);
                }
            }
        }
    }
}
