using System.Collections.Generic;
using BGame.Battle;
using Qd.Proto;
using Slot.Config;
using Slot.Data; 
using SP.Framework; 

namespace Slot.Game
{
    public partial class BattleController : BaseController<BattleController>
    {
        // public PROFESSION_TYPE Profession {get;private set;}
        // public HeroCfg HeroCfgData {get;private set;}
        // public int HeroId {get;private set;}

        public long LogicFrame;                 //当前执行了多少帧
        public bool IsAutoUseSkill;                 //自动使用技能
        public float FrameLength;              // 每帧长度 
        private float totalLogicTime = 0;       // 累计逻辑帧运行的时间
        private float nextLogicTime = 0;        // 下一个逻辑帧的时间

        private int revivingTimeId;
        private float GameSpeed = 1;

        private void InitHero()
        {
            // int profes = DataCenter.RoleData.CurRole.Profession;
            // Profession = (PROFESSION_TYPE)profes; 
            // foreach(var heroCfg in ConfigCenter.HeroCfgColl.DataItems)
            // {
            //     if(heroCfg.Class == profes)
            //     {
            //         HeroCfgData = heroCfg;
            //         HeroId = heroCfg.Id;
            //         break;
            //     }
            // } 
        }


        public int GetHeroId()
        {
            return 1;
        }
        
      
    }
}