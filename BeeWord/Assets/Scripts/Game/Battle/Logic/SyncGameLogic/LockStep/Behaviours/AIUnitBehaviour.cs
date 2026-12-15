using System;
using System.Collections.Generic;
using System.IO;
using Google.Protobuf;
using Slot.Config;
using BattleData;
using Qd.Proto;
using System.Linq;

namespace BGame.Battle
{
    /// <summary>
    /*
    //BattleAIContorl:用于测试工具（开发环境）
    //AIUnitBehaviour:生产环境使用 (只管理发表情)
    */
    /// </summary>
    public class AIUnitBehaviour : ISimulativeBehaviour
    {
        public Simulation Sim { set; get; }
        public JLong EmojiAiCdTime; //下次可以执行的时间
        public JInt IntervalTime; //间隔执行时间

        public JInt PvpEmojiRate1;
        public List<int> PvpEmojiTime1;

        public JInt PvpEmojiRate2;
        public List<int> PvpEmojiTime2;

        public JInt PvpEmojiRate3;
        public JInt PvpEmojiPer3;

        public JInt PvpEmojiRate4;
        public JInt PvpEmojiPer4;
        public JLong LastAtkCarHp;
        public JLong AtkCarMaxHp;
        public JLong LastDefCarHp;
         public JLong DefCarMaxHp;
         
         private bool waitingSendEmoji;

        public AIUnitBehaviour()
        {
            PvpEmojiRate1 = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.PvpEmojiRate11).Value;
            PvpEmojiTime1 = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.PvpEmojiTime1).ValueList;
            PvpEmojiRate2 = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.PvpEmojiRate21).Value;
            PvpEmojiTime2 = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.PvpEmojiTime2).ValueList;
            PvpEmojiRate3 = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.PvpEmojiRate31).Value;
            PvpEmojiPer3 = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.PvpEmojiTime3).Value;
            PvpEmojiRate4 = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.PvpEmojiRate41).Value;
            PvpEmojiPer4 = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.PvpEmojiTime4).Value;
        }

        public void Quit()
        {
            EmojiAiCdTime = 0;
        }

        public void Start()
        {
        }

        public void Update()
        {
// #if !SERVERMODE   
//             if (BattleDataManager.Instance.RobotId <= 0)
//                 return;
//             IntervalTime += BattleConst.FRAME_SPEED;
//             if (IntervalTime < 3000)
//                 return;
//             IntervalTime = 0;

//             JInt time = Sim.GetEntityWorld().CurTime;
//             if (!waitingSendEmoji)
//             {
//                 var rate = UnityEngine.Random.Range(0, 1000);
//                 if (rate < PvpEmojiRate2)
//                 {
//                     waitingSendEmoji = true;
//                     JInt delayTime = UnityEngine.Random.Range(PvpEmojiTime2[0], PvpEmojiTime2[1]);
//                     EmojiAiCdTime = time + delayTime;
//                     // SendRandomEmoji();
//                 }
//                 else
//                 {
//                     bool isOk = CheckAtkCarHp();
//                     if (!isOk)
//                         CheckDefCarHp();
//                 }
//             }
            
//             if (!waitingSendEmoji || EmojiAiCdTime > time)
//                 return;
//             SendRandomEmoji();
//             // JInt delayTime = UnityEngine.Random.Range(PvpEmojiTime2[0], PvpEmojiTime2[1]);
//             // EmojiAiCdTime = time + delayTime;
//             // var rate = UnityEngine.Random.Range(0, 1000);
//             // if (rate < PvpEmojiRate2)
//             // {
//             //     waitingSendEmoji = true;
//             //     JInt delayTime = UnityEngine.Random.Range(PvpEmojiTime2[0], PvpEmojiTime2[1]);
//             //     EmojiAiCdTime = time + delayTime;
//             //     // SendRandomEmoji();
//             // }
//             // else
//             // {
//             //     bool isOk = CheckAtkCarHp();
//             //     if (!isOk)
//             //         CheckDefCarHp();
//             // }
// #endif
        } 

        private bool CheckAtkCarHp()
        {
#if !SERVERMODE 
            // if (AtkCarMaxHp <= 0)
            // {
            //     AtkCarMaxHp = BattleDataManager.Instance.GetWorld().HeroEntity.AttrComponent.GetAttrByType(AttributeType.Hp);
            //     LastAtkCarHp = AtkCarMaxHp;
            // }
            // if ((LastAtkCarHp - BattleDataManager.Instance.HeroLifeComp.LifeHP) * 1.0f / AtkCarMaxHp < PvpEmojiPer4 / 1000f)
            // {
            //     return false;
            // }
            // JInt time = Sim.GetEntityWorld().CurTime;
            // LastAtkCarHp = BattleDataManager.Instance.HeroLifeComp.LifeHP;
            // time += UnityEngine.Random.Range(0, 1000);
            // if (time % 1000 < PvpEmojiRate4)
            // {
            //     // SendRandomEmoji();
            //     waitingSendEmoji = true;
            //     JInt delayTime = UnityEngine.Random.Range(PvpEmojiTime2[0], PvpEmojiTime2[1]);
            //     EmojiAiCdTime = time + delayTime;
            //     return true;
            // }
#endif
            return false;
        }

        private bool CheckDefCarHp()
        {
#if !SERVERMODE 
            // if(BattleDataManager.Instance.IsCooperaBattle() || BattleDataManager.Instance.IsPVEBattle())
            //     return false;
            // if (DefCarMaxHp <= 0)
            // {
            //     DefCarMaxHp = BattleDataManager.Instance.DefCar.AttrComponent.GetAttrByType(AttributeType.Hp);
            //     LastDefCarHp = DefCarMaxHp;
            // }
            // if ((LastDefCarHp - BattleDataManager.Instance.DefCarLifeComp.LifeHP) * 1.0f / DefCarMaxHp < PvpEmojiPer3 / 1000f)
            // {
            //     return false;
            // }
            // JInt time = Sim.GetEntityWorld().CurTime;
            // LastDefCarHp = BattleDataManager.Instance.DefCarLifeComp.LifeHP;
            // time += UnityEngine.Random.Range(0, 1000);
            // if (time % 1000 < PvpEmojiRate3)
            // {
            //     // SendRandomEmoji();
            //     waitingSendEmoji = true;
            //     JInt delayTime = UnityEngine.Random.Range(PvpEmojiTime2[0], PvpEmojiTime2[1]);
            //     EmojiAiCdTime = time + delayTime;
            //     return true;
            // }
#endif
            return false;
        }

        private void SendRandomEmoji()
        { 
        }
    }
}
