using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    // 单个 UI 网格绘制两颗星和拖尾，跟随按钮缩放与队列裁剪。
    public sealed class BeeTileOrbit : MaskableGraphic
    {
        [SerializeField, Min(.2f)] private float period = 2.4f;
        [SerializeField, Min(1)] private float radius = 23f;
        private float phase;
        private const int Steps = 100;
        private readonly Vector2[] path = new Vector2[Steps];
        private static readonly Color Gold = new Color(1,.79f,.08f,.68f);
        private static readonly Color Light = new Color(1,1,.79f,.96f);

        public void Show(bool show, int id)
        {
            phase = Mathf.Repeat(id*.618034f,1f);
            if (gameObject.activeSelf!=show) gameObject.SetActive(show);
        }

        private void Update()
        {
            if (!canvasRenderer.cull) SetVerticesDirty();
        }

        private void BuildPath()
        {
            Vector2 half=rectTransform.rect.size*.5f-new Vector2(5,5);
            float r=Mathf.Min(radius,Mathf.Min(half.x,half.y));
            float w=half.x-r, h=half.y-r, arc=r*Mathf.PI*.5f;
            float length=2*(w+h+arc);
            for (int i=0;i<Steps/2;i++)
            {
                float d=length*i/(Steps/2);
                Vector2 p;
                if (d<2*w) p=new Vector2(d-w,half.y);
                else if (d<2*w+arc)
                {
                    float a=(d-2*w)/r;
                    p=new Vector2(w+r*Mathf.Sin(a),h+r*Mathf.Cos(a));
                }
                else if (d<2*w+arc+2*h) p=new Vector2(half.x,h-(d-2*w-arc));
                else
                {
                    float a=(length-d)/r;
                    p=new Vector2(w+r*Mathf.Sin(a),-h-r*Mathf.Cos(a));
                }
                path[i]=p;
                path[i+Steps/2]=-p;
            }
        }

        private Vector2 At(float t)
        {
            float f=Mathf.Repeat(t,1)*Steps;
            int i=(int)f;
            return Vector2.Lerp(path[i%Steps],path[(i+1)%Steps],f-i);
        }

        private static void Spark(VertexHelper mesh,Vector2 pos,float size,Color tint,bool star)
        {
            int start=mesh.currentVertCount;
            mesh.AddVert(pos,tint,Vector2.zero);
            Color edge=tint;
            if (!star) edge.a=0;
            for (int k=0;k<8;k++)
            {
                float a=k*Mathf.PI*.25f;
                float r=star && k%2==1 ? size*.26f : size;
                mesh.AddVert(pos+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*r,edge,Vector2.zero);
                mesh.AddTriangle(start,start+1+(k+1)%8,start+k+1);
            }
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (rectTransform.rect.width<=12 || rectTransform.rect.height<=12) return;
            BuildPath();
            for (int i=0;i<Steps;i++)
            {
                Vector2 n=Vector2.Perpendicular(path[(i+1)%Steps]-path[(i+Steps-1)%Steps]).normalized;
                mesh.AddVert(path[i]-n*3,Gold,Vector2.zero);
                mesh.AddVert(path[i],Light,Vector2.zero);
                mesh.AddVert(path[i]+n*3,Gold,Vector2.zero);
            }
            for (int i=0;i<Steps;i++)
            for (int j=0;j<2;j++)
            {
                int a=i*3+j,b=(i+1)%Steps*3+j;
                mesh.AddTriangle(a,a+1,b); mesh.AddTriangle(b,a+1,b+1);
            }
            float t=Time.time/Mathf.Max(period,.2f)+phase;
            for (int j=0;j<2;j++)
            {
                float head=t+j*.5f;
                for (int k=39;k>=0;k--)
                {
                    float strength=1-k/40f;
                    Vector2 p=At(head-k*.005f);
                    Spark(mesh,p,9*strength,Gold,false);
                    Spark(mesh,p,4*strength,Light,false);
                    if (k%6==3)
                        Spark(mesh,p+new Vector2(Mathf.Sin(k*7),Mathf.Cos(k*3))*8,3*strength,Light,true);
                }
                Vector2 tip=At(head);
                Spark(mesh,tip,17,Gold,false);
                Spark(mesh,tip,10+2.5f*Mathf.Sin(t*8*Mathf.PI+j),Color.white,true);
            }
        }
    }
}
