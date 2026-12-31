using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        const float Finish=19f, HalfWidth=2.55f;
        static readonly Vector3 Origin=new Vector3(500,0,0);
        readonly Dictionary<int,Material> paints=new();
        readonly List<Transform> ribs=new();
        Transform world,arm,ninja,wrist,sleeve,blade;
        Camera lens;
        RenderTexture screen;
        PhysicMaterial rubber;
        float stride;

        static Color Hex(int n)=>new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);

        Transform Node(string title,Transform parent,Vector3 at)
        {
            var t=new GameObject(title).transform;
            t.gameObject.layer=0;
            t.SetParent(parent,false);
            t.localPosition=at;
            return t;
        }

        Material StagePaint(int tint,bool bright)
        {
            int key=bright?~tint:tint;
            if (!paints.TryGetValue(key,out var mat))
            {
                mat=new Material(stageShader);
                mat.SetColor("_Tint",Hex(tint));
                mat.SetFloat("_Kind",bright?-2:-1);
                paints.Add(key,mat);
            }
            return mat;
        }

        Mesh stageBox,stageBall;

        // 装饰物只共享渲染网格，不通过 CreatePrimitive 隐式创建物理组件。
        static Mesh BuildStageBox()
        {
            var vertices=new Vector3[24];
            var indices=new int[36];
            var faces=new[]{Vector3.forward,Vector3.back,Vector3.right,Vector3.left,Vector3.up,Vector3.down};
            for(int i=0;i<faces.Length;i++)
            {
                var n=faces[i];
                var u=n.y==0?Vector3.up:Vector3.right;
                var v=Vector3.Cross(n,u);
                int k=i*4,j=i*6;
                vertices[k]=(n-u-v)*.5f;
                vertices[k+1]=(n+u-v)*.5f;
                vertices[k+2]=(n+u+v)*.5f;
                vertices[k+3]=(n-u+v)*.5f;
                indices[j]=k; indices[j+1]=k+1; indices[j+2]=k+2;
                indices[j+3]=k; indices[j+4]=k+2; indices[j+5]=k+3;
            }
            var mesh=new Mesh {name="Stage box",vertices=vertices,triangles=indices};
            mesh.RecalculateNormals();
            return mesh;
        }

        static Mesh BuildStageBall()
        {
            var mesh=FruitSolid.Create(Vector3.one*.5f).Build();
            mesh.name="Stage sphere";
            var normals=mesh.vertices;
            for(int i=0;i<normals.Length;i++) normals[i]=normals[i].normalized;
            mesh.normals=normals;
            return mesh;
        }

        Transform Shape(Transform parent,Vector3 at,Vector3 size,int tint,bool ball=false,bool bright=false)
        {
            var t=Node(ball?"Sphere":"Cube",parent,at);
            t.localScale=size;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=ball?stageBall:stageBox;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=StagePaint(tint,bright);
            return t;
        }

        // 背景花瓣只沿护栏外侧飘落，不挡刀口。
        readonly Transform[] petals=new Transform[24];
        void Atmosphere()
        {
            for(int i=0;i<petals.Length;i++)
            {
                var petal=petals[i];
                float t=Time.time*(.77f+.06f*(i%5))+i*2.71f;
                petal.localPosition=new Vector3((i%2==0?1:-1)*(3.65f+.77f*Mathf.Sin(t)),
                    7-Mathf.Repeat(t,7.7f),Mathf.Repeat(i*7.37f,26)+.5f*Mathf.Cos(t));
                petal.localRotation=Quaternion.Euler(t*78,t*53,t*95);
            }
        }

        void BuildStage()
        {
            stageBox=BuildStageBox();
            stageBall=BuildStageBall();
            world=Node("SlashFruit • Lantern works",null,Origin);
            lens=Node("Follow",world,Vector3.zero).gameObject.AddComponent<Camera>();
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=Hex(0x172339);
            lens.nearClipPlane=.085f;
            lens.farClipPlane=65;
            lens.depth=-10;
            lens.cullingMask=1;
            lens.allowHDR=false;
            rubber=new PhysicMaterial("Spring conveyor"){bounciness=.1f,staticFriction=.18f,dynamicFriction=.13f,
                bounceCombine=PhysicMaterialCombine.Maximum};
            deck=MovingPart(Node("Tilting deck",world,Vector3.zero));
            var belt=Shape(deck.transform,new Vector3(0,-.22f,10),new Vector3(5.4f,.44f,29),0x305669);
            belt.name="Conveyor";
            belt.gameObject.AddComponent<BoxCollider>().sharedMaterial=rubber;
            for(int j=0;j<38;j++)
                ribs.Add(Shape(deck.transform,new Vector3(0,.003f,0),new Vector3(5.1f,.006f,.034f),0x253F54));
            Node("Rear bumper",world,new Vector3(0,2,-2)).gameObject.AddComponent<BoxCollider>().size=
                new Vector3(5.4f,6,.14f);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*(HalfWidth+.09f);
                var rail=Node("Moving guard",world,new Vector3(x,0,10));
                rails[(side+1)/2]=MovingPart(rail);
                Shape(rail,new Vector3(0,.18f,0),new Vector3(.18f,.5f,29),0xA44821);
                Shape(rail,new Vector3(0,.44f,0),new Vector3(.19f,.045f,29),0xFFB953,false,true);
                var wall=Node("Side bumper",rail,new Vector3(0,3,0)).gameObject.AddComponent<BoxCollider>();
                wall.size=new Vector3(.18f,7,29);
                var wallPanel=Shape(world,new Vector3(6*side,3,10),new Vector3(.3f,22,40),0x293054);
                wallPanel.GetComponent<Renderer>().sharedMaterial.SetFloat("_Kind",-4);
                Shape(deck.transform,new Vector3(2.34f*side,.009f,10),new Vector3(.045f,.005f,29),0x57BCBC,false,true);
                Shape(world,new Vector3(5.18f*side,5.3f,10),new Vector3(.65f,.35f,37),0x873239);
                for(int j=-1;j<=8;j++)
                {
                    float z=3.4f*j;
                    Shape(world,new Vector3(side*5.5f,2,z),new Vector3(.46f,14,.42f),0x602F30);
                    Shape(world,new Vector3(side*4.5f,4,z),new Vector3(.07f,4,.07f),0x36223B);
                    Shape(world,new Vector3(side*4.5f,2.45f,z),new Vector3(.82f,1.18f,.82f),0xFF652A,true,true);
                    for(int k=-1;k<=1;k+=2)
                        Shape(world,new Vector3(side*4.5f,2.45f+k*.5f,z),new Vector3(.56f,.12f,.56f),0xFFBA49,false,true);
                    Shape(world,new Vector3(side*3,-.4f,z),new Vector3(.55f,.28f,.9f),0xC39057);
                }
            }
            Shape(world,new Vector3(0,-1,9),new Vector3(14,.3f,37),0x151C30);
            var horizon=Shape(world,new Vector3(0,4,29),new Vector3(42,52,.3f),0x412342);
            horizon.GetComponent<Renderer>().sharedMaterial.SetFloat("_Kind",-3);
            for(int i=0;i<petals.Length;i++)
                petals[i]=Shape(world,Vector3.zero,new Vector3(.14f,.065f,.036f),i%3==0?0xFFC491:0xFC8796,true,true);
            Shape(world,new Vector3(0,7.2f,25),new Vector3(12,.44f,.72f),0xB63C32);
            Shape(world,new Vector3(0,7.58f,25),new Vector3(12.6f,.34f,.96f),0x28203B);
            Shape(world,new Vector3(0,6.12f,25),new Vector3(11,.27f,.48f),0xB63C32);
            Shape(world,new Vector3(0,6.64f,24.6f),new Vector3(.84f,1.24f,.24f),0xF8A63F);
            for(int side=-1;side<=1;side+=2)
                Shape(world,new Vector3(4.4f*side,3.5f,25),new Vector3(.61f,7.5f,.63f),0xB63C32);
            Shape(world,new Vector3(0,3.6f,28.6f),new Vector3(8,8,.24f),0xFFAC64,true,true);
            finishStripe=Node("Finish stripe",deck.transform,Vector3.zero);
            for(int i=0;i<12;i++)
                Shape(finishStripe,new Vector3(-2.31f+i*.42f,.012f,Finish),new Vector3(.39f,.01f,.22f),0xFFE291,false,true);
            BuildSprings();
            BuildNinja();
            BuildCrest();
        }

        Transform scarf,scarfTip,elbow,forearm,secondSleeve,secondEdge;
        Mesh waveMesh,arcMesh;
        MeshRenderer arc;
        readonly Vector3[] arcPoints=new Vector3[14];
        int arcCount;

        MeshRenderer LightMesh(Transform parent,Mesh mesh,int tint)
        {
            parent.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=parent.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=StagePaint(tint,true);
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            return renderer;
        }

        static int[] StripIndices(int segments)
        {
            var indices=new int[segments*6];
            for(int i=0;i<segments;i++)
            {
                int a=i*2,b=i*6;
                indices[b]=a; indices[b+1]=a+1; indices[b+2]=a+2;
                indices[b+3]=a+2; indices[b+4]=a+1; indices[b+5]=a+3;
            }
            return indices;
        }

        void BuildBladeLights()
        {
            // Keep the bright spine on the collision plane. The two side streaks trail behind it.
            var points=new Vector3[34];
            for(int i=0;i<=16;i++)
            {
                float u=i/8f-1, width=.055f*(1-u*u);
                points[2*i]=new Vector3(-width,u*2.5f,0);
                points[2*i+1]=new Vector3(width,u*2.5f,0);
            }
            waveMesh=new Mesh { name="Tapered blade",vertices=points,triangles=StripIndices(16) };
            arcMesh=new Mesh { name="Sword sweep" };
            arcMesh.MarkDynamic();
            arcMesh.vertices=arcPoints;
            arcMesh.triangles=StripIndices(6);
            arc=LightMesh(Node("Sword sweep",world,Vector3.zero),arcMesh,0xFFFFFF);
            arc.enabled=false;
        }

        void DrawWave(Transform root,int color)
        {
            LightMesh(root,waveMesh,color);
            var spine=Node("White edge",root,new Vector3(0,0,-.012f));
            spine.localScale=new Vector3(.34f,.99f,1);
            LightMesh(spine,waveMesh,0xFFFFFF);
            for(int sign=-1;sign<=1;sign+=2)
            {
                var wake=Node("Trailing streak",root,new Vector3(sign*.087f,sign*.36f,.19f));
                wake.localScale=new Vector3(.17f,.62f,1);
                wake.localRotation=Quaternion.Euler(sign*6,0,sign*1.6f);
                LightMesh(wake,waveMesh,color);
            }
        }

        Transform ActiveBlade=>Level.Boss && direction>0 ? secondEdge : blade;

        void TraceSword()
        {
            var edge=ActiveBlade;
            Vector3 tip=world.InverseTransformPoint(edge.TransformPoint(Vector3.up*.5f));
            Vector3 inner=world.InverseTransformPoint(edge.TransformPoint(Vector3.up*.29f));
            if(arcCount==0) arc.sharedMaterial=StagePaint(move.Color,true);
            int count=Mathf.Min(6,arcCount);
            for(int i=count;i>0;i--)
            {
                arcPoints[2*i]=arcPoints[2*i-2];
                arcPoints[2*i+1]=Vector3.Lerp(arcPoints[2*i-1],arcPoints[2*i],i/6f);
            }
            arcPoints[0]=tip;
            arcPoints[1]=inner;
            for(int i=count+1;i<=6;i++)
                arcPoints[2*i]=arcPoints[2*i+1]=arcPoints[2*count];
            arcCount=count+1;
            arcMesh.vertices=arcPoints;
            arcMesh.RecalculateBounds();
            arc.enabled=count>0;
        }

        static void FitSleeve(Transform part,Vector3 start,Vector3 end,float width)
        {
            Vector3 axis=end-start;
            part.localPosition=(start+end)*.5f;
            if(axis.sqrMagnitude>.00001f)
                part.localRotation=Quaternion.FromToRotation(Vector3.up,axis.normalized);
            part.localScale=new Vector3(width,axis.magnitude+.26f,width);
        }

        void BuildNinja()
        {
            ninja=Node("Ninja",world,new Vector3(0,0,Finish+3));
            const int ink=0x20233D, red=0xEA3037, gold=0xFFBB48;
            Shape(ninja,new Vector3(0,.6f,0),new Vector3(2.25f,2.55f,1.35f),ink,true);
            Shape(ninja,new Vector3(0,1.99f,0),new Vector3(2.32f,2.15f,1.95f),ink,true);
            Shape(ninja,new Vector3(0,2.04f,-.82f),new Vector3(1.73f,.57f,.34f),0x100E20,true);
            Shape(ninja,new Vector3(0,2.47f,-.05f),new Vector3(2.29f,.31f,1.94f),red,true);
            Shape(ninja,new Vector3(0,1.14f,0),new Vector3(1.98f,.45f,1.64f),red,true);
            Shape(ninja,new Vector3(0,1.68f,-.84f),new Vector3(1.63f,.56f,.39f),0x303453,true);
            Shape(ninja,new Vector3(0,2.94f,.25f),new Vector3(.74f,.73f,.7f),ink,true);
            Shape(ninja,new Vector3(0,3.07f,.25f),new Vector3(.76f,.12f,.72f),red,true);
            for(int side=-1;side<=1;side+=2)
            {
                Shape(ninja,new Vector3(.395f*side,2.06f,-1.034f),new Vector3(.08f,.106f,.025f),0x451934,true);
                Shape(ninja,new Vector3(.52f*side,1.76f,-1.002f),new Vector3(.34f,.045f,.056f),0xFF6851,true)
                    .localEulerAngles=new Vector3(0,0,side*24);
                Shape(ninja,new Vector3(.57f*side,.59f,-.61f),new Vector3(.14f,1.38f,.096f),0x865877)
                    .localEulerAngles=new Vector3(0,0,side*44);
            }
            BuildBladeLights();
            scarf=Node("Scarf knot",ninja,new Vector3(-.71f,1.22f,.36f));
            Shape(scarf,Vector3.left*.57f,new Vector3(1.23f,.33f,.15f),red,true);
            scarfTip=Node("Scarf tip",scarf,Vector3.left*1.08f);
            Shape(scarfTip,Vector3.left*.48f,new Vector3(1.12f,.25f,.12f),0xBD193B,true);
            Shape(ninja,new Vector3(0,.22f,-.1f),new Vector3(2.16f,.33f,1.36f),0x372A47,true);
            Shape(ninja,new Vector3(0,.24f,-.79f),new Vector3(.32f,.32f,.1f),gold).localEulerAngles=new Vector3(0,0,45);
            for(int s=-1;s<=1;s+=2)
            {
                Shape(ninja,new Vector3(.41f*s,2.05f,-.999f),new Vector3(.47f,.12f,.052f),0xFFED92,true,true).localEulerAngles=new Vector3(0,0,s*16);
                Shape(ninja,new Vector3(.59f*s,.64f,-.49f),new Vector3(.18f,1.73f,.18f),0x534562).localEulerAngles=new Vector3(0,0,s*40);
            }
            Shape(ninja,new Vector3(0,2.47f,-1),Vector3.one*.27f,gold).localEulerAngles=new Vector3(0,0,45);
            secondSleeve=Shape(ninja,Vector3.zero,Vector3.one,ink,true);
            for(int side=-1;side<=1;side+=2)
            {
                var pad=Shape(ninja,new Vector3(side*.92f,.97f,-.32f),new Vector3(.74f,.55f,.85f),0x393954,true);
                pad.localEulerAngles=new Vector3(0,0,-side*20);
                Shape(ninja,new Vector3(side*.97f,.87f,-.36f),new Vector3(.76f,.11f,.86f),gold,true).localRotation=pad.localRotation;
            }
            arm=Node("Shoulder",ninja,new Vector3(.77f,.89f,-.48f));
            sleeve=Shape(arm,Vector3.zero,Vector3.one,ink,true);
            elbow=Shape(arm,Vector3.zero,Vector3.one*.49f,0x30334F,true);
            forearm=Shape(arm,Vector3.zero,Vector3.one,0x3F405F,true);
            wrist=Node("Sword hand",arm,Vector3.zero);
            Shape(wrist,Vector3.zero,new Vector3(.16f,1.13f,.16f),0x721D36);
            Shape(wrist,Vector3.zero,Vector3.one*.57f,0x434361,true);
            Shape(wrist,new Vector3(0,.54f,0),new Vector3(.66f,.12f,.38f),gold);
            blade=Shape(wrist,new Vector3(0,1.92f,0),new Vector3(.17f,2.7f,.11f),0xB1DFFF);
            Shape(wrist,new Vector3(-.084f,1.92f,0),new Vector3(.036f,2.7f,.116f),0xF6FFFF,false,true);
        }

        void Follow(float z)
        {
            if(playing) Atmosphere();
            float aspect=(float)Screen.width/Screen.height;
            if (!screen || Mathf.Abs(screen.width/(float)screen.height-aspect)>.005f)
            {
                if(screen) { lens.targetTexture=null; screen.Release(); Destroy(screen); }
                float k=Mathf.Min(1,1920f/Mathf.Max(Screen.width,Screen.height));
                screen=new RenderTexture(Mathf.Max(1,(int)(Screen.width*k)),Mathf.Max(1,(int)(Screen.height*k)),24);
                lens.targetTexture=screen;
                viewport.texture=screen;
            }
            lens.aspect=aspect;
            lens.fieldOfView=Mathf.Max(49,2*Mathf.Atan(.46f/aspect)*Mathf.Rad2Deg);
            float angle=lens.fieldOfView*.32f;
            // 横屏向前推近镜头，竖屏保留完整护栏。
            float followDistance=Mathf.Clamp(7.3f/aspect,4.5f,6.4f);
            lens.transform.localPosition=new Vector3(0, .4f+followDistance*Mathf.Tan(angle*Mathf.Deg2Rad),z-followDistance);
            lens.transform.localRotation=Quaternion.Euler(angle*.37f,0,0);
            ninja.localScale=Vector3.one*Mathf.Lerp(1,1.94f,1-z/Finish);
            for(int j=0;j<ribs.Count;j++)
                ribs[j].localPosition=new Vector3(0,.003f,j*.75f-4+stride%.75f);
        }
    }
}
