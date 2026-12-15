using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class MainBossFailUI : MainBossFailUIBase
	{
        public override bool FullScreen => false;

        private bool isWin;
        private FunctionType functionType;

        public override void Init()
        {
            base.Init();
        }
        
        public override void Refresh()
        {
            isWin = (bool)uiParams[0];
            functionType = (FunctionType)uiParams[1];
            e_equipBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter8);
            e_skillBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter9);
            e_darkMatterBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter10);
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter7);
            GameUtils.SetLanImage(this,e_titleImg, "defeat_img_title");
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
            BattleController.Instance.GotoMainBattle(functionType, isWin);
        }

        protected override void OnEquipBtn()
        {
            base.OnEquipBtn();
            BattleController.Instance.GotoMainBattle(FunctionType.None);
        }

        protected override void OnDarkMatterBtn()
        {
         /*   base.OnDarkMatterBtn();
            BattleController.Instance.GotoMainBattle(FunctionType.Partner);*/

        }

        protected override void OnSkillBtn()
        {
          /*  base.OnSkillBtn();
            BattleController.Instance.GotoMainBattle(FunctionType.Totem);*/
        }
    }
}
