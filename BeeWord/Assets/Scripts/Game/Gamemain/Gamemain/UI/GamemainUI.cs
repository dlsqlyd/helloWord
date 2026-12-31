using System.Collections.Generic;
using SP.Framework;
using UnityEngine;

namespace Slot.Game
{
    public partial class GamemainUI : BaseUI
    {
        [SerializeField] Shader stageShader;
        [SerializeField] Font typeface;
        [SerializeField,Min(.1f)] float beltSpeed=.58f;
        [SerializeField,Range(0,.95f)] float bounce=.79f;
        [SerializeField,Range(.01f,.5f)] float lossThreshold=.1f;
        public override bool PlayEffectOnOpen=>false;
        public override bool PlaySound=>false;

        readonly struct Variety
        {
            internal readonly string Name;
            internal readonly int Skin,Pulp;
            internal readonly float Mass;
            internal readonly Vector3 Radius;
            internal Variety(string name,int skin,int pulp,float kg,float x,float y,float z)
            {
                Name=name; Skin=skin; Pulp=pulp; Mass=kg; Radius=new Vector3(x,y,z);
            }
        }
        static readonly Variety[] Types={
            new("西瓜",0x53CA4C,0xFF3448,3.2f,.53f,.49f,.54f),
            new("橘子",0xFF8612,0xFFD34D,1,.38f,.34f,.38f),
            new("柠檬",0xFFE42C,0xFFF2AC,.78f,.32f,.4f,.32f),
            new("苹果",0xF62F41,0xFFF4DA,1.3f,.39f,.4f,.39f),
            new("青柠",0x9AE427,0xE2FF85,.67f,.31f,.32f,.31f),
            new("蓝莓",0x5966DB,0xB7CCFC,.48f,.27f,.27f,.27f),
            new("菠萝",0xFFAD19,0xFFE478,2.2f,.4f,.57f,.4f),
            new("水蜜桃",0xFF91A5,0xFFDBAA,1.2f,.4f,.38f,.4f),
            new("李子",0x992577,0xED5C60,.87f,.33f,.37f,.33f),
            new("椰子",0xA35B34,0xFFF8EC,2.6f,.46f,.5f,.46f)
        };
        sealed class Fruit
        {
            internal int kind;
            internal Rigidbody body;
            internal MeshCollider hull;
            internal MeshFilter mesh;
            internal Material paint;
            internal FruitSolid solid;
            internal Transform shadow,leaves;
            internal float initial;
            internal float Ratio=>solid.Volume/initial;
        }
        sealed class Slash
        {
            internal Transform light,warning;
            internal float x,slope,z,speed,aim,travel;
            internal Vector3 source;
            internal readonly HashSet<Fruit> struck=new();
        }
        readonly List<Fruit> fruits=new();
        readonly List<Slash> slashes=new();
        Fruit player;
        Transform crown;
        [Header("Ninja • seconds (start / finish)")]
        [SerializeField] Vector2 bladeFlight=new Vector2(.64f,.36f);
        [SerializeField] Vector2 comboInterval=new Vector2(.55f,.37f);
        [SerializeField] Vector2 restInterval=new Vector2(.95f,.54f);
        [SerializeField] Vector2 angleRange=new Vector2(34f,55f);
        float steer,wait,strokeTime,windup,tilt,aim,phase;
        int wave,cutsLeft,direction;
        bool released;
        const float Strike=.16f, Recovery=.075f;
        static readonly Vector3 Guard=new Vector3(.83f,.96f,-1.05f);
        bool playing;
        public override void Init() { }
        public override void Refresh()
        {
            if(world) return;
            BuildStage();
            BuildHud();
            Choose();
        }

        Fruit Spawn(int index,Vector3 at,bool display)
        {
            var t=Node(Types[index].Name,world,at);
            var spec=Types[index];
            var f=new Fruit {kind=index,solid=FruitSolid.Create(spec.Radius),mesh=t.gameObject.AddComponent<MeshFilter>(),
                paint=new Material(stageShader)};
            f.paint.SetColor("_Tint",Hex(spec.Skin));
            f.paint.SetColor("_Pulp",Hex(spec.Pulp));
            f.paint.SetFloat("_Kind",index);
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=f.paint;
            f.initial=f.solid.Volume;
            if (!display)
            {
                f.hull=t.gameObject.AddComponent<MeshCollider>();
                f.hull.convex=true;
                f.body=t.gameObject.AddComponent<Rigidbody>();
                f.body.interpolation=RigidbodyInterpolation.Interpolate;
                f.body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
                f.body.angularDrag=1.3f;
                f.shadow=Shape(world,Vector3.zero,Vector3.one,0x162B3A,true);
            }
            Apply(f);
            f.leaves=Node("Leaves",t,new Vector3(0,spec.Radius.y*.92f,0));
            if (index!=0 && index!=9)
            {
                int count=index==6?7:2;
                for(int j=0;j<count;j++)
                {
                    var leaf=Shape(f.leaves,Vector3.up*(index==6?.13f:.05f),new Vector3(.105f,index==6?.52f:.26f,.08f),0x50AB3E,true);
                    leaf.localRotation=Quaternion.Euler(0,360f*j/count,index==6?20+j*5:56);
                }
            }
            fruits.Add(f);
            return f;
        }

        void Apply(Fruit f)
        {
            var old=f.mesh.sharedMesh;
            var mesh=f.solid.Build();
            f.mesh.sharedMesh=mesh;
            Vector3 c=f.solid.Center;
            f.paint.SetVector("_Origin",new Vector4(c.x,c.y,c.z,Types[f.kind].Radius.x));
            if (f.body)
            {
                f.hull.sharedMesh=mesh;
                f.body.mass=Types[f.kind].Mass*f.Ratio;
                f.body.ResetCenterOfMass();
                f.body.ResetInertiaTensor();
            }
            if(old) Destroy(old);
        }

        void Discard(Fruit f)
        {
            f.mesh.gameObject.SetActive(false);
            Destroy(f.mesh.sharedMesh);
            Destroy(f.paint);
            Destroy(f.mesh.gameObject);
            if(f.shadow) Destroy(f.shadow.gameObject);
            fruits.Remove(f);
        }

        void ResetRun()
        {
            playing=false;
            while(fruits.Count>0) Discard(fruits[fruits.Count-1]);
            foreach(var s in slashes) DestroySlash(s);
            slashes.Clear();
            if(crown) Destroy(crown.gameObject);
            steer=stride=0;
            wave=0;
            cutsLeft=0;
            direction=1;
            Pose(Guard,-28,0);
            player=null;
        }

        void StartRun(int kind)
        {
            ResetRun();
            SetPanels(false,false);
            player=Spawn(kind,new Vector3(0,3.1f,0),false);
            for(int i=0;i<8;i++)
            {
                int lane=i%3;
                float x=i<2?(i==0?-1.22f:1.22f):(lane-1)*1.47f;
                var f=Spawn((kind+i+1)%Types.Length,new Vector3(x,Random.Range(2f,4f),i<2?.08f:1.35f+(i-2)/3*1.38f),false);
                f.body.velocity=new Vector3(Random.Range(-1f,1f),0,0);
            }
            crown=Node("Player marker",world,Vector3.zero);
            for(int i=-1;i<=1;i+=2)
                Shape(crown,new Vector3(i*.085f,0,0),new Vector3(.24f,.075f,.08f),0xFFFF73,false,true).localEulerAngles=new Vector3(0,0,36*i);
            wait=1.1f;
            playing=true;
            UpdateHud();
        }

        // Shoulder, grip and torso move together. Keep the release angle in the belt's XY plane.
        void Pose(Vector3 hand,float roll,float turn)
        {
            ninja.localRotation=Quaternion.Euler(0,turn,0);
            wrist.localPosition=hand-arm.localPosition;
            wrist.rotation=Quaternion.Euler(0,0,roll);
            Vector3 reach=wrist.localPosition;
            sleeve.localPosition=reach*.5f;
            sleeve.localRotation=Quaternion.FromToRotation(Vector3.up,reach.normalized);
            sleeve.localScale=new Vector3(.57f,reach.magnitude+.31f,.57f);
        }

        float Tempo(Vector2 range)=>Mathf.Lerp(range.x,range.y,phase);

        void BeginStroke(bool first)
        {
            direction=-direction;
            strokeTime=0;
            released=false;
            float minTilt=Mathf.Clamp(angleRange.x,22,62);
            tilt=direction*Random.Range(minTilt,Mathf.Clamp(angleRange.y,minTilt,62));
            windup=first ? Mathf.Lerp(.33f,.19f,phase) :
                Mathf.Max(.08f,Tempo(comboInterval)-Strike-Recovery);
            // Lock the aim before the swing. Follow-up cuts cover nearby lanes without tracking mid-flight.
            float x=player.body.worldCenterOfMass.x-Origin.x;
            aim=Mathf.Clamp(x+(first?0:direction*.36f),-2.12f,2.12f);
        }

        void AnimateSword(float dt)
        {
            if(cutsLeft==0)
            {
                wait-=dt;
                if(wait>0) return;
                phase=Mathf.Clamp01(player.body.position.z/Finish);
                cutsLeft=phase<.2f?1:phase<.52f?2:wave%3==0?4:3;
                wave++;
                BeginStroke(true);
            }
            strokeTime+=dt;
            Vector3 raised=new Vector3(.35f+direction*.77f,1.61f,-1.02f);
            Vector3 contact=new Vector3(.24f,1.04f,-1.32f);
            Vector3 low=new Vector3(.24f-direction*.75f,.38f,-1.16f);
            float t=(strokeTime-windup)/Strike;
            if(t<0)
            {
                float f=Mathf.SmoothStep(0,1,strokeTime/windup);
                Pose(Vector3.Lerp(Guard,raised,f),Mathf.Lerp(-28,-direction*26,f),-direction*20*f);
                return;
            }
            const float impact=.54f;
            if(t<impact)
            {
                float f=t/impact;
                Pose(Vector3.Lerp(raised,contact,f*f),Mathf.Lerp(-direction*26,tilt,f*f),-direction*20*(1-f*f));
                return;
            }
            if(!released)
            {
                // Sample the exact key pose even when the render frame skipped the release time.
                Pose(contact,tilt,0);
                EmitSlash();
                released=true;
                return;
            }
            if(t<1)
            {
                float f=(t-impact)/(1-impact);
                Pose(Vector3.Lerp(contact,low,f),Mathf.Lerp(tilt,direction*106,f),direction*24*f);
                return;
            }
            float back=Mathf.SmoothStep(0,1,(strokeTime-windup-Strike)/Recovery);
            Pose(Vector3.Lerp(low,Guard,back),Mathf.Lerp(direction*106,-28,back),direction*24*(1-back));
            if(strokeTime<windup+Strike+Recovery) return;
            if(--cutsLeft>0) BeginStroke(false);
            else wait=Tempo(restInterval);
        }

        void EmitSlash()
        {
            Vector3 source=world.InverseTransformPoint(blade.position);
            Vector3 axis=world.InverseTransformDirection(blade.up);
            float distance=Mathf.Max(.1f,source.z-player.body.position.z);
            var s=new Slash { source=source,z=source.z,aim=aim,slope=axis.x/axis.y,
                travel=distance,speed=distance/Mathf.Max(.2f,Tempo(bladeFlight)) };
            s.light=Node("Diagonal cut",world,source);
            s.light.localRotation=Quaternion.Euler(0,0,-Mathf.Atan(s.slope)*Mathf.Rad2Deg);
            Shape(s.light,Vector3.zero,new Vector3(.065f,5,.043f),0x60DFFF,false,true);
            Shape(s.light,new Vector3(0,0,-.028f),new Vector3(.027f,5,.026f),0xFFFFFF,false,true);
            s.warning=Shape(world,Vector3.zero,Vector3.one,0xFFAB56,false,true);
            PositionSlash(s);
            slashes.Add(s);
        }

        static void PositionSlash(Slash s)
        {
            // Extend out of the blade, then hold a stable cutting plane through the dodge zone.
            float f=Mathf.SmoothStep(0,1,(s.source.z-s.z)/(.42f*s.travel));
            Vector3 center=Vector3.Lerp(s.source,new Vector3(s.aim+.95f*s.slope,1.35f,0),f);
            center.z=s.z;
            s.light.localPosition=center;
            s.light.localScale=new Vector3(1,Mathf.Lerp(.54f,1.25f,f),1);
            s.x=center.x-(center.y-.4f)*s.slope;
            s.warning.localPosition=new Vector3(s.x-.4f*s.slope,.024f,s.z-.82f);
            s.warning.localScale=new Vector3(.044f,.012f,1.64f);
            s.warning.gameObject.SetActive(f>.7f);
        }

        void Cut(Fruit f,Slash s)
        {
            var t=f.mesh.transform;
            Vector3 n=new Vector3(1,-s.slope,0).normalized;
            Vector3 point=Origin+new Vector3(s.x,.4f,0);
            Vector3 local=t.InverseTransformDirection(n);
            float d=Vector3.Dot(local,t.InverseTransformPoint(point)+f.solid.Center);
            if(!f.solid.Slice(local,d,out var keep,out var chip)) return;
            Vector3 old=f.solid.Center;
            var piece=Node("Slice",world,t.localPosition+t.localRotation*(chip.Center-old));
            piece.localRotation=t.localRotation;
            var chipMesh=chip.Build();
            piece.gameObject.AddComponent<MeshFilter>().sharedMesh=chipMesh;
            var mat=new Material(f.paint);
            mat.SetVector("_Origin",new Vector4(chip.Center.x,chip.Center.y,chip.Center.z,Types[f.kind].Radius.x));
            piece.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
            var rb=piece.gameObject.AddComponent<Rigidbody>();
            rb.velocity=f.body.velocity+Vector3.up*2.4f+n*Mathf.Sign(Vector3.Dot(local,chip.Center)-d)*3;
            rb.angularVelocity=Random.onUnitSphere*9;
            Destroy(piece.gameObject,1.1f); Destroy(mat,1.12f); Destroy(chipMesh,1.12f);
            f.body.position+=t.rotation*(keep.Center-old);
            f.solid=keep;
            if(f.leaves) Destroy(f.leaves.gameObject);
            Apply(f);
            if(f==player) flash=.22f;
            if(f.Ratio<lossThreshold)
            {
                if(f==player) EndRun(false);
                else Discard(f);
            }
        }

        void DestroySlash(Slash s)
        {
            Destroy(s.light.gameObject);
            Destroy(s.warning.gameObject);
        }

        void FixedUpdate()
        {
            if(!playing) return;
            float dt=Time.fixedDeltaTime;
            stride+=beltSpeed*dt;
            if (player.body.position.y < -2f) { EndRun(false); return; }
            for (int i=fruits.Count-1;i>=0;i--)
            {
                var f=fruits[i];
                var b=f.body;
                if (f!=player && b.position.z>Finish+.65f) { Discard(f); continue; }
                var v=b.velocity;
                float lateral=f==player?steer:Mathf.Sin(stride*2.1f+f.kind)*.64f;
                float acc=(f==player?34:4)/Mathf.Sqrt(b.mass+.25f);
                float zAccel=b.worldCenterOfMass.y<.85f?12f:1.4f;
                b.AddForce(new Vector3(Mathf.Clamp((lateral-v.x)*10,-acc,acc),0,
                    Mathf.Clamp((beltSpeed-v.z)*zAccel,-9,9)),ForceMode.Acceleration);
            }
            // Sweep over the whole physics step, including very thin remnants.
            for(int i=slashes.Count-1;i>=0 && playing;i--)
            {
                var s=slashes[i];
                float prev=s.z;
                s.z-=s.speed*dt;
                PositionSlash(s);
                for(int j=fruits.Count-1;j>=0 && playing;j--)
                {
                    var f=fruits[j];
                    float z=f.body.worldCenterOfMass.z;
                    if(z<=prev+.15f && z>=s.z && s.struck.Add(f)) Cut(f,s);
                }
                if(s.z<player.body.position.z-3) { DestroySlash(s); slashes.RemoveAt(i); }
            }
            if(playing && player.body.position.z>=Finish) EndRun(true);
        }

        void Update()
        {
            if(!world) return;
            float dt=Time.deltaTime;
            Follow(player==null?0:Mathf.Clamp(player.body.position.z,0,Finish));
            if(!playing) { if(player==null) ArrangeChoices(); return; }
            ReadSteering();
            AnimateSword(dt);
            foreach(var f in fruits)
            {
                var c=f.hull.bounds;
                var p=f.mesh.transform.localPosition;
                f.shadow.localPosition=new Vector3(p.x,.015f,p.z);
                f.shadow.localScale=new Vector3(c.size.x*.94f,.009f,c.size.z*.9f);
            }
            crown.localPosition=player.mesh.transform.localPosition+Vector3.up*(player.hull.bounds.extents.y+.32f);
            UpdateHud();
        }

        void OnDisable(){ if(world) world.gameObject.SetActive(false); }
        void OnEnable(){ if(world) world.gameObject.SetActive(true); }
        void OnDestroy()
        {
            if(world) { ResetRun(); Destroy(world.gameObject); }
            if(lens) lens.targetTexture=null;
            if(screen){screen.Release(); Destroy(screen);}
            if(rubber) Destroy(rubber);
            foreach(var mat in paints.Values) Destroy(mat);
            if(hudFont){Destroy(hudFont.material);foreach(var atlas in hudFont.atlasTextures) Destroy(atlas);Destroy(hudFont);}
        }
    }
}
