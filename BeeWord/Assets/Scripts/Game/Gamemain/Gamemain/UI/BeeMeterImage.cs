using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    // 同一套圆角、描边和高光用于进度条与解冻说明。顶点按实际尺寸绘制，不拉伸圆角。
    public sealed class BeeMeterImage : Image
    {
        private enum Shape { Frame, Track, Honey, Star, Bubble, Pointer, Divider }
        [SerializeField] private Shape shape;
        private readonly Vector2[] points = new Vector2[64];

        private static Color Tint(int hex, float alpha = 1)
        {
            return new Color((hex >> 16) / 255f, ((hex >> 8) & 255) / 255f, (hex & 255) / 255f, alpha);
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = rectTransform.rect;
            if (r.width < .1f || r.height < .1f) return;
            switch (shape)
            {
                case Shape.Frame:
                case Shape.Bubble:
                    float radius = shape == Shape.Frame ? 38 : 36;
                    for (int i = 5; i >= 1; i--)
                        Pill(vh, r.center + Vector2.down * 6, r.size + Vector2.one * i * 3,
                            radius + i, Tint(0x18527C,.055f), Tint(0x18527C,.012f));
                    Pill(vh,r.center,r.size,radius,Tint(0xD6AB82),Tint(0xFFFFFF));
                    Pill(vh,r.center+Vector2.up*2,r.size-Vector2.one*4,radius-2,Color.white,Color.white);
                    Pill(vh,r.center+Vector2.up,r.size-Vector2.one*7,radius-4,Tint(0xFFEAD4),Tint(0xFFFCFB));
                    break;
                case Shape.Track:
                    Pill(vh,r.center,r.size,22,Color.white,Tint(0xAC896D));
                    Pill(vh,r.center,r.size-Vector2.one*4,20,Tint(0xF8EAD8),Tint(0xC8AA90));
                    break;
                case Shape.Honey:
                    Pill(vh,r.center,r.size,18,Tint(0xDC750B),Tint(0xFFBD21));
                    Pill(vh,r.center+Vector2.up,r.size-Vector2.one*3,16,Tint(0xFF9A01),Tint(0xFFEB58));
                    Pill(vh,r.center+Vector2.up*8,new Vector2(r.width-20,6),3,Tint(0xFFF7BD,.15f),Tint(0xFFFFFF,.8f));
                    break;
                case Shape.Star:
                    float scale = r.width/64;
                    Star(vh,r.center+Vector2.down*2,scale*32,0xBF5A0A,0xF39713);
                    Star(vh,r.center,scale*30,0xFF8F00,0xFFF6AC);
                    Star(vh,r.center,scale*26,0xFFAB04,0xFFE958);
                    Pill(vh,r.center+new Vector2(-4,9)*scale,new Vector2(5,8)*scale,3,Color.white,Color.white);
                    break;
                case Shape.Pointer:
                    points[0]=new Vector2(r.xMin,r.yMin);
                    points[1]=new Vector2(r.center.x,r.yMax);
                    points[2]=new Vector2(r.xMax,r.yMin);
                    Paint(vh,3,r.center,r.height,Tint(0xFFFBF7),Color.white);
                    break;
                case Shape.Divider:
                    Pill(vh,r.center,r.size,2,Tint(0xE0C7B2),Tint(0xF3DFCC));
                    break;
            }
        }

        private void Pill(VertexHelper vh,Vector2 center,Vector2 size,float radius,Color bottom,Color top)
        {
            if (size.x<=0 || size.y<=0) return;
            radius=Mathf.Min(radius,Mathf.Min(size.x,size.y)*.5f);
            Vector2 inset=size*.5f-Vector2.one*radius;
            int n=0;
            for (int q=0;q<4;q++)
            {
                Vector2 corner=center+new Vector2(q==0||q==3?inset.x:-inset.x,q<2?inset.y:-inset.y);
                for(int i=0;i<=12;i++)
                {
                    float a=(q*12+i)*Mathf.PI/24;
                    points[n++]=corner+radius*new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                }
            }
            Paint(vh,n,center,size.y,bottom,top);
        }

        private static Vector2 Ray(int index,float radius)
        {
            float angle=index*Mathf.PI/5;
            return new Vector2(Mathf.Sin(angle),Mathf.Cos(angle))*radius*(index%2==0?1:.54f);
        }

        private void Star(VertexHelper vh,Vector2 center,float radius,int bottom,int top)
        {
            int n=0;
            for(int i=0;i<10;i++)
            {
                Vector2 tip=Ray(i,radius);
                Vector2 a=Vector2.Lerp(tip,Ray(i-1,radius),.22f);
                Vector2 b=Vector2.Lerp(tip,Ray(i+1,radius),.22f);
                for(int j=0;j<=5;j++)
                {
                    float t=j/5f;
                    points[n++]=center+Vector2.Lerp(Vector2.Lerp(a,tip,t),Vector2.Lerp(tip,b,t),t);
                }
            }
            Paint(vh,n,center,radius*2,Tint(bottom),Tint(top));
        }

        private void Paint(VertexHelper vh,int count,Vector2 center,float height,Color bottom,Color top)
        {
            int root=vh.currentVertCount;
            vh.AddVert(center,Color.Lerp(bottom,top,.5f),Vector2.zero);
            for(int i=0;i<count;i++)
            {
                Vector2 p=points[i];
                Color c=Color.Lerp(bottom,top,.5f+(p.y-center.y)/height);
                vh.AddVert(p,c,Vector2.zero);
                // 一圈透明边缘，减少曲线锯齿。
                Vector2 tangent=points[(i+1)%count]-points[(i+count-1)%count];
                Vector2 normal=new Vector2(tangent.y,-tangent.x).normalized;
                if(Vector2.Dot(normal,p-center)<0) normal=-normal;
                c.a=0;
                vh.AddVert(p+normal,c,Vector2.zero);
            }
            for(int i=0;i<count;i++)
            {
                int a=root+1+2*i,b=root+1+2*((i+1)%count);
                vh.AddTriangle(root,a,b);
                vh.AddTriangle(a,a+1,b);
                vh.AddTriangle(b,a+1,b+1);
            }
        }
    }
}
