using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    // 同一块冰的正面、切边和高光一起裁切，碎裂时沿实际冰纹分离。
    public sealed class BeeIceShell : MaskableGraphic
    {
        private struct Point
        {
            public Vector2 p;
            public Color c;
            public Point(Vector2 pos,Color tint) { p=pos; c=tint; }
        }

        private sealed class Shard
        {
            public Vector2 center;
            public readonly List<Point> triangles=new();
            public readonly List<Vector2> edges=new();
        }

        private readonly List<Shard> shards=new();
        private readonly List<Point> scratchA=new(), scratchB=new();
        private Transform anchor;
        private float offset, age=-1;
        private bool highlighted;
        private static readonly Color Snow=new(.94f,.99f,1);
        private static readonly Color Deep=new(.035f,.22f,.50f);
        private static readonly Color Sky=new(.30f,.68f,.98f);

        internal void Attach(Transform first,int length)
        {
            anchor=first;
            offset=(length-1)*32f;
            rectTransform.localScale=first.localScale;
            rectTransform.sizeDelta=new Vector2(length*64+8,80);
            Follow();
            Build(length);
            // 单词的全部字母创建完成后，整块冰面与冰纹一起绘制在最上层。
            transform.SetAsLastSibling();
            SetVerticesDirty();
        }

        private void Follow()
        {
            if (anchor) transform.localPosition=anchor.localPosition+Vector3.right*(offset*transform.localScale.x);
        }

        internal void Highlight(bool value)
        {
            if (highlighted==value) return;
            highlighted=value;
            SetVerticesDirty();
        }

        internal void Break()
        {
            highlighted=false;
            transform.SetAsLastSibling();
            age=0;
            SetVerticesDirty();
        }

        private void LateUpdate()
        {
            Follow();
            if (age<0) return;
            age+=Time.deltaTime;
            if (age>=.57f) Destroy(gameObject);
            else SetVerticesDirty();
        }

        // 以各碎片中心的垂直平分线裁切，缓存网格，动画中只移动顶点。
        private void Cut(Point a,Point b,Point c,bool recordEdges=false)
        {
            foreach (var part in shards)
            {
                var src=scratchA;
                var dst=scratchB;
                src.Clear();
                src.Add(a); src.Add(b); src.Add(c);
                foreach (var other in shards)
                {
                    if (part==other) continue;
                    Vector2 n=other.center-part.center;
                    Vector2 mid=(other.center+part.center)*.5f;
                    dst.Clear();
                    var last=src[src.Count-1];
                    float prev=Vector2.Dot(last.p-mid,n);
                    foreach (var v in src)
                    {
                        float d=Vector2.Dot(v.p-mid,n);
                        if ((prev>0)!=(d>0))
                        {
                            float u=prev/(prev-d);
                            dst.Add(new Point(Vector2.Lerp(last.p,v.p,u),Color.Lerp(last.c,v.c,u)));
                        }
                        if (d<=0) dst.Add(v);
                        last=v; prev=d;
                    }
                    (src,dst)=(dst,src);
                    if (src.Count<3) break;
                }
                for (int i=2;i<src.Count;i++)
                {
                    part.triangles.Add(src[0]); part.triangles.Add(src[i-1]); part.triangles.Add(src[i]);
                }
                if (!recordEdges || src.Count<3) continue;
                for (int i=0;i<src.Count;i++)
                {
                    var p=src[i].p;
                    var q=src[(i+1)%src.Count].p;
                    // 剔除构建底面时使用的内部三角扇接缝。
                    if (Mathf.Abs(p.x*q.y-p.y*q.x)<.05f) continue;
                    part.edges.Add(p); part.edges.Add(q);
                }
            }
        }

        private void Build(int length)
        {
            float w=length*32+4;
            var rng=new System.Random(73+length);
            for (int row=-1;row<=1;row++)
            for (int i=0;i<length+1;i++)
            {
                float x=((i+.5f+(float)rng.NextDouble()*.46f-.23f)/(length+1)*2-1)*w;
                float y=row*29+(float)rng.NextDouble()*15-7.5f;
                shards.Add(new Shard { center=new Vector2(x,y) });
            }
            Vector2[] rim={
                new(-w+18,38),new(-w*.28f,40),new(w-20,38),new(w-6,26),
                new(w,4),new(w-5,-22),new(w-20,-37),new(w*.23f,-40),
                new(-w+19,-38),new(-w+4,-23),new(-w,2),new(-w+6,25)
            };
            Vector2 Inner(Vector2 p)=>new(p.x*(w-10)/w,p.y*.74f);
            Color Face(Vector2 p)=>Color.Lerp(new Color(.10f,.40f,.81f),new Color(.76f,.92f,1),
                .47f+p.y/72f-p.x/w*.11f);
            for (int i=0;i<rim.Length;i++)
            {
                var a=rim[i]; var b=rim[(i+1)%rim.Length];
                var u=Inner(a); var v=Inner(b);
                var outer=Color.Lerp(Deep,Snow,.44f+a.y/70);
                Cut(new Point(Vector2.zero,Face(Vector2.zero)),new Point(u,Face(u)),new Point(v,Face(v)),true);
                Cut(new Point(u,Sky),new Point(a,outer),new Point(b,Color.Lerp(outer,Snow,.3f)));
                Cut(new Point(u,Face(u)),new Point(b,outer),new Point(v,Face(v)));
                var line=new Color(1,1,1,.86f);
                Cut(new Point(u,line),new Point(v,line),new Point(v*.947f,line));
                Cut(new Point(a,Deep),new Point(b,Deep),new Point(Vector2.Lerp(b,v,.15f),outer));
            }
            var glint=new Color(1,1,1,.8f);
            Cut(new Point(new(-w+15,12),glint),new Point(new(-w+27,29),glint),
                new Point(new(-w+49,27),new Color(1,1,1,0)));
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            float crack=Mathf.Clamp01(age/.11f);
            for (int i=0;i<shards.Count;i++)
            {
                var shard=shards[i];
                float r=.5f+.5f*Mathf.Sin(13.1f*i);
                float t=Mathf.Clamp01((age-.11f-.05f*r)/.4f);
                float fade=1-Mathf.SmoothStep(0,1,t);
                float angle=(i%2==0?1:-1)*t*(1+3*r);
                float cos=Mathf.Cos(angle)*fade,sin=Mathf.Sin(angle)*fade;
                var delta=shard.center.normalized*(1-(1-t)*(1-t))*(24+40*r)
                    +Vector2.up*(58*t-119*t*t);
                Vector2 Move(Vector2 p)
                {
                    if (t==0) return p;
                    var v=p-shard.center;
                    return shard.center+delta+new Vector2(v.x*cos-v.y*sin,v.x*sin+v.y*cos);
                }
                int start=vh.currentVertCount;
                foreach (var v in shard.triangles)
                {
                    Color c=v.c;
                    if (highlighted) c=Color.Lerp(c,new Color(1,.83f,.22f),.38f);
                    c.a*=fade*Mathf.Lerp(.62f,.84f,crack);
                    vh.AddVert(Move(v.p),c,Vector2.zero);
                }
                for (int j=start;j<vh.currentVertCount;j+=3) vh.AddTriangle(j,j+1,j+2);
                for (int j=0;j<shard.edges.Count;j+=2)
                {
                    Vector2 a=Move(shard.edges[j]), b=Move(shard.edges[j+1]);
                    Vector2 side=Vector2.Perpendicular(b-a).normalized*(.56f+crack*.8f)*fade;
                    var color=new Color(1,1,1,(.52f+.48f*crack)*fade);
                    int k=vh.currentVertCount;
                    vh.AddVert(a-side,color,Vector2.zero); vh.AddVert(a+side,color,Vector2.zero);
                    vh.AddVert(b+side,color,Vector2.zero); vh.AddVert(b-side,color,Vector2.zero);
                    vh.AddTriangle(k,k+1,k+2); vh.AddTriangle(k,k+2,k+3);
                }
            }
        }
    }
}
