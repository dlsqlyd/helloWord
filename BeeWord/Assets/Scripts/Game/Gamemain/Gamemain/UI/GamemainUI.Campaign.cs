using UnityEngine;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        int levelIndex, dropNumber;
        SlashLevel Level=>royale?Arena:endless?SlashChallenges.Survival:SlashCampaign.Levels[CourseIndex];
        float BeltRate=>royale?.65f:endless?.7f:beltSpeed/.58f*Finish/Level.Seconds;
        CutStyle style;
        SwordMove move;
        float patternX,patternAngle,dropTime,dropX;
        Transform landing,offhand;
        bool giantDrop;

        // 每种水果的回弹系数倍率、摩擦系数、操控倍率，顺序与 Types 对应。
        static readonly Vector3[] Handling={
            new(.70f,.29f,.76f),new(1,.18f,1),new(1.08f,.12f,1.16f),new(.78f,.24f,1.08f),
            new(1.04f,.15f,1.15f),new(1.12f,.11f,1.21f),new(.68f,.33f,.81f),
            new(1.16f,.17f,1),new(.96f,.22f,1.08f),new(.89f,.31f,.82f)
        };
        readonly PhysicMaterial[] surfaces=new PhysicMaterial[Types.Length];

        PhysicMaterial PhysicsFor(int kind)
        {
            if(surfaces[kind]) return surfaces[kind];
            Vector3 tuning=Handling[kind];
            return surfaces[kind]=new PhysicMaterial(Types[kind].Name)
            {
                bounciness=Mathf.Clamp(bounce*tuning.x+(SlashRoster.Traits[kind].Skill==FruitSkill.Bounce?.055f:0),0,.98f),
                staticFriction=tuning.y+.04f, dynamicFriction=tuning.y,
                bounceCombine=PhysicMaterialCombine.Maximum
            };
        }

        void UpdateDrops(float dt)
        {
            if(Level.DropEvery==0) return;
            dropTime-=dt;
            float z=player.body.position.z+.68f;
            if(z>=Finish-.85f)
            {
                if(landing) landing.gameObject.SetActive(false);
                return;
            }
            if(dropTime>.92f) return;
            if(!landing)
            {
                if(fruits.Count-1>=Level.Cap) { dropTime=.98f; return; }
                giantDrop=Level.Giant && dropNumber%3==0;
                float room=laneWidth-(giantDrop?.83f:.58f);
                dropX=Roll(dropRoll,-room,room);
                landing=Shape(world,Vector3.zero,Vector3.one,giantDrop?0xFF4B24:0xFFBA40,true,true);
            }
            float bound=laneWidth-(giantDrop?.83f:.58f);
            dropX=Mathf.Clamp(dropX,-bound,bound);
            landing.localPosition=new Vector3(dropX,.034f+dropX*Mathf.Tan(bank*Mathf.Deg2Rad),z);
            landing.localRotation=deck.transform.localRotation;
            float width=(giantDrop?1.65f:1f)*(1+.12f*Mathf.Sin(dropTime*19));
            landing.localScale=new Vector3(width,.018f,width);
            if(dropTime>0) return;
            Destroy(landing.gameObject);
            landing=null;
            var next=Spawn(giantDrop?0:dropRoll.Next(Types.Length),new Vector3(dropX,4.15f,z),false,giantDrop?1.45f:1);
            next.body.velocity=Vector3.forward*BeltRate;
            dropNumber++;
            dropTime=Level.DropEvery;
        }

        // 在有限的反应时间和横向加速度内试探落点。AI 只使用已经发出的刀光。
        float RivalSteering(Fruit fruit,float dt,float acceleration)
        {
            fruit.think-=dt;
            var body=fruit.body;
            Vector3 p=body.worldCenterOfMass-Origin;
            if(fruit.think<=0)
            {
                fruit.think=Level.Reaction*Roll(aiRoll,.8f,1.2f);
                float radius=fruit.hull.bounds.extents.x;
                float edge=laneWidth-radius-.06f;
                float best=float.PositiveInfinity;
                float target=p.x;
                for(int k=-6;k<=6;k++)
                {
                    float x=Mathf.Clamp(p.x+k*.32f,-edge,edge);
                    float cost=Mathf.Abs(x-p.x)*.36f+Mathf.Abs(x)*.035f;
                    foreach(var s in slashes)
                    {
                        float t=(s.z-p.z)/(s.speed+BeltRate);
                        if(t<=0 || t>.9f || s.struck.Contains(fruit)) continue;
                        float inertia=p.x+body.velocity.x*t;
                        float reach=.5f*acceleration*t*t;
                        float predicted=Mathf.Clamp(x,inertia-reach,inertia+reach);
                        float y=Mathf.Max(radius+predicted*Mathf.Tan(bank*Mathf.Deg2Rad),p.y+body.velocity.y*t-4.905f*t*t);
                        float clearance=Mathf.Abs(predicted-s.aim-s.slope*(y-.4f))/Mathf.Sqrt(1+s.slope*s.slope);
                        cost+=Mathf.Max(0,radius+.2f-clearance)*12;
                    }
                    foreach(var other in fruits)
                    {
                        if(other==fruit) continue;
                        var q=other.body.worldCenterOfMass-Origin;
                        if(Mathf.Abs(q.z-p.z)>1.15f) continue;
                        float gap=radius+other.hull.bounds.extents.x-Mathf.Abs(x-q.x);
                        if(gap>0) cost+=gap*(other.body.mass>body.mass?2.2f:.65f);
                    }
                    if(cost<best) { best=cost; target=x; }
                }
                fruit.destination=target;
            }
            return Mathf.Clamp((fruit.destination-p.x)*8,-4.3f,4.3f);
        }

        // 每组只抽一次。多刀共享目标，目标被切掉时沿用上次锁定的位置。
        Fruit SelectAttackTarget()
        {
            if(fruits.Count<2 || targetRoll.NextDouble()>=RivalTargetChance) return player;
            int count=0;
            Fruit chosen=player;
            foreach(var f in fruits)
            {
                if(f==player || !f.body || f.body.position.y < -2f) continue;
                if(targetRoll.Next(++count)==0) chosen=f;
            }
            return chosen;
        }

        float targetZ;
        bool HasTarget=>targetFruit!=null && targetFruit.body && targetFruit.body.gameObject.activeSelf;
        // 以原始连刀周期计算 CD，挥刀提速不重复压缩间隔。
        float ComboWindup=>Mathf.Max(BaseComboPause+BaseStrike+BaseRecovery,
            Tempo(comboInterval)*move.Gap)*CooldownScale-Strike-Recovery;

        void PrepareAttack()
        {
            style=SlashChallenges.PickMove(Level,CourseIndex,endless,royale,tier,bossPhase,wave,phase,style,attackRoll,introWave);
            targetFruit=SelectAttackTarget();
            targetZ=targetFruit.body.position.z;
            move=SlashCampaign.Sword[(int)style];
            cutsLeft=move.Count;
            patternX=Mathf.Clamp(targetFruit.body.worldCenterOfMass.x-Origin.x,-1.85f,1.85f);
            if(style==CutStyle.Parallel) patternX=Mathf.Clamp(patternX,-1.1f,1.1f);
            float minTilt=Mathf.Clamp(angleRange.x,22,62);
            patternAngle=Roll(angleRoll,minTilt,Mathf.Clamp(angleRange.y,minTilt,62));
            if(Training) patternAngle=36;
            wave++;
        }

        readonly BladePath[] volley=new BladePath[3];
        readonly Transform[] marks=new Transform[3];

        void HideMarks()
        {
            foreach(var mark in marks) if(mark) mark.gameObject.SetActive(false);
        }

        void PreviewVolley()
        {
            float gradient=Mathf.Tan(bank*Mathf.Deg2Rad);
            for(int i=0;i<move.Blades;i++)
            {
                var path=volley[i];
                float x=(path.X-.4f*path.Slope)/(1-gradient*path.Slope);
                var mark=marks[i];
                mark.localPosition=new Vector3(x,x*gradient+.025f,player.body.position.z+.78f);
                mark.localRotation=Quaternion.AngleAxis(bank,Vector3.forward);
                mark.localScale=new Vector3(.09f+.035f*Mathf.Sin(18*strokeTime),.012f,3.2f);
            }
        }

        void Telegraph()
        {
            int cut=move.Count-cutsLeft;
            tilt=direction*patternAngle;
            windup=cut==0 ? move.Charge*Mathf.Lerp(1.12f,.87f,phase) :
                ComboWindup;
            aim=patternX;
            if(style==CutStyle.Chain && cut>0 && HasTarget) aim=targetFruit.body.worldCenterOfMass.x-Origin.x;
            if(style==CutStyle.Parallel) aim+=(cut-1)*1.18f;
            if(style==CutStyle.Fan)
            {
                tilt=direction*(29+cut*9);
                aim=Mathf.Clamp(patternX,-.68f,.68f)+direction*(1.38f-.36f*cut);
            }
            if(style==CutStyle.Barrage)
            {
                float side=patternX>0?1:-1;
                aim=side*(1.9f-.95f*cut);
                tilt=direction*(cut%2==0?46:33);
            }
            // 折返锁定开招位置，合门从外向内，残影末刀重新瞄准后留出反应时间。
            if(style==CutStyle.Return)
            {
                aim=Mathf.Clamp(patternX,-.85f,.85f)+direction*(cut==1?1.32f:.98f);
                tilt=direction*(cut==1?48:31);
            }
            if(style==CutStyle.Gate)
            {
                aim=direction*(cut<2?1.8f:.66f);
                tilt=direction*(cut<2?28:39);
            }
            if(style==CutStyle.Echo)
            {
                aim=cut==2 && HasTarget?targetFruit.body.worldCenterOfMass.x-Origin.x:patternX;
                tilt=direction*(cut==2?47:32);
                if(cut==2) windup=.46f*CooldownScale;
            }
            aim=Mathf.Clamp(aim,-2.29f,2.29f);
            if(move.Blades>1)
            {
                for(int i=0;i<move.Blades;i++)
                {
                    volley[i]=BladePath.Plan(style,i,laneWidth,patternX,direction);
                    if(!marks[i]) marks[i]=Shape(world,Vector3.zero,Vector3.one,move.Color,false,true);
                    marks[i].GetComponent<Renderer>().sharedMaterial=StagePaint(move.Color,true);
                    marks[i].gameObject.SetActive(true);
                }
                tilt=-Mathf.Atan(volley[0].Slope)*Mathf.Rad2Deg;
            }
            cue.text=move.Name+(move.Blades>1?"   ×"+move.Blades:"")+(move.Count>1?"   "+(cut+1)+" / "+move.Count:"");
            cue.color=Hex(move.Color);
        }

        void PrepareBoss()
        {
            if(!offhand)
            {
                offhand=Node("Second sword",ninja,new Vector3(-1,.59f,-1.14f));
                Shape(offhand,Vector3.zero,new Vector3(.16f,1.1f,.16f),0x801C2C);
                Shape(offhand,new Vector3(0,.5f,0),new Vector3(.67f,.12f,.38f),0xFFC551);
                secondEdge=Shape(offhand,new Vector3(0,1.87f,0),new Vector3(.16f,2.65f,.12f),0xFFCC91,false,true);
            }
            offhand.gameObject.SetActive(Level.Boss);
            Pose(Guard,-28,0);
        }
    }
}
