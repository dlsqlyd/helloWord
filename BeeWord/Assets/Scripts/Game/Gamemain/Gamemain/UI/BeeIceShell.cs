using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    // 冰面与碎片共用顶点，裂开后每块保留原位置的折光。
    public sealed class BeeIceShell : MaskableGraphic
    {
        private static readonly Vector2[] Rim =
        {
            new(-22,37),new(6,37),new(22,37),new(31,27),new(31,4),new(31,-26),
            new(21,-37),new(-8,-37),new(-21,-37),new(-31,-27),new(-31,7),new(-31,27)
        };
        private float age = -1;
        private float seed;

        internal void Break()
        {
            seed = Mathf.Abs(GetInstanceID()%17)*.37f;
            age=0;
            SetVerticesDirty();
        }

        private void Update()
        {
            if (age<0) return;
            age+=Time.deltaTime;
            if (age>=.48f) Destroy(gameObject);
            else SetVerticesDirty();
        }

        private static void Triangle(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c,
            Color ca, Color cb, Color cc)
        {
            int i=vh.currentVertCount;
            vh.AddVert(a,ca,Vector2.zero);
            vh.AddVert(b,cb,Vector2.zero);
            vh.AddVert(c,cc,Vector2.zero);
            vh.AddTriangle(i,i+1,i+2);
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            float crack=Mathf.Clamp01(age/.095f);
            for (int i=0;i<Rim.Length;i++)
            {
                Vector2 a=Rim[i], b=Rim[(i+1)%Rim.Length], center=new Vector2(-4,3);
                Vector2 axis=(a+b).normalized;
                float variation=.5f+.5f*Mathf.Sin(i*13.7f+seed);
                float t=Mathf.Clamp01((age-.095f-variation*.04f)/.34f);
                float fade=1-Mathf.SmoothStep(0,1,t);
                float angle=t*(i%2==0?1:-1)*(1+variation*2);
                float cos=Mathf.Cos(angle)*fade, sin=Mathf.Sin(angle)*fade;
                Vector2 pivot=(a+b+center)/3;
                Vector2 offset=axis*((1-(1-t)*(1-t))*(21+variation*23))+
                    Vector2.up*(24*t-60*t*t);
                Vector2 Move(Vector2 v)
                {
                    v-=pivot;
                    return pivot+offset+new Vector2(v.x*cos-v.y*sin,v.x*sin+v.y*cos);
                }
                Vector2 innerA=Move(a*.80f), innerB=Move(b*.80f);
                a=Move(a);
                b=Move(b);
                center=Move(center);
                float light=.5f+.5f*axis.y;
                Color edge=Color.Lerp(new Color(.18f,.56f,.88f),new Color(.86f,1,1),light);
                edge.a=fade;
                Color face=new Color(.19f,.66f,.95f,(.38f+.28f*variation)*fade);
                Color glow=new Color(.85f,1,1,(.22f+.55f*crack)*fade);
                Color shine=new Color(.95f,1,1,fade);
                Triangle(vh,center,innerA,innerB,glow,face,face);
                Triangle(vh,innerA,a,b,face,edge,shine);
                Triangle(vh,innerA,b,innerB,face,shine,edge);
                Triangle(vh,a,b,Vector2.Lerp(b,innerB,.26f),shine,shine,edge);
                if (crack>0)
                {
                    Vector2 tip=Vector2.Lerp(center,a,Mathf.Clamp01(crack*1.5f-variation*.5f));
                    Triangle(vh,center,tip,Vector2.Lerp(tip,b,.09f*crack),shine,shine,glow);
                }
            }
        }
    }
}
