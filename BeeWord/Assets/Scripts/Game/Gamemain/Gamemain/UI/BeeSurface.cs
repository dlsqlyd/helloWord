using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    // 在原 Image 的 UV 上细分。波面上下共用同一张字母图，透明区域仍由原图裁切。
    public sealed class BeeSurface : BaseMeshEffect
    {
        private readonly UIVertex[] corners = new UIVertex[4];
        private float fill = 1, dissolve;
        private Color ink = Color.white;
        private bool water;
        public void SetWater(Color color, float progress)
        {
            water = true;
            fill = Mathf.Clamp01(progress);
            ink = color;
            graphic.color = Color.white;
            graphic.SetVerticesDirty();
        }

        public void Dissolve(float value)
        {
            dissolve = value;
            graphic.SetVerticesDirty();
        }

        private void Update()
        {
            if (water && fill > 0 && fill < 1 && dissolve == 0) graphic.SetVerticesDirty();
        }

        private UIVertex Vertex(float x, float y, Color color)
        {
            var v = corners[0];
            v.position += (corners[3].position - corners[0].position) * x +
                          (corners[1].position - corners[0].position) * y;
            v.uv0 += (corners[3].uv0 - corners[0].uv0) * x + (corners[1].uv0 - corners[0].uv0) * y;
            v.color = color;
            return v;
        }

        private void Strip(VertexHelper vh, float x, float end, float bottom, float bottomEnd,
            float top, float topEnd, Color color)
        {
            int i = vh.currentVertCount;
            vh.AddVert(Vertex(x, bottom, color));
            vh.AddVert(Vertex(x, top, color));
            vh.AddVert(Vertex(end, topEnd, color));
            vh.AddVert(Vertex(end, bottomEnd, color));
            vh.AddTriangle(i, i+1, i+2);
            vh.AddTriangle(i, i+2, i+3);
        }

        private float Wave(float x)
        {
            return fill + Mathf.Min(.033f, fill, 1-fill) * Mathf.Sin(8*x + Time.time * 4.5f);
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount != 4 || (!water && dissolve <= 0)) return;
            for (int i=0;i<4;i++) vh.PopulateUIVertex(ref corners[i],i);
            vh.Clear();
            if (dissolve > 0)
            {
                const int n = 18;
                for (int y=0;y<n;y++)
                for (int x=0;x<n;x++)
                {
                    float noise = ((x*73 + y*37 + x*y*19) % 101) * .01f;
                    float threshold = .58f * y/n + .42f * noise;
                    float alpha = Mathf.Clamp01((threshold - dissolve) * 10 + 1 - dissolve);
                    if (alpha <= 0) continue;
                    var c = water ? ink : (Color)corners[0].color;
                    if (alpha < 1) c = Color.Lerp(c, new Color(1,.83f,.34f),.7f);
                    c.a *= alpha;
                    float lo = (float)y/n, hi = (y+1f)/n;
                    Strip(vh,(float)x/n,(x+1f)/n,lo,lo,hi,hi,c);
                }
                return;
            }
            for (int x=0;x<20;x++)
            {
                float l=x/20f, r=(x+1)/20f, a=Wave(l), b=Wave(r);
                if (fill>0) Strip(vh,l,r,0,0,a,b,ink);
                if (fill<1) Strip(vh,l,r,a,b,1,1,Color.white);
            }
        }
    }
}
