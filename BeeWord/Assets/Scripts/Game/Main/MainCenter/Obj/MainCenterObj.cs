#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using BGame.Battle;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Slot.Game
{
    public class MainCenterObj : MainCenterObjBase
    {
        public MainUIHangupBubbleObj HangUpBubbleObj;

        public override void Init()
        {
            base.Init();
            HangUpBubbleObj.SetBaseUI(baseUI);
            HangUpBubbleObj.Init();
        }

        public override void Refresh()
        {
            RefreshLanguage();
            HangUpBubbleObj.Refresh();
            MainChapterCfg cfg = DataCenter.AdventureData.GetChapterConfigs(DataCenter.AdventureData.BattleChapter)[0];
            //var itemNum = DataCenter.AdventureData.CurPower;
            //if (cfg.Cost > itemNum)
            //{
            //    e_powerCostTxt.text = string.Format("<color=" + GameConst.Red1Color + ">{0}</color>", GameUtils.Num2Str(cfg.Cost));
            //}
            //else
            //{
            //    e_powerCostTxt.text = string.Format("<color=" + GameConst.Green3Golor + ">{0}</color>", GameUtils.Num2Str(cfg.Cost));
            //}
            HangUpBubbleObj.gameObject.SetActive(true);
            e_challengeBtn.gameObject.SetActive(true);
        }

        private void RefreshLanguage()
        {
            e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText1);
        }

 




        protected override void OnChallengeBtn()
        {
            //// 开始推关 //检查体力
            //MainChapterCfg cfg = DataCenter.AdventureData.GetChapterConfig(DataCenter.AdventureData.BattleChapter)[0];
            //if (DataCenter.AdventureData.CurPower < cfg.Cost)
            //{
            //    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText62));
            //    return;
            //}
            // EntityWorld world = BattleDataManager.Instance.GetWorld();
            // if (world == null || (!world.IsStart && world.FrameCount <= 0))
            // {
            //     Debug.Log(" waiting world start!!");
            //     return;
            // }


            // 打开布阵界面
            var atkForm = AdventureController.Instance.GetAtkForm(DataCenter.RoleData.CurHeroId);
            FormationUIData uiData = new FormationUIData(FormationUIType.Adventure, ArenaFormModeType.ATK_Mode);
            uiData.SelfFormInfo = atkForm;
            ArenaController.Instance.OpenArenaFormationUI(uiData);


            //HangUpBubbleObj.gameObject.SetActive(false);
            //e_challengeBtn.gameObject.SetActive(false);
            //GameEvent.BattleContainer.TriggerEvent(BattleEventType.OpenTransDoor);
        }

        public override void InitEventListener()
        {
            HangUpBubbleObj.InitEventListener();
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemChanged);
        }

        public override void RemoveEventListener()
        {
            HangUpBubbleObj.RemoveEventListener();
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemChanged);
        }

        private void HandleItemChanged(int id)
        {
            if (id == ItemConst.BattlePowerItemId)
            {
                Refresh();
            }
        }
    }
}

#endif  // [disabled]
