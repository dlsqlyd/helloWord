#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using BGame.Battle;
using Slot.Config;
using SP.Framework;

namespace Slot.Game
{
	public class MainBuildingObj : MainBuildingObjBase
	{
		public FunctionType functionType;

		public override void Refresh()
		{
			base.Refresh();
			var isUnlock = GameUtils.CheckModuleIsOpen(functionType, false);

			var cfg = ConfigCenter.FunctionOpenCfgColl.GetDataById((int)functionType);
			int lv = cfg.Level;
			int stage = cfg.Stage;

			if (lv >= 999)
			{
				// e_buildingTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCity);
			}
			else if (lv > 0)
			{
				// e_buildingTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon8, lv);
			}
			else if (stage > 0)
			{
				// e_buildingTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon2, GameUtils.GetChapter(cfg.Stage));
			}
			e_buildingNameTxt.text = ConfigCenter.FunctionOpenLanguageCfgColl.GetDataById((int)functionType).Name;
			e_maskGo.SetActive(!isUnlock);
			e_buildingBtn.gameObject.SetActive(isUnlock);

 #if (UNITY_WEBGL && WECHAT_MINI)
		   if (functionType == FunctionType.Shop && PayController.Instance.IsIOSExamine)
			{
				transform.gameObject.SetActive(false);
			}
#endif
		}

		protected override void OnBuildingBtn()
		{
		/*	if (!FunctionOpenController.Instance.IsUnlock(functionType))
			{
				return;
			}
			switch (functionType)
			{
				case FunctionType.Shop:
					ShopController.Instance.OpenShopMainUI();
					break;
				case FunctionType.Inventory:
					InventoryController.Instance.OpenInventoryUI();
					break;
				case FunctionType.Fossil:
					FossilController.Instance.OpenFossilMainUI();
					break;
				//case FunctionType.WorkShop:
				//	WorkShopController.Instance.OpenUI();
				//	break;
				case FunctionType.Gemstone:
					GemController.Instance.OpenGemMainUI();
					break;
				case FunctionType.Fashion:
					FashionController.Instance.OpenFashionUI();
					break;
				case FunctionType.Hunting:
					HuntingController.Instance.OpenHuntingUI();
					break;
				case FunctionType.Guild:
                    //GuildController.Instance.SendGuildSync(true);
					break;
				case FunctionType.SoulGear:
					SoulGearController.Instance.OpenSoulGearUI();
					break;
				case FunctionType.Partner:
					PetController.Instance.OpenPetMainUI();
					break;
				case FunctionType.Shadow:
                    DungeonController.Instance.OpenUI(2);
                    break;
                case FunctionType.Invasion:
                    DungeonController.Instance.OpenUI(1);
                    break;
				case FunctionType.TowerBattle:
					{
                        DungeonController.Instance.OpenUI(0);
                    }
                    break;
				case FunctionType.Arena:
                    //ArenaController.Instance.SendSyncSingleArena(true);
                    break;
                case FunctionType.TopArena:
                    ToparenaController.Instance.SendSyncTopArena(true);
                    break;
            }*/
		}
	}
}

#endif  // [disabled]
