using System.Collections.Generic;
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using UnityEngine.Serialization;

namespace Slot.Game
{
	public enum SubShopTabType
	{
		GroceryShop,
		//BossShop,
        GuildShop,
        ArenaShop,
    }
	
	public class ShopGroupObj : ShopGroupObjBase
	{
		public ShopNormalObj shopGroceryObj;
		public ShopBossObj shopBossObj;
		public ShopGuildObj shopGuildObj;
		
		private List<UIClickEvent> tabBtns;
		private List<UIObject> uiObjs;

		private SubShopTabType curTab;

		public override void Init()
		{
			base.Init();
			tabBtns = new List<UIClickEvent>();
			tabBtns.Add(e_normalBtn);
            tabBtns.Add(e_guildBtn);
             //tabBtns.Add(e_bossBtn);
            uiObjs = new List<UIObject>();
			uiObjs.Add(shopGroceryObj);
			uiObjs.Add(shopGuildObj);
			 //uiObjs.Add(shopBossObj);
			for (int i = 0; i < uiObjs.Count; i++)
			{
				var shopObj = uiObjs[i];
				shopObj.SetBaseUI(baseUI);
				shopObj.Init();
				shopObj.InitState();
			}
        }
		
		public override void OnClose()
		{
			for (int i = 0; i < uiObjs.Count; i++)
			{
				var obj = uiObjs[i];
				obj.SetObjActive(false);
			}
		}

		public override void Refresh()
		{
			base.Refresh();
			RefreshTexts();
		}
		
		public override void RefreshContent()
		{
			ChangeTab();
		}
		
		private void ChangeTab()
		{
			RefreshTabs();
			RefreshShopShowState();
		}
		
		private void RefreshTexts()
		{
			// e_normalBtnNormalTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShop6);
   //          e_normalBtnLightTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShop6);
   //          e_bossBtnNormalTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShop7);
   //          e_bossBtnLightTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShop7);
   //          e_guildBtnNormalTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS3);
   //          e_guildBtnLightTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS3);
        }
		
		private void RefreshTabs()
		{
            for (int i = 0; i < tabBtns.Count; i++)
			{
				var tab = tabBtns[i];
				var normalNode = tab.transform.GetChild(0);
                var selectNode = tab.transform.GetChild(1);
                bool bCur = (int)curTab == i;
                normalNode.gameObject.SetActive(!bCur);
				selectNode.gameObject.SetActive(bCur);
                uiObjs[i].SetObjActive(bCur);
			}
			bool guildOpen = GameUtils.CheckModuleIsOpen((int)FunctionType.Guild, false);

			e_bossBtn.gameObject.SetActive(false); // FunctionOpenController.Instance.IsUnlock(FunctionType.BossBattle, false)
		}

		private void RefreshShopShowState()
		{
			shopGroceryObj.gameObject.SetActive(curTab == SubShopTabType.GroceryShop);
			//shopBossObj.gameObject.SetActive(curTab == SubShopTabType.BossShop);
			shopGuildObj.gameObject.SetActive(curTab == SubShopTabType.GuildShop);

        }

		public void SetTabType(int typ)
		{
			curTab = (SubShopTabType)typ;

			if (curTab == SubShopTabType.GuildShop)
			{
                bool guildOpen = GameUtils.CheckModuleIsOpen((int)FunctionType.Guild, false);
				if (guildOpen)
				{
					e_guildBtn.gameObject.SetActive(true);
				}
                else
                {
                    e_guildBtn.gameObject.SetActive(false);
					curTab = SubShopTabType.GroceryShop;
                }
            }
		}

		protected override void OnNormalBtn()
		{
			if (curTab == SubShopTabType.GroceryShop) return;
			curTab = SubShopTabType.GroceryShop;
			ChangeTab();
		}

		protected override void OnBossBtn()
		{
			//if (curTab == SubShopTabType.BossShop) return;
			//curTab = SubShopTabType.BossShop;
			//ChangeTab();
		}

        protected override void OnGuildBtn()
        {
            if (curTab == SubShopTabType.GuildShop) return;
			// �жϹ����Ƿ����
			if (!GameUtils.CheckModuleIsOpen((int)FunctionType.Guild, true))
			{
				return;
			}

            curTab = SubShopTabType.GuildShop;
            ChangeTab();
        }

    }
}
