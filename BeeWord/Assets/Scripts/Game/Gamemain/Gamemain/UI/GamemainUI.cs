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
            internal float initial,think,destination,size;
            internal int usedPads;
            internal FruitSkill Skill=>SlashRoster.Traits[kind].Skill;
            internal bool usedGuard;
            internal float boostUntil;
            internal float Ratio=>solid.Volume/initial;
        }
        sealed class Slash
        {
            internal Transform light,warning;
            internal bool moved;
            internal float startX;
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
        const float SwingSpeedMultiplier=2f, RivalTargetChance=.30f;
        const float BaseStrike=.16f, BaseRecovery=.075f, BaseComboPause=.08f;
        const float Strike=BaseStrike/SwingSpeedMultiplier;
        float CooldownScale=>SlashChallenges.CooldownScale(phase);
        float Recovery=>BaseRecovery*CooldownScale;
        static readonly Vector3 Guard=new Vector3(.83f,.96f,-1.05f);
        bool playing;
        bool Training=>story && levelIndex==0;
        const int RequiredDodges=2;
        int dodges;
        float aimStart;
        bool aimedMovement;
        void TrainingHint()
        {
            tipLabel.text=dodges>=RequiredDodges?"闪避完成   ·   保住果肉到终点":
                "出刀时左右移动躲开   "+dodges+" / "+RequiredDodges;
        }
        public override void Init() { }
        public override void Refresh()
        {
            if(world) return;
            BuildStage();
            BuildHud();
            Choose();
        }

        Fruit Spawn(int index,Vector3 at,bool display,float size=1)
        {
            var t=Node(Types[index].Name,world,at);
            var spec=Types[index];
            var f=new Fruit {kind=index,size=size,solid=FruitSolid.Create(spec.Radius*size),mesh=t.gameObject.AddComponent<MeshFilter>(),
                paint=new Material(stageShader)};
            f.paint.SetColor("_Tint",Hex(spec.Skin));
            f.paint.SetColor("_Pulp",Hex(spec.Pulp));
            f.paint.SetFloat("_Kind",index);
            f.paint.SetVector("_Radii",spec.Radius*size);
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=f.paint;
            f.initial=f.solid.Volume;
            if (!display)
            {
                f.hull=t.gameObject.AddComponent<MeshCollider>();
                f.hull.convex=true;
                f.hull.sharedMaterial=PhysicsFor(index);
                f.destination=at.x;
                f.body=t.gameObject.AddComponent<Rigidbody>();
                f.body.interpolation=RigidbodyInterpolation.Interpolate;
                f.body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
                f.body.angularDrag=1.3f;
                f.shadow=Shape(deck.transform,Vector3.zero,Vector3.one,0x162B3A,true);
            }
            Apply(f);
            f.leaves=Node("Leaves",t,new Vector3(0,spec.Radius.y*.92f*size,0));
            if (index!=0 && index!=9)
            {
                if(index!=5 && index!=6)
                    Shape(f.leaves,new Vector3(0,.049f,0)*size,new Vector3(.045f,.165f,.045f)*size,0x724126)
                        .localEulerAngles=new Vector3(0,0,14);
                int count=index==6?9:2;
                for(int j=0;j<count;j++)
                {
                    var leaf=Shape(f.leaves,Vector3.up*(index==6?.13f:.05f),new Vector3(.13f,index==6?.54f:.27f,.058f)*size,j%2==0?0x82D53C:0x318837,true);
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
            f.paint.SetVector("_Origin",new Vector4(c.x,c.y,c.z,Types[f.kind].Radius.x*f.size));
            if (f.body)
            {
                f.hull.sharedMesh=mesh;
                f.body.mass=Types[f.kind].Mass*f.Ratio*f.size*f.size*f.size*(f.Skill==FruitSkill.Heavy?1.4f:1);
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
            arcCount=0;
            arc.enabled=false;
            HideMarks();
            kick=0;
            foreach(var drop in spray) if(drop.node) drop.node.gameObject.SetActive(false);
            StopSlowMotion();
            PositionDeck(0,true);
            foreach(var pad in pads) pad.gameObject.SetActive(false);
            playing=false;
            while(fruits.Count>0) Discard(fruits[fruits.Count-1]);
            foreach(var s in slashes) DestroySlash(s);
            slashes.Clear();
            if(crown) Destroy(crown.gameObject);
            if(landing) Destroy(landing.gameObject);
            landing=null;
            if(offhand) offhand.gameObject.SetActive(false);
            crest.gameObject.SetActive(false);
            finishStripe.gameObject.SetActive(true);
            dropTime=Level.DropEvery;
            dropNumber=0;
            steer=stride=0;
            phase=0;
            wave=0;
            cutsLeft=0;
            direction=1;
            Pose(Guard,-28,0);
            targetFruit=null;
            player=null;
        }

        void StartRun(int kind)
        {
            if(daily && DailyCourse.DateId(System.DateTime.Now)!=course.Day)
            {
                Choose();
                return;
            }
            ResetRun();
            StartChallenge();
            SetPanels(false,false);
            PrepareBoss();
            SetupMechanics();
            dodges=0;
            if(Training) TrainingHint();
            SelectCrest();
            if(story) cue.text="第 "+(levelIndex+1)+" 关   "+Level.Name;
            cue.color=Color.white;
            player=Spawn(kind,new Vector3(0,3.1f,0),false);
            InitMode();
            for(int i=0;i<Level.Rivals;i++)
            {
                int lane=i%3;
                float x=i<2?(i==0?-1.22f:1.22f):(lane-1)*1.47f;
                var f=Spawn((kind+i+1)%Types.Length,new Vector3(x,Roll(dropRoll,2f,4f),i<2?.08f:1.35f+(i-2)/3*1.38f),false);
                f.body.velocity=new Vector3(Roll(dropRoll,-1f,1f),0,0);
            }
            crown=Node("Player marker",world,Vector3.zero);
            for(int i=-1;i<=1;i+=2)
                Shape(crown,new Vector3(i*.085f,0,0),new Vector3(.24f,.075f,.08f),0xFFFF73,false,true).localEulerAngles=new Vector3(0,0,36*i);
            wait=1.1f*CooldownScale;
            playing=true;
            UpdateHud();
        }

        // Shoulder, grip and torso move together. Keep the release angle in the belt's XY plane.
        void Pose(Vector3 hand,float roll,float turn)
        {
            float load=Mathf.Abs(turn)/24f;
            ninja.localRotation=Quaternion.Euler(-load*5,turn,-turn*.22f);
            ninja.localPosition=new Vector3(turn*.008f,-load*.13f,Finish+3);
            scarf.localRotation=Quaternion.Euler(0,turn*.63f,-15+7*Mathf.Sin(Time.time*5)-load*26);
            scarfTip.localRotation=Quaternion.Euler(0,0,16*Mathf.Sin(Time.time*5-.9f)-turn*.7f);
            Vector3 support=new Vector3(-.94f,.19f,-.79f);
            if(offhand && offhand.gameObject.activeSelf)
            {
                bool left=direction>0;
                float blend=left && cutsLeft>0 ? Mathf.SmoothStep(0,1,Mathf.Min(
                    strokeTime/Mathf.Max(.001f,windup),(windup+Strike+Recovery-strokeTime)/Recovery)) : 0;
                offhand.rotation=Quaternion.Euler(0,0,Mathf.Lerp(32,roll,blend));
                support=Vector3.Lerp(new Vector3(-1,.76f,-1.14f),hand+Vector3.left*.86f,blend);
                offhand.localPosition=support;
                if(left) { hand=Guard; roll=-28; }
            }
            wrist.localPosition=hand-arm.localPosition;
            wrist.rotation=Quaternion.Euler(0,0,roll);
            FitSleeve(secondSleeve,new Vector3(-.82f,.94f,-.48f),support,.55f);
            Vector3 reach=wrist.localPosition;
            elbow.localPosition=reach*.49f+new Vector3(.27f,-.32f-load*.13f,.04f);
            FitSleeve(sleeve,Vector3.zero,elbow.localPosition,.56f);
            FitSleeve(forearm,elbow.localPosition,reach,.47f);
        }

        float Tempo(Vector2 range)=>Mathf.Lerp(range.x,range.y,phase);

        void BeginStroke(bool first)
        {
            if(story && levelIndex==0) direction=-1;
            else if(first || style!=CutStyle.Parallel) direction=-direction;
            strokeTime=0;
            released=false;
            Telegraph();
            if(Training){aimStart=player.body.position.x;aimedMovement=false;}
        }

        void AnimateSword(float dt)
        {
            if(cutsLeft==0)
            {
                wait-=dt;
                if(wait>0) { Pose(Guard+Vector3.up*(.035f*Mathf.Sin(Time.time*4)),-28,0); return; }
                // 整组招式共用出手时的节奏，避免十字斩的两刀错开。
                phase=SlashChallenges.Pressure(elapsed,Level.Seconds,endless);
                if(Level.Boss && SlashChallenges.Phase(phase)>bossPhase)
                {
                    BossStage();
                    return;
                }
                PrepareAttack();
                BeginStroke(true);
            }
            strokeTime+=dt;
            if(move.Blades>1 && !released) PreviewVolley();
            Vector3 raised=new Vector3(.35f+direction*.77f,1.61f,-1.02f);
            float raisedRoll=-direction*26;
            switch(style)
            {
                case CutStyle.Scissors:
                case CutStyle.Fork:
                case CutStyle.MirrorSweep:
                case CutStyle.MirrorNeedle:
                case CutStyle.Sweep:
                case CutStyle.Needle:
                    raised=new Vector3(.2f+Mathf.Sign(tilt)*.89f,2.08f,-1.14f);
                    raisedRoll=-Mathf.Sign(tilt)*68;
                    break;
                case CutStyle.Return: raised=new Vector3(.18f+direction,1.33f,-1.05f); raisedRoll=-direction*68; break;
                case CutStyle.Gate: raised=new Vector3(.16f+direction*.82f,2.07f,-.94f); raisedRoll=-direction*21; break;
                case CutStyle.Echo: raised=new Vector3(.2f+direction*.62f,.58f,-1.23f); raisedRoll=-direction*77; break;
                case CutStyle.Fan: raised=new Vector3(.18f+direction*.98f,2.16f,-1.06f); raisedRoll=-direction*58; break;
                case CutStyle.Barrage: raised=new Vector3(.26f+direction*.86f,.52f,-.92f); raisedRoll=-direction*71; break;
                case CutStyle.Draw: raised=new Vector3(-.22f,.32f,-1.12f); raisedRoll=direction*87; break;
                case CutStyle.Cross: raised.y=2.04f; raisedRoll=-direction*52; break;
                case CutStyle.Parallel: raised.x=.28f+direction*.94f; raisedRoll=-direction*8; break;
                case CutStyle.Chain: raised.y=1.24f; raisedRoll=-direction*43; break;
            }
            Vector3 contact=new Vector3(.24f,1.04f,-1.32f);
            Vector3 low=new Vector3(.24f-direction*.75f,.38f,-1.16f);
            float t=(strokeTime-windup)/Strike;
            if(t<0)
            {
                float f=Mathf.SmoothStep(0,1,strokeTime/windup);
                Pose(Vector3.Lerp(Guard,raised,f),Mathf.Lerp(-28,raisedRoll,f),-direction*20*f);
                return;
            }
            const float impact=.54f;
            if(t<impact)
            {
                float f=t/impact;
                Pose(Vector3.Lerp(raised,contact,f*f)+Vector3.back*(.92f*f*(1-f)),Mathf.Lerp(raisedRoll,tilt,f*f),-direction*20*(1-f*f));
                TraceSword();
                return;
            }
            if(!released)
            {
                // Sample the exact key pose even when the render frame skipped the release time.
                Pose(contact,tilt,0);
                TraceSword();
                EmitSlash();
                released=true;
                return;
            }
            if(t<1)
            {
                float f=(t-impact)/(1-impact);
                Pose(Vector3.Lerp(contact,low,f),Mathf.Lerp(tilt,direction*106,f),direction*24*f);
                TraceSword();
                return;
            }
            arc.enabled=false;
            arcCount=0;
            float back=Mathf.SmoothStep(0,1,(strokeTime-windup-Strike)/Recovery);
            Pose(Vector3.Lerp(low,Guard,back),Mathf.Lerp(direction*106,-28,back),direction*24*(1-back));
            if(strokeTime<windup+Strike+Recovery) return;
            if(--cutsLeft>0) BeginStroke(false);
            else
            {
                cue.text="";
                wait=Tempo(restInterval)*Level.Rest*Mathf.Lerp(1,.69f,phase);
                if(endless) wait*=Mathf.Max(.55f,1-.06f*(tier-1));
                if(Level.Boss) wait*=1-.11f*(bossPhase-1);
                wait=Mathf.Max(.22f,wait);
                if(wave%5==0) wait+=Mathf.Lerp(.68f,.12f,phase);
                wait*=CooldownScale;
            }
        }

        void EmitSlash()
        {
            Transform edge=ActiveBlade;
            Vector3 source=world.InverseTransformPoint(edge.position);
            Vector3 axis=world.InverseTransformDirection(edge.up);
            if(HasTarget) targetZ=targetFruit.body.position.z;
            float distance=Mathf.Max(.1f,source.z-targetZ);
            float duration=Mathf.Max(.18f,Tempo(bladeFlight)*move.Flight);
            // 首刀多飞一个实际连刀间隔，与第二刀在目标处汇合。
            if(style==CutStyle.Cross && cutsLeft==2)
                duration+=ComboWindup+Strike+Recovery;
            HideMarks();
            float speed=Mathf.Max(1f,distance/duration-BeltRate);
            for(int i=0;i<move.Blades;i++)
            {
                var path=move.Blades==1?new BladePath(aim,axis.x/axis.y):volley[i];
                LaunchBlade(source,distance,speed,path);
            }
        }

        void LaunchBlade(Vector3 source,float distance,float speed,BladePath path)
        {
            var s=new Slash { startX=aimStart,moved=aimedMovement,source=source,z=source.z,aim=path.X,slope=path.Slope,
                travel=distance,speed=speed };
            s.light=Node("Diagonal cut",world,source);
            s.light.localRotation=Quaternion.Euler(0,0,-Mathf.Atan(s.slope)*Mathf.Rad2Deg);
            DrawWave(s.light,move.Color);
            s.warning=Shape(world,Vector3.zero,Vector3.one,0xFFAB56,false,true);
            PositionSlash(s);
            slashes.Add(s);
        }

        void PositionSlash(Slash s)
        {
            // Extend out of the blade, then hold a stable cutting plane through the dodge zone.
            float f=Mathf.SmoothStep(0,1,(s.source.z-s.z)/(.42f*s.travel));
            Vector3 center=Vector3.Lerp(s.source,new Vector3(s.aim+.95f*s.slope,1.35f,0),f);
            center.z=s.z;
            s.light.localPosition=center;
            s.light.localScale=new Vector3(1,Mathf.Lerp(.54f,1.25f,f),1);
            s.x=center.x-(center.y-.4f)*s.slope;
            float gradient=Mathf.Tan(bank*Mathf.Deg2Rad);
            float groundX=(s.x-.4f*s.slope)/(1-gradient*s.slope);
            s.warning.localPosition=new Vector3(groundX,.024f+groundX*gradient,s.z-.82f);
            s.warning.localRotation=Quaternion.AngleAxis(bank,Vector3.forward);
            s.warning.localScale=new Vector3(.044f,.012f,1.64f);
            s.warning.gameObject.SetActive(f>.7f);
        }

        struct Droplet
        {
            internal Transform node;
            internal Vector3 velocity;
            internal float life,diameter;
        }
        readonly Droplet[] spray=new Droplet[56];
        readonly System.Random sprayRoll=new System.Random(1841);
        int sprayIndex;
        float kick;

        void Spray(Fruit fruit,Vector3 point,Vector3 normal,float fraction)
        {
            bool hero=fruit==player;
            float strength=Mathf.Sqrt(fraction*2);
            if(hero) kick=.014f+.032f*strength;
            int count=(hero?8:3)+(int)((hero?12:4)*strength);
            Vector3 tangent=Vector3.Cross(Vector3.forward,normal);
            int tint=Types[fruit.kind].Pulp;
            for(int i=0;i<count;i++)
            {
                ref var drop=ref spray[sprayIndex];
                sprayIndex=(sprayIndex+1)%spray.Length;
                if(!drop.node)
                    drop.node=Shape(world,Vector3.zero,Vector3.one,tint,true);
                var renderer=drop.node.GetComponent<Renderer>();
                renderer.sharedMaterial=StagePaint(tint,false);
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                drop.node.position=point;
                drop.node.gameObject.SetActive(true);
                drop.velocity=fruit.body.velocity*.36f+Vector3.up*Roll(sprayRoll,1,3.1f)
                    +normal*Roll(sprayRoll,-2.6f,2.6f)+tangent*Roll(sprayRoll,-1,1)
                    +Vector3.forward*Roll(sprayRoll,-1.9f,.8f);
                drop.life=Roll(sprayRoll,.24f,.5f);
                drop.diameter=Roll(sprayRoll,.038f,.095f)*(.55f+strength)*fruit.size;
                drop.node.localScale=Vector3.one*drop.diameter;
            }
        }

        void TickSpray(float dt)
        {
            if(kick>0)
            {
                lens.transform.localPosition+=new Vector3(Mathf.Sin(kick*270),Mathf.Cos(kick*210),0)*kick;
                kick=Mathf.Max(0,kick-Time.unscaledDeltaTime*.37f);
            }
            for(int i=0;i<spray.Length;i++)
            {
                ref var drop=ref spray[i];
                if(!drop.node || !drop.node.gameObject.activeSelf) continue;
                drop.velocity.y-=13*dt;
                drop.node.position+=drop.velocity*dt;
                drop.life-=dt;
                if(drop.life<=0 || drop.node.localPosition.y<.015f)
                {
                    drop.node.gameObject.SetActive(false);
                    continue;
                }
                drop.node.localScale=new Vector3(1,1,1+.23f*drop.velocity.magnitude)
                    *(drop.diameter*Mathf.Clamp01(drop.life*8));
                if(drop.velocity.sqrMagnitude>.001f)
                    drop.node.rotation=Quaternion.FromToRotation(Vector3.forward,drop.velocity);
            }
        }

        void Cut(Fruit f,Slash s)
        {
            var t=f.mesh.transform;
            Vector3 n=new Vector3(1,-s.slope,0).normalized;
            Vector3 point=Origin+new Vector3(s.x,.4f,0);
            Vector3 local=t.InverseTransformDirection(n);
            float d=Vector3.Dot(local,t.InverseTransformPoint(point)+f.solid.Center);
            float distance=f.solid.Clearance(local,d);
            if(distance>=0)
            {
                if(Training && f==player && s.moved && Mathf.Abs(f.body.position.x-s.startX)>.32f)
                {
                    dodges++;
                    TrainingHint();
                    if(dodges<=RequiredDodges) ShowSkill(f,dodges==RequiredDodges?"闪避目标完成":"成功躲开！");
                }
                if(distance<=grazeDistance)
                {
                    if(f==player) Graze();
                    if(f.Skill==FruitSkill.Focus)
                    {
                        f.boostUntil=Time.time+3;
                        ShowSkill(f,"极限闪避 · 加速 3 秒");
                    }
                }
                return;
            }
            if(!f.solid.Slice(local,d,out var keep,out var chip)) return;
            if(GuardCut(f,keep,chip)) return;
            if(f.Skill==FruitSkill.Boost)
            {
                f.boostUntil=Time.time+2;
                ShowSkill(f,"果汁爆发 · 加速 2 秒");
            }
            Vector3 old=f.solid.Center;
            Spray(f,t.TransformPoint(chip.CutCenter-old),n,chip.Volume/f.solid.Volume);
            var piece=Node("Slice",world,t.localPosition+t.localRotation*(chip.Center-old));
            piece.localRotation=t.localRotation;
            var chipMesh=chip.Build();
            piece.gameObject.AddComponent<MeshFilter>().sharedMesh=chipMesh;
            var mat=new Material(f.paint);
            mat.SetVector("_Origin",new Vector4(chip.Center.x,chip.Center.y,chip.Center.z,Types[f.kind].Radius.x*f.size));
            piece.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
            var rb=piece.gameObject.AddComponent<Rigidbody>();
            rb.velocity=f.body.velocity+Vector3.up*2.4f+n*Mathf.Sign(Vector3.Dot(local,chip.Center)-d)*3;
            rb.angularVelocity=Random.onUnitSphere*9;
            Destroy(piece.gameObject,1.1f); Destroy(mat,1.12f); Destroy(chipMesh,1.12f);
            f.body.position+=t.rotation*(keep.Center-old);
            f.solid=keep;
            if(f.leaves)
            {
                Vector3 stem=f.leaves.localPosition+old;
                if((Vector3.Dot(local,stem)-d)*(Vector3.Dot(local,chip.Center)-d)>0)
                {
                    f.leaves.SetParent(piece,true);
                    f.leaves.localPosition=stem-chip.Center;
                    f.leaves=null;
                }
                else f.leaves.localPosition=stem-keep.Center;
            }
            Apply(f);
            if(f==player) { flash=.22f; chain.Break(); grazeUntil=0; StopSlowMotion(); Buzz(); }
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
            if(Training && Mathf.Abs(steer)>.35f)
            {
                aimedMovement=true;
                foreach(var slash in slashes) slash.moved=true;
            }
            stride+=BeltRate*dt;
            TickChallenge(dt);
            PositionDeck(endless?Mathf.Repeat(elapsed,30f)/30f:RunProgress,false);
            if (player.body.position.y < -2f) { EndRun(false); return; }
            for (int i=fruits.Count-1;i>=0;i--)
            {
                var f=fruits[i];
                var b=f.body;
                if (f!=player && (b.position.y < -2f || (!royale && (b.position.z>Finish+.65f || b.position.z < player.body.position.z-3.8f)))) { Discard(f); continue; }
                Spring(f);
                var v=b.velocity;
                float acc=(f==player?34:19)*Handling[f.kind].z/Mathf.Sqrt(b.mass+.25f);
                float lateral=f==player?steer:RivalSteering(f,dt,acc);
                Mobility(f,ref lateral,ref acc);
                // 保留前后碰撞空间，逐渐把所有选手带到同一个对决区。
                float forward=(royale||endless)?Mathf.Clamp((Mathf.Min(9f,1.4f+stride)-b.position.z)*1.45f,-2.5f,2.5f):BeltRate;
                float zAccel=b.worldCenterOfMass.y<.85f?12f:1.4f;
                b.AddForce(new Vector3(Mathf.Clamp((lateral-v.x)*10,-acc,acc),0,
                    Mathf.Clamp((forward-v.z)*zAccel,-9,9)),ForceMode.Acceleration);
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
                if(s.z<(royale?Mathf.Min(9f,1.4f+stride)-5:player.body.position.z-3)) { DestroySlash(s); slashes.RemoveAt(i); }
            }
            if(!playing) return;
            if(royale) TickArena();
            else if(!endless && player.body.position.z>=Finish) EndRun(!Training || dodges>=RequiredDodges);
        }

        void Update()
        {
            if(!world) return;
            float dt=Time.deltaTime;
            Follow(player==null?0:Mathf.Clamp(player.body.position.z,0,Finish));
            TickSpray(dt);
            if(!playing)
            {
                if(player==null)
                {
                    if(daily && DailyCourse.DateId(System.DateTime.Now)!=course.Day) RefreshRoster();
                    ArrangeChoices();
                }
                return;
            }
            TickDodge();
            ReadSteering();
            UpdateDrops(dt);
            AnimateSword(dt);
            foreach(var f in fruits)
            {
                var c=f.hull.bounds;
                var p=deck.transform.InverseTransformPoint(f.mesh.transform.position);
                f.shadow.localPosition=new Vector3(p.x,.015f,p.z);
                f.shadow.localScale=new Vector3(c.size.x*.94f,.009f,c.size.z*.9f);
            }
            crown.localPosition=player.mesh.transform.localPosition+Vector3.up*(player.hull.bounds.extents.y+.32f);
            UpdateHud();
        }

        void OnDisable(){ StopSlowMotion(); if(world) world.gameObject.SetActive(false); }
        void OnEnable(){ if(world) world.gameObject.SetActive(true); }
        void OnDestroy()
        {
            if(world) { ResetRun(); Destroy(world.gameObject); }
            if(lens) lens.targetTexture=null;
            if(screen){screen.Release(); Destroy(screen);}
            if(cardSprite) Destroy(cardSprite);
            if(cardTexture) Destroy(cardTexture);
            if(stageBox) Destroy(stageBox);
            if(stageBall) Destroy(stageBall);
            if(waveMesh) Destroy(waveMesh);
            if(arcMesh) Destroy(arcMesh);
            if(rubber) Destroy(rubber);
            foreach(var material in surfaces) if(material) Destroy(material);
            foreach(var mat in paints.Values) Destroy(mat);
            if(hudFont){Destroy(hudFont.material);foreach(var atlas in hudFont.atlasTextures) Destroy(atlas);Destroy(hudFont);}
        }
    }
}
