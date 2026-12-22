using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    // 圆角视频徽章，保持大于可见图形的点击区域。
    public sealed class BeeRewardBadge : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Panel(vh,0,-3,102,54,18,new Color32(22,82,135,175));
            Panel(vh,0,0,102,54,18,Color.white);
            Panel(vh,0,0,96,48,15,new Color32(8,116,192,255));
            Panel(vh,0,2,96,44,15,new Color32(25,175,246,255));
            Panel(vh,-26,2,32,25,6,Color.white);
            int n=vh.currentVertCount;
            var blue=new Color32(12,129,210,255);
            vh.AddVert(new Vector2(-30,-5),blue,Vector2.zero);
            vh.AddVert(new Vector2(-30,9),blue,Vector2.zero);
            vh.AddVert(new Vector2(-19,2),blue,Vector2.zero);
            vh.AddTriangle(n,n+1,n+2);
        }

        private static void Panel(VertexHelper vh,float x,float y,float w,float h,float radius,Color32 tint)
        {
            int start=vh.currentVertCount;
            vh.AddVert(new Vector2(x,y),tint,Vector2.zero);
            for (int i=0;i<4;i++)
            {
                float cx=x+(i==0 || i==3 ? 1:-1)*(w*.5f-radius);
                float cy=y+(i<2 ? 1:-1)*(h*.5f-radius);
                for (int j=0;j<=8;j++)
                {
                    float a=(i+j/8f)*Mathf.PI*.5f;
                    int index=vh.currentVertCount;
                    vh.AddVert(new Vector2(cx+radius*Mathf.Cos(a),cy+radius*Mathf.Sin(a)),tint,Vector2.zero);
                    if (index>start+1) vh.AddTriangle(start,index,index-1);
                }
            }
            vh.AddTriangle(start,start+1,vh.currentVertCount-1);
        }
    }
}
