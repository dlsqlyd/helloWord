using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        [Header("Fruit selection")]
        [SerializeField] bool previewAllFruit;
        static readonly SlashLevel Arena=new SlashLevel("水果大逃杀",75,9,0,9,.94f,.19f,
            new[]{CutStyle.Diagonal,CutStyle.Chain,CutStyle.Cross,CutStyle.Parallel,CutStyle.Draw});
        const string WinsKey="SlashFruit.Royale.Wins";
        readonly TextMeshProUGUI[] fruitLabels=new TextMeshProUGUI[Types.Length];
        readonly float[] finalistRatios=new float[Types.Length];
        TextMeshProUGUI menuHint,passiveLabel;
        GameObject previousStage,followingStage;
        Image storyTab,royaleTab;
        bool royale;
        float arenaTime,noticeUntil;
        int earnedStars;
        Fruit targetFruit;

        float ArenaPhase=>Mathf.Clamp01(arenaTime/Arena.Seconds);
        bool CanPick(int i)=>previewAllFruit || earnedStars>=SlashRoster.Traits[i].Stars;

        int TotalStars()
        {
            int stars=0;
            for(int i=0;i<SlashCampaign.Levels.Length;i++)
            {
                int best=PlayerPrefs.GetInt("SlashFruit.Best."+(i+1),0);
                stars+=PlayerPrefs.GetInt("SlashFruit.Stars."+(i+1),SlashRoster.StarsForBest(best));
            }
            return stars;
        }

        void RefreshRoster()
        {
            earnedStars=TotalStars();
            previousStage.SetActive(!royale);
            followingStage.SetActive(!royale);
            storyTab.color=Hex(royale?0x8197AE:0xFFCD72);
            royaleTab.color=Hex(royale?0x8DE6D8:0x8197AE);
            menuHint.text="累计 "+earnedStars+" ★   /   "+(royale?"10 果对决，活到最后":"按每关最高星解锁水果");
            for(int i=0;i<Types.Length;i++)
            {
                var t=SlashRoster.Traits[i];
                var label=fruitLabels[i];
                string line=CanPick(i)?t.Caption:"还需 "+(t.Stars-earnedStars)+" ★ 解锁";
                label.text=Types[i].Name+"  "+Types[i].Mass.ToString("0.##")+" kg"+
                    "\n<size=80%><color=#FFCD72>"+line+"</color></size>";
                label.alpha=CanPick(i)?1:.72f;
            }
            SelectStage(0);
        }

        void Pick(int i)
        {
            if(!CanPick(i))
            {
                var t=SlashRoster.Traits[i];
                menuHint.text=Types[i].Name+" · "+t.Caption+"   /   累计 "+t.Stars+" ★ 解锁";
                return;
            }
            StartRun(i);
        }

        void InitMode()
        {
            arenaTime=0;
            noticeUntil=0;
            passiveLabel.text=SlashRoster.Traits[player.kind].Caption;
            if(!royale) return;
            cue.text="水果大逃杀 · 10 进 1";
            tipLabel.text="躲开刀光，限时结束按果肉比例排名";
        }

        void ShowSkill(Fruit f,string message)
        {
            if(f!=player) return;
            passiveLabel.text=message;
            noticeUntil=Time.time+1;
        }

        bool GuardCut(Fruit f,FruitSolid kept,FruitSolid chip)
        {
            bool top=chip.Center.y>f.solid.Center.y+Types[f.kind].Radius.y*.32f;
            if(!SlashRoster.CanBlock(f.Skill,f.usedGuard,top,kept.Volume/f.initial,lossThreshold)) return false;
            f.usedGuard=true;
            if(f.leaves) Destroy(f.leaves.gameObject);
            ShowSkill(f,"成功格挡 · 护盾已消耗");
            if(f==player) Buzz();
            return true;
        }

        void Mobility(Fruit f,ref float lateral,ref float acceleration)
        {
            var b=f.body;
            switch(f.Skill)
            {
                case FruitSkill.Brake:
                    if(lateral*b.velocity.x<0) acceleration*=2.1f;
                    break;
                case FruitSkill.Grip:
                    if(Mathf.Abs(bank)>.05f && f.hull.bounds.min.y-b.transform.localPosition.x*Mathf.Tan(bank*Mathf.Deg2Rad)<.08f)
                        b.AddForce(deck.transform.right*(.8f*9.81f*Mathf.Sin(bank*Mathf.Deg2Rad)),ForceMode.Acceleration);
                    break;
                case FruitSkill.Slippery:
                    foreach(var other in fruits)
                    {
                        if(other==f || (other.body.position-b.position).sqrMagnitude>1.1f) continue;
                        acceleration*=1.75f; lateral*=1.24f;
                        break;
                    }
                    break;
            }
            if(f.boostUntil>Time.time) { acceleration*=1.65f; lateral*=1.32f; }
        }

        void TickArena()
        {
            arenaTime+=Time.fixedDeltaTime;
            if(fruits.Count==1) EndRun(true);
            else if(arenaTime>=Arena.Seconds) EndRun(ArenaRank()==1);
        }

        int ArenaRank()
        {
            if(player.Ratio<lossThreshold || player.body.position.y < -2f) return fruits.Count;
            int count=0;
            foreach(var f in fruits) if(f!=player) finalistRatios[count++]=f.Ratio;
            return SlashRoster.Rank(player.Ratio,finalistRatios,count);
        }

        void ArenaResult(bool won)
        {
            nextButton.SetActive(false);
            int place=ArenaRank();
            int wins=PlayerPrefs.GetInt(WinsKey,0);
            if(won)
            {
                PlayerPrefs.SetInt(WinsKey,++wins);
                PlayerPrefs.Save();
            }
            verdict.text=won?"大逃杀冠军":"第 "+place+" 名";
            award.text="存活 "+arenaTime.ToString("0.0")+" 秒   /   冠军 "+wins+" 次";
            score.text=Types[player.kind].Name+"   果肉 "+(player.Ratio*100).ToString("0.0")+"%   闪避 "+grazes;
        }
    }
}
