using UnityEngine;
using TMPro;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        [Header("Conveyor")]
        [SerializeField,Range(0,15)] float bankDegrees=10;
        [SerializeField,Range(1.55f,HalfWidth)] float narrowHalfWidth=1.75f;
        [SerializeField,Range(3,6)] float springSpeed=4.9f;
        [Header("Close call")]
        [SerializeField,Range(.02f,.25f)] float grazeDistance=.115f;
        [SerializeField] bool vibrate=true;

        Rigidbody deck;
        readonly Rigidbody[] rails=new Rigidbody[2];
        readonly Transform[] pads=new Transform[4];
        float laneWidth=HalfWidth,bank;
        float grazeUntil,slowUntil,priorScale,ownedScale,lastBuzz=-10;
        int grazes;
        DodgeChain chain;
        TextMeshProUGUI dodgeLabel,tipLabel;

        static Rigidbody MovingPart(Transform t)
        {
            var body=t.gameObject.AddComponent<Rigidbody>();
            body.isKinematic=true;
            body.useGravity=false;
            body.interpolation=RigidbodyInterpolation.Interpolate;
            return body;
        }

        void BuildSprings()
        {
            for(int i=0;i<pads.Length;i++)
            {
                float x=(i%2==0?-1:1)*(i<2?.82f:.6f);
                var pad=Node("Spring "+i,deck.transform,new Vector3(x,.024f,3.2f+4.1f*i));
                pads[i]=pad;
                Shape(pad,Vector3.zero,new Vector3(1.32f,.032f,1.22f),0xFF9B16,false,true);
                Shape(pad,Vector3.up*.023f,new Vector3(1.19f,.02f,1.1f),0x197073);
                for(int row=0;row<2;row++)
                    for(int sign=-1;sign<=1;sign+=2)
                        Shape(pad,new Vector3(.205f*sign,.044f,.32f*row-.19f),
                            new Vector3(.55f,.014f,.089f),0xFFF686,false,true).localEulerAngles=new Vector3(0,sign*30,0);
                pad.gameObject.SetActive(false);
            }
        }

        void PositionDeck(float progress,bool immediate)
        {
            // 每段先渐入再渐出，开局和终点恢复水平和全宽。
            float envelope=Mathf.SmoothStep(0,1,Mathf.Min(progress,1-progress)/.12f);
            bank=Level.Uses(BeltFeature.Tilt)?bankDegrees*envelope*Mathf.Sin(progress*8*Mathf.PI):0;
            float squeeze=Level.Uses(BeltFeature.Squeeze)?
                envelope*Mathf.SmoothStep(0,1,(.5f-.5f*Mathf.Cos(progress*6*Mathf.PI)) * 1.3f):0;
            laneWidth=Mathf.Lerp(HalfWidth,narrowHalfWidth,squeeze);
            if(royale)
            {
                laneWidth=Mathf.Lerp(HalfWidth,1.25f,Mathf.SmoothStep(0,1,progress));
                if(immediate) laneWidth=HalfWidth;
            }
            var rotation=Quaternion.AngleAxis(bank,Vector3.forward);
            if(immediate) deck.rotation=rotation;
            else deck.MoveRotation(rotation);
            for(int i=0;i<2;i++)
            {
                var rail=rails[i];
                Vector3 p=Origin+rotation*new Vector3((i*2-1)*(laneWidth+.09f),0,10);
                if(immediate) { rail.position=p; rail.rotation=rotation; }
                else { rail.MovePosition(p); rail.MoveRotation(rotation); }
            }
        }

        void SetupMechanics()
        {
            grazes=0;
            chain=default;
            dodgeLabel.alpha=0;
            grazeUntil=0;
            dodgeLabel.text="";
            bool spring=Level.Uses(BeltFeature.Spring);
            foreach(var pad in pads) pad.gameObject.SetActive(spring);
            tipLabel.text=Level.Features switch
            {
                BeltFeature.Spring=>"踩中黄色箭头自动弹起",
                BeltFeature.Squeeze=>"护栏正在收缩，提前留出退路",
                BeltFeature.Tilt=>"台面会倾斜，向高处移动抵消滑动",
                BeltFeature.None=>"左右拖动躲开刀光   /   保住果肉",
                _=>"留意活动护栏，利用箭头弹起躲刀"
            };
        }

        void Spring(Fruit f)
        {
            if(!Level.Uses(BeltFeature.Spring)) return;
            var b=f.body;
            Vector3 up=deck.rotation*Vector3.up;
            float speed=Vector3.Dot(b.velocity,up);
            if(speed>.45f) return;
            Vector3 local=Quaternion.Inverse(deck.rotation)*(b.position-Origin);
            for(int i=0;i<pads.Length;i++)
            {
                if((f.usedPads & (1<<i))!=0) continue;
                Vector3 delta=local-pads[i].localPosition;
                if(Mathf.Abs(delta.x)>.66f || Mathf.Abs(delta.z)>.61f) continue;
                Vector3 axis=Quaternion.Inverse(b.rotation)*up;
                float clearance=f.solid.Clearance(axis,Vector3.Dot(axis,f.solid.Center)-local.y);
                if(clearance>.13f) continue;
                f.usedPads|=1<<i;
                b.AddForce(up*(springSpeed-speed),ForceMode.VelocityChange);
                if(f==player) Buzz();
                break;
            }
        }

        void Buzz()
        {
            if(!vibrate || Time.unscaledTime-lastBuzz<.48f) return;
            lastBuzz=Time.unscaledTime;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }

        void Graze()
        {
            grazes++;
            grazeUntil=Time.unscaledTime+.68f;
            int reward=chain.Add(Time.time);
            dodgeLabel.text="极限闪避   +"+reward+"    "+chain.Count+" 连击";
            Buzz();
            if(ownedScale>0 || Time.timeScale<=0 || Time.unscaledTime<slowUntil+.36f) return;
            priorScale=Time.timeScale;
            ownedScale=priorScale*.4f;
            Time.timeScale=ownedScale;
            slowUntil=Time.unscaledTime+.19f;
        }

        void StopSlowMotion()
        {
            // 暂停、切后台时，不能覆盖外部系统已经修改的时间倍率。
            if(ownedScale>0 && Mathf.Approximately(Time.timeScale,ownedScale))
                Time.timeScale=priorScale;
            ownedScale=0;
        }

        void TickDodge()
        {
            if(ownedScale>0 && Time.unscaledTime>=slowUntil) StopSlowMotion();
            if(chain.Count>0 && Time.time>=chain.Until) chain.Break();
            float left=Mathf.Max(0,grazeUntil-Time.unscaledTime);
            dodgeLabel.alpha=Mathf.Clamp01(left*5);
            dodgeLabel.transform.localScale=Vector3.one*(1+.2f*Mathf.Clamp01((left-.49f)*6));
        }

        void OnApplicationPause(bool paused)
        {
            if(paused) StopSlowMotion();
        }
    }
}
