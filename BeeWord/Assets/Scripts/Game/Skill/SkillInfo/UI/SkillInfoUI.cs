using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
using SP.Base;

namespace Slot.Game
{
	public class SkillInfoUI : SkillInfoUIBase
	{
		public RectTransform ContentRtf;
        public UIEffect MainAttrEff;
        public UIEffect MainAttr2Eff;
        public UIEffect MainLevelEff;
        private SkillEntity curSkillEntity;
		private List<SkillEntity> skillEntitys;
		private int curIndex;
		private bool isView;
		private bool isMax;
		private bool isNotShowUpgrade;
        private List<SkillCfg> skillCfgs;
		private bool isUpgrade;
		private Action CloseCallback;
		private int curSkillUnLockLevel;
		private bool playDescEffect;

        public override void Init()
        {
            base.Init();
            skillCfgs = new List<SkillCfg>();
            e_serachBtn.gameObject.SetActive(false); // 不显示下一级按钮
        }

        public override void Refresh()
		{
			curSkillEntity = (SkillEntity)uiParams[0];
			skillEntitys = (List<SkillEntity>)uiParams[1];
			CloseCallback = (Action)uiParams[2];
            isView = (bool)uiParams[3];
			isUpgrade = false;
            isMax = uiParams.Length > 3 && (bool)uiParams[4];
            isNotShowUpgrade = uiParams.Length > 4 && (bool)uiParams[5];
            e_headImg.gameObject.SetActive(curSkillEntity.skillGrowCfg.HeroId > 0);
			e_bottomGo.SetActive(!isView);
            RefreshLan();
			RefreshContent(curSkillEntity);
			if (skillEntitys != null && skillEntitys.Count != 0)
			{
				for (int i = 0; i < skillEntitys.Count; i++)
				{
					if (curSkillEntity.SkillGrowId == skillEntitys[i].SkillGrowId)
					{
						curIndex = i;
						break;
					}
				}
			}
			e_leftBtn.gameObject.SetActive(skillEntitys != null && skillEntitys.Count != 0);
			e_rightBtn.gameObject.SetActive(skillEntitys != null && skillEntitys.Count != 0);

            MainAttrEff.gameObject.SetActive(false);
            MainAttr2Eff.gameObject.SetActive(false);
            MainLevelEff.gameObject.SetActive(false);
        }
        
        public override void OnClose()
        {
	        CloseCallback?.Invoke();
        }


		private void RefreshLan()
		{
			e_roleAttrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText14);
			e_skillEffTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText15);
			e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText16);
			e_lockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText17);
		}

		public override void InitEventListener()
		{
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillLvUp, HandleSkillLvUp);
		}

		public override void RemoveEventListener()
		{
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillLvUp, HandleSkillLvUp);
		}


        private void HandleSkillLvUp(IMessage message)
        {
            RspSkillLvUp data = message as RspSkillLvUp;
            if (data.Status != 0)
            {
               return;
            }
			isUpgrade = true;
            MainAttrEff.gameObject.SetActive(true);
            MainAttr2Eff.gameObject.SetActive(true);
            MainLevelEff.gameObject.SetActive(true);
            MainAttrEff?.Play();
			MainAttr2Eff?.Play();
            MainLevelEff?.Play();
            RefreshContent(curSkillEntity);
        }

		private void RefreshContent(SkillEntity skillEntity)
		{
			int lv = isMax ? skillEntity.skillGrowCfg.AttributeLvCost.Count : skillEntity.GetSkillLv();
			SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillEntity.skillGrowCfg.Skill1, lv);
			SetImageSprite(e_qualityBgImg, GameConst.ImageCommonQualityPath, string.Format("skill_quality_{0}", skillEntity.skillGrowCfg.Qlt));
			SetImageSprite(e_typeBgImg, GameConst.ImageSkillPath, string.Format("skill_type_{0}", skillEntity.skillGrowCfg.Group));
			SetImageSprite(e_iconImg, GameConst.IconSkillPath, cfg.SkillIcon);
			SetImageSprite(e_qualityInfobgImg, GameConst.ImageEquipPath, string.Format("equip_infobg{0}", skillEntity.skillGrowCfg.Qlt));
            e_nameTxt.text = GameUtils.GetQualityColorTxt(skillEntity.SkillName, skillEntity.skillGrowCfg.Qlt);
			RefreshBtnAndProgress(skillEntity);
            RefreshSkillEffects();
			isUpgrade = false;

			LayoutRebuilder.ForceRebuildLayoutImmediate(ContentRtf);
        }

		// 刷新技能效果
		private void RefreshSkillEffects()
		{
			//if (isUpgrade)
			//{
			//	e_scroll.RefreshAll();
   //             return;
			//}

			skillCfgs.Clear();
			//e_scroll.ClearCacheData();
			//int locateIdx = GetScrollLocateIdx(out float offset);
			//         e_scroll.RefillCells(skillCfgs.Count, locateIdx, offset);

			int lastUnLockLevel = curSkillUnLockLevel;
            int curSkillLevel = curSkillEntity.SkillLv;
            var unLocks = curSkillEntity.skillGrowCfg.SkillUnlock;
			int maxIndex = unLocks.Count - 1;
            int unLockLevelIdx = unLocks.FindLastIndex(lv => curSkillLevel >= lv); // 已经解锁的等级索引
            int lockLevelIdx = unLockLevelIdx + 1; // 下一个解锁等级索引

            if (unLockLevelIdx > maxIndex) unLockLevelIdx = maxIndex;
            if (lockLevelIdx > maxIndex) lockLevelIdx = maxIndex;

            curSkillUnLockLevel = unLockLevelIdx + 1;
			playDescEffect = isUpgrade && curSkillUnLockLevel > lastUnLockLevel;

            if (unLockLevelIdx >= 0)
			{
				int level = unLockLevelIdx + 1;
                var unLockCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill1, level);
                skillCfgs.Add(unLockCfg);
            }

            if (lockLevelIdx <= maxIndex && lockLevelIdx > unLockLevelIdx)
			{
				int level = lockLevelIdx + 1;
                var lockCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(curSkillEntity.skillGrowCfg.Skill1, level);
                skillCfgs.Add(lockCfg);
            }

            e_scroll.RefillCells(skillCfgs.Count);
        }

		private int GetScrollLocateIdx(out float offset)
		{
			offset = 0;
            int nowSkillLevel = curSkillEntity.SkillLv;
			int idx = 0;
			int skillCount = skillCfgs.Count;

            for (int i = 0; i < skillCount; i++)
			{
                idx = i;
                int skillLevel = skillCfgs[i].SkillLevel;
				if (skillLevel > nowSkillLevel)
				{
					break;
				}
            }

            int forceShowNum = 3; // 第一页和最后一页数据需要全部展示出来
			int finalIdx = skillCount - forceShowNum;
			if (idx <= forceShowNum)
			{
                idx = 0;
            }
			else if (idx >= finalIdx)
			{
                idx = finalIdx;
            }
			else
			{
                idx -= forceShowNum;
                offset = 10f;
            }
            if (idx < 0) idx = 0;
            return idx;
		}

		private void RefreshBtnAndProgress(SkillEntity skillEntity)
		{
			int lv = isMax ? skillEntity.skillGrowCfg.AttributeLvCost.Count : skillEntity.GetSkillLv();
			e_levelTxt.text = string.Format("Lv.{0}", lv);

			bool isUnlock = skillEntity.IsUnlock();
			e_levelTxt.gameObject.SetActive(isUnlock || isView);

            // attr1
            int attrId = skillEntity.skillGrowCfg.Attribute;
			e_roleAttrNameTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId).AttribName;
			var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
			SetImageSprite(e_attrIconImg, GameConst.IconAttributePath, attrCfg.Icon);
			int attrLv = lv;
			if (attrLv >= skillEntity.skillGrowCfg.AttributeNum.Count)
				attrLv = skillEntity.skillGrowCfg.AttributeNum.Count - 1;
			e_roleAttrValueTxt.text = "+" + skillEntity.skillGrowCfg.AttributeNum[attrLv];

            // attr2
            attrId = skillEntity.skillGrowCfg.Attribute2;
            e_roleAttr2NameTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId).AttribName;
            attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            SetImageSprite(e_attr2IconImg, GameConst.IconAttributePath, attrCfg.Icon);
            attrLv = lv;
            if (attrLv >= skillEntity.skillGrowCfg.AttributeNum2.Count)
                attrLv = skillEntity.skillGrowCfg.AttributeNum2.Count - 1;
            e_roleAttr2ValueTxt.text = "+" + skillEntity.skillGrowCfg.AttributeNum2[attrLv];


            e_progressValueTxt.text = string.Format("{0}/{1}", skillEntity.Num, skillEntity.GetUpgradeCost());
			e_progressValueImg.fillAmount = skillEntity.Num * 1f / skillEntity.GetUpgradeCost();
			//e_serachBtn.gameObject.SetActive(!skillEntity.IsMaxLevel());

            IsUnlock();
            e_progressBgGo.SetActive(false);
            e_fullUpgradeTxt.gameObject.SetActive(false);
            if (!isUnlock) return;
			bool skillIsMax = skillEntity.IsMaxLevel();
			e_upgradeBtn.gameObject.SetActive(!skillIsMax);
            e_fullUpgradeTxt.gameObject.SetActive(skillIsMax);
            if (skillIsMax)
			{
				//e_serachBtn.gameObject.SetActive(false);
				e_progressBgGo.SetActive(false);
				e_fullUpgradeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText18);
			}
			else
			{
                //e_serachBtn.gameObject.SetActive(true);
                e_progressBgGo.SetActive(true);
				e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText16);
			}
			GameUtils.SetGrey(e_upgradeBtn.GetComponent<Image>(), curSkillEntity.Num < curSkillEntity.GetUpgradeCost() || skillEntity.IsMaxLevel());
			if (skillEntity.IsMaxLevel() || curSkillEntity.Num < curSkillEntity.GetUpgradeCost())
			{
				e_upgradeBtn.enabled = false;
			}
			else
			{
				e_upgradeBtn.enabled = true;
			}
		}
		
		private void IsUnlock()
		{
			if (curSkillEntity.IsUnlock() || curSkillEntity.Num >= curSkillEntity.GetUpgradeCost())
			{
				e_lockTxt.gameObject.SetActive(false);	
				//e_serachBtn.gameObject.SetActive(true);
				e_progressValueImg.transform.parent.gameObject.SetActive(true);
				e_upgradeBtn.gameObject.SetActive(true);
			}
			else
			{
				e_lockTxt.gameObject.SetActive(true);
				//e_serachBtn.gameObject.SetActive(false);
				e_progressValueImg.transform.parent.gameObject.SetActive(false);
				e_upgradeBtn.gameObject.SetActive(false);
			}

			if (isNotShowUpgrade)
			{
				e_lockTxt.gameObject.SetActive(false);
				//e_serachBtn.gameObject.SetActive(false);
				e_progressValueImg.transform.parent.gameObject.SetActive(false);
				e_upgradeBtn.gameObject.SetActive(false);
			}
		}

        protected override void OnScrollInit(BaseCell baseCell)
        {
			var cell = baseCell as SkillInfoUICell;
			cell.SetParentUI(this);
			cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as SkillInfoUICell;
			var cfg = skillCfgs[idx];
			int skillIdx = cfg.SkillLevel - 1;
			int skillEntityLevel = curSkillEntity.skillGrowCfg.SkillUnlock[skillIdx];
            cell.Refresh(cfg, curSkillUnLockLevel, skillEntityLevel, playDescEffect);
        }

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		protected override void OnLeftBtn()
		{
			if (skillEntitys == null)
				return;
			curIndex--;
			if (curIndex < 0)
			{
				curIndex = skillEntitys.Count - 1;
			}
			curSkillEntity = skillEntitys[curIndex];
			RefreshContent(curSkillEntity);
		}
		
		protected override void OnRightBtn()
		{
			if (skillEntitys == null)
				return;
			curIndex++;
			if (curIndex > skillEntitys.Count - 1)
			{
				curIndex = 0;
			}
			curSkillEntity = skillEntitys[curIndex];
			RefreshContent(curSkillEntity);
		}
		
		protected override void OnUpgradeBtn()
		{
			if (curSkillEntity.IsMaxLevel())
				return;
			if ( curSkillEntity.Num < curSkillEntity.GetUpgradeCost())
			{
				GameUtils.ShowToast(GlobalLanguageId.ConfSkillText40);
				return;
			}

			SkillController.Instance.SendSkillLvUp(curSkillEntity.SkillGrowId);
		}
		
		protected override void OnSerachBtn()
		{
			//if (curSkillEntity.IsMaxLevel())
			//	return;
			//SkillController.Instance.OpenSkillPreviewInfoUI(curSkillEntity);

		}
	
	}
}
