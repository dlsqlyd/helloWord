#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections.Generic;
using BGame.Battle;
using DG.Tweening;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro; 

namespace Slot.Game
{
    public class MainUISkillCellBase : BaseCell
    {
        public Image e_iconImg; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img
        public GameObject e_lockGo; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img/e_lock_go
        public Image e_cdImg; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img/e_cd_img
        public TextMeshProUGUI e_cdTxt; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img/e_cd_img/e_cd_txt
        public Image e_commonCdImg; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img/e_common_cd_img
        public Image e_rechargeImg; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img/e_recharge_img
        public GameObject e_costGo; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img/e_cost_go
        public TextMeshProUGUI e_costTxt; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img/e_cost_go/e_cost_txt
        public GameObject e_timesGo; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img/e_times_go
        public TextMeshProUGUI e_timesTxt; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll/Viewport/Content/e_skill_cell/e_icon_img/e_times_go/e_times_txt
        public GameObject e_skillLockGo;
        public virtual void Init()
        {
        }
        public virtual void Refresh()
        {
        }

    }


    public class MainUISkillCell : MainUISkillCellBase
	{
		public GameObject effectGo;
		public GameObject effect2Go;
		public GameObject skillQualityEffectGo;
		public TextMeshProUGUI e_skillLvText;
		public Image bg;
		private SkillCfg cfg;
		private List<int> showEffectSkillTypeL = new List<int>() { 4, 5, 6, 7 };
		private EntityBase heroEntity => BattleDataManager.Instance.GetWorld().HeroEntity;
		private LifeComponent _lifeComponent; 
		private void Awake()
		{
			GameEvent.BattleContainer.AddListener(BattleEventType.SkillRefreshAll ,Refresh);
		}

		private void OnDestroy()
		{
			GameEvent.BattleContainer.RemoveListener(BattleEventType.SkillRefreshAll ,Refresh);
			
		}

		public void SetSkillBG()
		{
			// SkillInfo skillInfo = DataCenter.SkillData.GetSkillInfo(cfg.Skill);
			// if(skillInfo != null)
			// 	baseUI.SetImageSprite(bg, GameConst.ImageCommonPath, $"common_frame_skill_{skillInfo.Qlt}");
			// else
			// 	baseUI.SetImageSprite(bg, GameConst.ImageCommonPath, $"common_frame_skill_{0}");
			// if(skillInfo != null)
			// 	skillQualityEffectGo.SetActive(skillInfo.Qlt >= 6);
		}

		
		public override void Init()
		{
			base.Init();
			var btn = transform.GetComponent<UIClickEvent>();
			btn.AddClickListener(() =>
			{
				if (cfg == null)
					return;
				// bool isUnlock = DataCenter.SkillData.IsSkillUnLock(cfg.Skill);
				// if(!isUnlock)
				// {
				// 	GameUtils.ShowToast(ConfigCenter.GetGlobalString("ConfTips37"));
				// 	return;
				// }
				// if(!BattleUtils.IsLifeBody(heroEntity))
				// {
				// 	GameUtils.ShowToast(ConfigCenter.GetGlobalString("ConfRuinBoss50"));
				// 	return;
				// } 
				// var world = BattleDataManager.Instance.GetWorld();
				// //游戏重置中
				// if(world == null && !world.IsStart)
				// 	return;
				// SkillUtils.DoAttackSkill(world.EntityList,heroEntity,realCfg);
				GameEvent.BattleContainer.TriggerEvent(BattleEventType.SkillRefreshAll);
			});
			btn.AddLongClickListener(() =>
			{
				//OnSkillLockGo();
			},.6f);
			_lifeComponent = heroEntity.LifeComponent;
		}

		public override void Refresh()
		{
			base.Refresh();
			RELog.Log("SkillRefresh");
			// int skillGroupId = DataCenter.SkillData.RoleSKillGroupIds[dataIndex];
			// int skillLv = DataCenter.SkillData.GetSkillLv(skillGroupId,1);
			// cfg = DataCenter.SkillData.GetSkillCfg(skillGroupId,skillLv);
			// int skillId = cfg.Id; 
			// bool isLock = DataCenter.SkillData.IsSkillUnLock(skillGroupId);
			// e_skillLvText.text = "Lv."+ DataCenter.SkillData.GetEquiptLv(skillGroupId);
			// e_skillLvText.gameObject.SetActive(isLock);
			// e_skillLockGo.SetActive(!isLock);
			// cfg = ConfigCenter.SkillCfgColl.GetDataById(skillId);
			// baseUI.SetImageSprite(e_iconImg,GameConst.IconSkillPath,cfg.SkillIcon);
			// e_costGo.SetActive(cfg.EnergyCost > 0);
			// SetCost();
			// if(BattleUtils.IsLifeBody(heroEntity))
			// {
			// 	//CD
			// 	skillId = DataCenter.SkillData.GetRealSkill(skillGroupId);
			// 	SkillData skillData = SkillUtils.GetMainSkillData(heroEntity, skillId);
			// 	if(skillData != null)
			// 	{
			// 		e_timesTxt.text = skillData.NowNum.ToString();
			// 		SetCD(skillData);
			// 	}
			// } 
			// SkillCfg realCfg = DataCenter.SkillData.GetRealSkillCfg(cfg.Skill);
			// if(realCfg == null)
			// 	realCfg = cfg;
			// e_timesGo.SetActive(realCfg.SkillUseNum > 1);
			// SetSkillAutoEffect(null);
			// SetSkillBG();
		}

		// private void OnSkillLockGo()
		// {
		// 	int skillGroupId = DataCenter.SkillData.RoleSKillGroupIds[dataIndex];
		// 	SkillController.Instance.OpenTipsUI(transform as RectTransform, skillGroupId, TipsAlignType.TopCenter);
		// }

		private void Update()
		{
			if (cfg == null)
			{
				return;
			}
			SetCost();
			SetLockGo();
		}

		void SetCost()
		{			
		}

		void SetLockGo()
		{
		} 

		void CheckCommonCd(int commonCd,float skillCd)
		{
			// SkillInfo skillInfo = DataCenter.SkillData.GetSkillInfo(cfg.Skill);
			// bool hasCommonCd = skillCd < commonCd && commonCd > 0;
			// e_commonCdImg.gameObject.SetActive(hasCommonCd && skillInfo != null);
			// if (hasCommonCd && skillInfo != null)
			// {
			// 	DOTween.Kill(e_commonCdImg);
			// 	e_commonCdImg.fillAmount = commonCd / (float)cfg.CommonCd;
			// 	e_commonCdImg.DOFillAmount(0, commonCd / 1000f)
			// 		.OnComplete(() => e_commonCdImg.gameObject.SetActive(false));
			// }
		}

		void SetRecharge(float skillCd)
		{
			//这边刷新可能比战斗数据刷新的慢，加一点延时 防止误差
			skillCd = skillCd > 0 ? skillCd + 50 : skillCd;
			DOTween.Kill(e_rechargeImg);
			e_cdImg.gameObject.SetActive(false);
			e_rechargeImg.gameObject.SetActive(skillCd > 0);
			e_rechargeImg.fillAmount = (cfg.SkillCd[0] - skillCd) / cfg.SkillCd[0];
			var tw = e_rechargeImg.DOFillAmount(1, skillCd / 1000f);
            tw.OnComplete(() =>
			{
				RETime.Instance.AddDelayOneFrame(Refresh);
			});
			tw.SetEase(Ease.Linear);
		}

 

	}
}

#endif  // [disabled]
