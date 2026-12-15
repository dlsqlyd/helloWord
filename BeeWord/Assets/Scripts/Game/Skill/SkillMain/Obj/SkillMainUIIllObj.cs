using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using SP.Base;

namespace Slot.Game
{
	public class SkillMainUIIllObj : SkillMainUIIllObjBase
	{
		public List<CommonAttrItemObj> leftAttrs;
		public List<CommonAttrItemObj> righttAttrs;
		public CommonConsume2Obj item1;
		public CommonConsume2Obj item2;
		private SkillBookEntity curBookEntity;
		public GameObject mainEff;
		public GameObject subEff;
		private int timeId = 0;


		public override void Refresh()
		{
			e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText16);
			e_AllTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText21);
			e_EffTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText22);
			e_maxTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText18);
		}
		
		public override void InitEventListener()
		{
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillBookLvUp, HandleSkillBookLvUp); 
		}

		public override void RemoveEventListener()
		{
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillBookLvUp, HandleSkillBookLvUp); 
		}
		
		private void HandleSkillBookLvUp(IMessage message)
		{
			RspSkillBookLvUp data = message as RspSkillBookLvUp;
			if (data.Status != 0)
			{
				return;
			}
			GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText41));
			RefreshContent(curBookEntity);
			if (data.BookId == curBookEntity.BookId)
			{
				mainEff.SetActive(true);
				subEff.SetActive(true);
				if (timeId != 0)
				{
					RETime.Instance.UnSchedule(timeId);
					timeId = 0;
				}

				timeId = RETime.Instance.CreateSchedule(() =>
				{
					if (GameUtils.IsNull(mainEff))
						return;
					mainEff.SetActive(false);
					subEff.SetActive(false);
				}, 1.0f);
			}
		}

		
		public void RefreshContent(SkillBookEntity bookEntity)
		{
			e_redpoint_go.SetActive(false);
			curBookEntity = bookEntity;
			if (!curBookEntity.IsUnLock())
				e_TypeName.text = curBookEntity.GetBookName();
			else
				e_TypeName.text = curBookEntity.GetBookName() + string.Format(" Lv.{0}", curBookEntity.GetBookLv());
			baseUI.SetImageSprite(e_TypeIcon, GameConst.ImageSkillPath, string.Format("skill_type_{0}", bookEntity.BookId));
			baseUI.SetImageSprite(e_bgImg, GameConst.ImageSkillPath, string.Format("skill_illustrate_{0}", bookEntity.BookId));
			ColorUtility.TryParseHtmlString(curBookEntity.GetBookNameColor(), out var color);
			e_TypeName.color = color;
			if (curBookEntity.IsMaxLv())
			{
				RefreshMaxContent(curBookEntity);
				return;
			}
			e_maxTxt.gameObject.SetActive(false);
			e_upgradeBtn.transform.parent.gameObject.SetActive(true);
			for (int i = 0; i < bookEntity.skillContractCfg.AttributeId.Count; i++)
			{
				int attrId = bookEntity.skillContractCfg.AttributeId[i];
				int attrValue = 0;
				int nextattrValue = 0;
				if (!bookEntity.IsUnLock())
				{
					attrValue = 0;
					nextattrValue = bookEntity.skillContractCfg.AttributeValue[i][bookEntity.GetBookLv() - 1];
				}
				else
				{
					attrValue = bookEntity.skillContractCfg.AttributeValue[i][bookEntity.GetBookLv()-1];
					nextattrValue = bookEntity.skillContractCfg.AttributeValue[i][bookEntity.GetBookLv()];
				}
				leftAttrs[i].Refresh(attrId, attrValue, false);
				righttAttrs[i].Refresh(attrId, nextattrValue, false);
			}

			if (!bookEntity.IsUnLock())
			{
				e_AttrValueLeftTxt.text = "0%";
				e_AttrValueRightTxt.text = (bookEntity.skillContractCfg.SkillValue[bookEntity.GetBookLv() - 1] / 1000f) + "%";
				Consume consume1 = bookEntity.skillContractCfg.ConsumeNum[bookEntity.GetBookLv() - 1][0];
				item1.Refresh(consume1.Id, consume1.Count);
				Consume consume2 = bookEntity.skillContractCfg.ConsumeNum[bookEntity.GetBookLv() - 1][1];
				item2.Refresh(consume2.Id, consume2.Count);
			}
			else
			{
				e_AttrValueLeftTxt.text = ((bookEntity.skillContractCfg.SkillValue[bookEntity.GetBookLv() - 1]) / 1000f) + "%";
				e_AttrValueRightTxt.text = (bookEntity.skillContractCfg.SkillValue[bookEntity.GetBookLv()] / 1000f) + "%";;
				Consume consume1 = bookEntity.skillContractCfg.ConsumeNum[bookEntity.GetBookLv()][0];
				item1.Refresh(consume1.Id, consume1.Count);
				Consume consume2 = bookEntity.skillContractCfg.ConsumeNum[bookEntity.GetBookLv()][1];
				item2.Refresh(consume2.Id, consume2.Count);
			}
			int totalLv = DataCenter.SkillData.GetBookSkillLvs(bookEntity.BookId);
			int bookLv = curBookEntity.IsUnLock() ? curBookEntity.GetBookLv() : curBookEntity.GetBookLv() - 1;
			int needLv = bookEntity.skillContractCfg.Schedule[bookLv];
			string showColor = "#84fa73";
			if (totalLv < needLv)
				showColor = GameConst.Red1Color;
			
			e_UpgradeTitleTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText23),
				curBookEntity.GetBookName(), needLv, $"<color={showColor}>{totalLv}</color>", needLv);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_All_rtf);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_Eff_rtf);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_Title_rtf);
			e_redpoint_go.SetActive( DataCenter.SkillData.IsBookPoint(bookEntity.BookId));
		}

		public void RefreshMaxContent(SkillBookEntity bookEntity)
		{
			e_all_arrow_go.SetActive(false);
			e_eff_arrow_go.SetActive(false);
			e_eff_temp_go.SetActive(false);
			e_maxTxt.gameObject.SetActive(true);
			e_upgradeBtn.transform.parent.gameObject.SetActive(false);
			for (int i = 0; i < bookEntity.skillContractCfg.AttributeId.Count; i++)
			{
				int attrId = bookEntity.skillContractCfg.AttributeId[i];
				int attrValue = bookEntity.skillContractCfg.AttributeValue[i][bookEntity.GetBookLv() - 1];
				leftAttrs[i].Refresh(attrId, attrValue, false);
				righttAttrs[i].gameObject.SetActive(false);
			}
			e_AttrValueRightTxt.gameObject.SetActive(false);
			HorizontalLayoutGroup group = e_All_rtf.GetComponent<HorizontalLayoutGroup>();
			group.spacing = 66;
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_All_rtf);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_Eff_rtf);
		}

		protected override void OnUpgradeBtn()
		{
			int totalLv = DataCenter.SkillData.GetBookSkillLvs(curBookEntity.BookId);
			int bookLv = curBookEntity.IsUnLock() ? curBookEntity.GetBookLv() : curBookEntity.GetBookLv() - 1;
			int needLv = curBookEntity.skillContractCfg.Schedule[bookLv];
			if (totalLv < needLv)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText43));
				return;
			}
			Consume consume1 = curBookEntity.skillContractCfg.ConsumeNum[bookLv][0];
			if (consume1.Count > DataCenter.BagData.GetItemNum(consume1.Id))
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText40));
				return;
			}
			Consume consume2 = curBookEntity.skillContractCfg.ConsumeNum[bookLv][1];
			if (consume2.Count > DataCenter.BagData.GetItemNum(consume2.Id))
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText40));
				return;
			}
			SkillController.Instance.SendSkillBookLvUp(curBookEntity.BookId, curBookEntity.IsUnLock() ? curBookEntity.GetBookLv() + 1 : 1);
		}
		
	
	}
}
