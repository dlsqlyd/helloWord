using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        SlashMode mode;
        bool royale=>mode==SlashMode.Royale;
        bool daily=>mode==SlashMode.Daily;
        bool endless=>mode==SlashMode.Endless;
        bool story=>mode==SlashMode.Story;
        int CourseIndex=>daily?course.Level:levelIndex;
        DailyCourse course;
        System.Random angleRoll,dropRoll,aiRoll,attackRoll,targetRoll;
        const string SurvivalKey="SlashFruit.Endless.Deciseconds";
        const string DailyKey="SlashFruit.Daily.";
        float elapsed;
        int tier=>SlashChallenges.Tier(elapsed);
        int bossPhase,introWave;
        int lastTier;
        TextMeshProUGUI modeLabel;
        Transform finishStripe,crest;
        GameObject retire;
        readonly Image[] tabs=new Image[4];

        float RunProgress=>royale?ArenaPhase:endless?Mathf.Clamp01(elapsed/180f):
            Mathf.Clamp01(player.body.position.z/Finish);

        void ModeButtons()
        {
            string[] names={"闯关","大逃杀","无尽","每日"};
            for(int i=0;i<names.Length;i++)
            {
                int index=i;
                tabs[i]=ActionButton(menu,names[i],.143f+.238f*i,.899f,.22f,0xFFCD72,()=>
                {
                    mode=(SlashMode)index;
                    RefreshRoster();
                }).GetComponent<Image>();
            }
        }

        void RefreshModeMenu()
        {
            if(daily) course=new DailyCourse(System.DateTime.Now);
            for(int i=0;i<tabs.Length;i++)
                tabs[i].color=Hex(i==(int)mode?0xFFCD72:0x839CB6);
            previousStage.SetActive(story);
            followingStage.SetActive(story);
            stageLabel.rectTransform.anchorMin=new Vector2(story?.22f:.035f,.039f);
            stageLabel.rectTransform.anchorMax=new Vector2(story?.78f:.965f,.093f);
            if(daily)
                menuHint.text=course.Label+"  指定 "+Types[course.Fruit].Name+"   /   今日免费试用";
            if(endless) menuHint.text="每 30 秒升级刀阵，尽可能久地存活";
        }

        int DailyBest=>PlayerPrefs.GetInt(DailyKey+"Day",-1)==course.Day?
            PlayerPrefs.GetInt(DailyKey+"Best",0):0;

        string DailyDescription()
        {
            return Level.Name+"   /   "+Types[course.Fruit].Name+"   /   "+
                (DailyBest>0?"今日最佳 "+(DailyBest/10f).ToString("0.0")+"%":"今日尚未通关");
        }

        void StartChallenge()
        {
            elapsed=0;
            bossPhase=0;
            style=CutStyle.Diagonal;
            lastTier=1;
            int seed=daily?course.Day:Random.Range(1,100000000);
            angleRoll=new System.Random(seed);
            dropRoll=new System.Random(seed+1);
            aiRoll=new System.Random(seed+2);
            attackRoll=new System.Random(seed+3);
            targetRoll=new System.Random(seed+4);
            introWave=SlashChallenges.IntroWave(CourseIndex,endless,royale,attackRoll);
            finishStripe.gameObject.SetActive(!endless && !royale);
            retire.SetActive(endless);
            modeLabel.text="";
            if(endless)
            {
                tipLabel.text="每 30 秒升级刀阵   /   结束可保存成绩";
                cue.text="无尽生存";
            }
            if(daily) cue.text="每日挑战 · "+Level.Name;
        }

        static float Roll(System.Random stream,float min,float max)=>
            Mathf.Lerp(min,max,(float)stream.NextDouble());

        void TickChallenge(float dt)
        {
            elapsed+=dt;
            if(endless)
            {
                if(tier!=lastTier)
                {
                    lastTier=tier;
                    dropTime=Mathf.Min(dropTime,1.25f);
                    ShowSkill(player,"刀阵升级 · 第 "+tier+" 阶");
                }
            }
        }

        readonly Transform[] crests=new Transform[4];
        int BossVariant=>CourseIndex==19?1:CourseIndex==24?2:CourseIndex==29?3:0;

        void SelectCrest()
        {
            for(int i=0;i<crests.Length;i++)
                crests[i].gameObject.SetActive(i==BossVariant);
            crest.localScale=Vector3.one;
            crest.gameObject.SetActive(Level.Boss);
        }

        void BossStage()
        {
            int next=SlashChallenges.Phase(phase);
            if(next==bossPhase) return;
            bossPhase=next;
            wait=.72f*CooldownScale;
            cue.text=next==1?"双刀出鞘":next==2?"变招 · 连环刀阵":"终式 · 疾风乱舞";
            int variant=BossVariant;
            if(variant!=0)
            {
                string signature=variant==1?"碧风回旋":variant==2?"紫电合门":"赤月残影";
                cue.text=(next==1?"起式":next==2?"变招":"终式")+" · "+signature;
            }
            cue.color=Hex(variant==1?0x4DFFE1:variant==2?0xC2ABFF:variant==3?0xFF8FA0:0xFFCD6D);
            crest.localScale=Vector3.one*(.76f+.16f*next);
        }

        void BuildCrest()
        {
            crest=Node("Boss crown",ninja,new Vector3(0,2.57f,-.89f));
            for(int i=0;i<crests.Length;i++)
                crests[i]=Node("Crest "+i,crest,Vector3.zero);
            for(int side=-1;side<=1;side+=2)
            {
                Shape(crests[0],new Vector3(.41f*side,.28f,0),new Vector3(.16f,1.1f,.13f),
                    0xFFD342,false,true).localEulerAngles=new Vector3(0,0,-side*52f);
                for(int j=0;j<3;j++)
                    Shape(crests[1],new Vector3((.39f+j*.11f)*side,.52f-.17f*j,0),
                        new Vector3(.14f,1.08f-.13f*j,.14f),j==1?0x129F9D:0x4DFFE1,true,true)
                        .localEulerAngles=new Vector3(0,0,-side*(40+18*j));
                Shape(crests[2],new Vector3(.56f*side,.45f,0),new Vector3(.19f,.9f,.14f),
                    0xB68BFF,false,true).localEulerAngles=new Vector3(0,0,-side*13);
                Shape(crests[2],new Vector3(.31f*side,.12f,0),new Vector3(.16f,.69f,.14f),
                    0x8261E0,false,true).localEulerAngles=new Vector3(0,0,-side*67);
            }
            Shape(crests[2],new Vector3(0,.46f,-.08f),new Vector3(.4f,.4f,.14f),
                0xE1C8FF,false,true).localEulerAngles=new Vector3(0,0,45);
            Shape(crests[3],new Vector3(0,.51f,0),new Vector3(1.18f,1.18f,.13f),0xFF355B,true,true);
            Shape(crests[3],new Vector3(.09f,.69f,-.1f),new Vector3(.94f,.94f,.12f),0x23182D,true,true);
            crest.gameObject.SetActive(false);
        }

        void SpecialResult(bool won)
        {
            nextButton.SetActive(false);
            if(endless)
            {
                int value=Mathf.FloorToInt(elapsed*10);
                int best=PlayerPrefs.GetInt(SurvivalKey,0);
                if(value>best) PlayerPrefs.SetInt(SurvivalKey,value);
                verdict.text=value>best?"无尽新纪录":"生存结束";
                award.text=(value/10f).ToString("0.0")+" 秒  ·  第 "+tier+" 阶";
                score.text="最佳 "+(Mathf.Max(value,best)/10f).ToString("0.0")+" 秒   闪避 "+grazes+" 次";
            }
            else
            {
                int value=Mathf.RoundToInt(player.Ratio*1000);
                if(won && value>DailyBest)
                {
                    PlayerPrefs.SetInt(DailyKey+"Day",course.Day);
                    PlayerPrefs.SetInt(DailyKey+"Best",value);
                }
                verdict.text=won?"每日挑战成功":"每日挑战失败";
                award.text=course.Label+"  "+Types[player.kind].Name+"   剩余 "+(value/10f).ToString("0.0")+"%";
                score.text=DailyDescription();
            }
            PlayerPrefs.Save();
        }
    }
}
