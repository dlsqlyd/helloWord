using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    // 在原 Image 的 UV 上细分。波面上下共用同一张字母图，透明区域仍由原图裁切。
    public sealed class BeeSurface : BaseMeshEffect
    {
        private readonly UIVertex[] corners = new UIVertex[4];
        public static readonly Color Gold = new Color(1f,.72f,.055f);
        private static readonly Color Amber = new Color(.96f,.46f,.015f);
        private static readonly Color Glint = new Color(1f,.96f,.64f);
        private float fill, goal, dissolve, phase;
        private Color ink = Color.white;
        private bool water;
        public void SetWater(Color color, float progress)
        {
            goal = Mathf.Clamp01(progress);
            if (!water)
            {
                fill = goal;
                phase = (GetInstanceID() % 31) * .2f;
                water = true;
            }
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
            if (!water || dissolve > 0) return;
            if (goal != fill) fill = Mathf.MoveTowards(fill,goal,Time.deltaTime * Mathf.Max(.12f,8*Mathf.Abs(goal-fill)));
            else if (fill <= 0 || fill >= 1) return;
            graphic.SetVerticesDirty();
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
            float top, float topEnd, Color color, Color? upper = null)
        {
            int i = vh.currentVertCount;
            vh.AddVert(Vertex(x, bottom, color));
            vh.AddVert(Vertex(x, top, upper ?? color));
            vh.AddVert(Vertex(end, topEnd, upper ?? color));
            vh.AddVert(Vertex(end, bottomEnd, color));
            vh.AddTriangle(i, i+1, i+2);
            vh.AddTriangle(i, i+2, i+3);
        }

        private float Wave(float x)
        {
            float t = Time.time * 3.1f + phase;
            float amplitude = Mathf.Min(.042f, Mathf.Min(fill,1-fill)*.75f);
            return fill + amplitude * (.72f*Mathf.Sin(6.283f*x+t) + .28f*Mathf.Sin(12.566f*x-1.3f*t));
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
                    var c = water ? Gold : (Color)corners[0].color;
                    if (alpha < 1) c = Color.Lerp(c, new Color(1,.83f,.34f),.7f);
                    c.a *= alpha;
                    float lo = (float)y/n, hi = (y+1f)/n;
                    Strip(vh,(float)x/n,(x+1f)/n,lo,lo,hi,hi,c);
                }
                return;
            }
            if (fill <= 0)
            {
                Strip(vh,0,1,0,0,1,1,ink);
                return;
            }
            if (fill >= 1)
            {
                Strip(vh,0,1,0,0,.7f,.7f,Amber,Gold);
                Strip(vh,0,1,.7f,.7f,1,1,Gold,new Color(1,.86f,.25f));
                return;
            }
            const int segments = 24;
            float a = Wave(0);
            float rim = Mathf.Min(.036f, Mathf.Min(fill,1-fill)*.24f);
            for (int x=0;x<segments;x++)
            {
                float l=(float)x/segments, r=(x+1f)/segments, b=Wave(r);
                Strip(vh,l,r,0,0,a-rim,b-rim,Amber,Gold);
                Strip(vh,l,r,a-rim,b-rim,a,b,Gold,Glint);
                Strip(vh,l,r,a,b,1,1,ink);
                a=b;
            }
        }
    }
}
