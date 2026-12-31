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

        Transform Shape(Transform parent,Vector3 at,Vector3 size,int tint,bool ball=false,bool bright=false,bool physical=false)
        {
            var obj=GameObject.CreatePrimitive(ball?PrimitiveType.Sphere:PrimitiveType.Cube);
            var t=obj.transform;
            t.SetParent(parent,false);
            t.localPosition=at;
            t.localScale=size;
            var col=obj.GetComponent<Collider>();
            if (!physical) { col.enabled=false; Destroy(col); }
            int key=bright?~tint:tint;
            if (!paints.TryGetValue(key,out var mat))
            {
                mat=new Material(stageShader);
                mat.SetColor("_Tint",Hex(tint));
                mat.SetFloat("_Kind",bright?-2:-1);
                paints.Add(key,mat);
            }
            obj.GetComponent<Renderer>().sharedMaterial=mat;
            return t;
        }

        void BuildStage()
        {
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
            var belt=Shape(deck.transform,new Vector3(0,-.22f,10),new Vector3(5.4f,.44f,29),0x355660,false,false,true);
            belt.name="Conveyor";
            belt.GetComponent<Collider>().sharedMaterial=rubber;
            for(int j=0;j<38;j++)
                ribs.Add(Shape(deck.transform,new Vector3(0,.003f,0),new Vector3(5.1f,.006f,.034f),0x192F40));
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
                Shape(world,new Vector3(6*side,2,10),new Vector3(.3f,15,40),0x1D3040);
                for(int j=-1;j<=8;j++)
                {
                    float z=3.4f*j;
                    Shape(world,new Vector3(side*5.5f,2,z),new Vector3(.46f,14,.42f),0x602F30);
                    Shape(world,new Vector3(side*4.5f,4,z),new Vector3(.07f,4,.07f),0x36223B);
                    Shape(world,new Vector3(side*4.5f,2.45f,z),new Vector3(.82f,1.18f,.82f),0xFF572C,true);
                    for(int k=-1;k<=1;k+=2)
                        Shape(world,new Vector3(side*4.5f,2.45f+k*.5f,z),new Vector3(.56f,.12f,.56f),0xFFBA49,false,true);
                    Shape(world,new Vector3(side*3,-.4f,z),new Vector3(.55f,.28f,.9f),0xC39057);
                }
            }
            Shape(world,new Vector3(0,-1,9),new Vector3(14,.3f,37),0x151C30);
            Shape(world,new Vector3(0,4,29),new Vector3(18,18,.3f),0x38243D);
            Shape(world,new Vector3(0,4,28.6f),new Vector3(8,8,.24f),0xFF8B51,true,true);
            for(int i=0;i<12;i++)
                Shape(deck.transform,new Vector3(-2.31f+i*.42f,.012f,Finish),new Vector3(.39f,.01f,.22f),0xFFE291,false,true);
            BuildSprings();
            BuildNinja();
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
            Shape(ninja,new Vector3(-1.3f,1.32f,.37f),new Vector3(1.85f,.32f,.15f),red).localEulerAngles=new Vector3(0,0,-16);
            for(int s=-1;s<=1;s+=2)
            {
                Shape(ninja,new Vector3(.41f*s,2.05f,-.999f),new Vector3(.47f,.12f,.052f),0xFFED92,true,true).localEulerAngles=new Vector3(0,0,s*16);
                Shape(ninja,new Vector3(.59f*s,.64f,-.49f),new Vector3(.18f,1.73f,.18f),0x534562).localEulerAngles=new Vector3(0,0,s*40);
            }
            Shape(ninja,new Vector3(0,2.47f,-1),Vector3.one*.27f,gold).localEulerAngles=new Vector3(0,0,45);
            Shape(ninja,new Vector3(-.94f,.51f,-.62f),new Vector3(.65f,1.31f,.72f),ink,true);
            arm=Node("Shoulder",ninja,new Vector3(.77f,.89f,-.48f));
            sleeve=Shape(arm,Vector3.zero,Vector3.one,ink,true);
            wrist=Node("Sword hand",arm,Vector3.zero);
            Shape(wrist,Vector3.zero,new Vector3(.16f,1.13f,.16f),0x721D36);
            Shape(wrist,Vector3.zero,Vector3.one*.57f,0x434361,true);
            Shape(wrist,new Vector3(0,.54f,0),new Vector3(.66f,.12f,.38f),gold);
            blade=Shape(wrist,new Vector3(0,1.92f,0),new Vector3(.17f,2.7f,.11f),0xB1DFFF);
            Shape(wrist,new Vector3(-.084f,1.92f,0),new Vector3(.036f,2.7f,.116f),0xF6FFFF,false,true);
        }

        void Follow(float z)
        {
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
