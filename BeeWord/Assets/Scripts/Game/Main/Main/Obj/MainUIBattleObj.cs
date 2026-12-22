#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using BGame.Battle;
using DG.Tweening;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
    public class MainUIBattleObjBase : UIObject
    {
        public TextMeshProUGUI e_titleTxt; //root/main_ui/content/e_battle_obj/e_title_txt
        public REScrollRectBase e_skillScroll; //root/main_ui/content/e_battle_obj/skill_list/e_skill_scroll
        public UIClickEvent e_drugBtn; //root/main_ui/content/e_battle_obj/bg_left/drug/e_drug_btn
        public Image e_drugSliderImg; //root/main_ui/content/e_battle_obj/bg_left/drug/e_drug_slider_img
        public TextMeshProUGUI e_drugSliderTxt; //root/main_ui/content/e_battle_obj/bg_left/drug/e_drug_slider_img/e_drug_slider_txt
        public TextMeshProUGUI e_drugTxt; //root/main_ui/content/e_battle_obj/bg_left/drug/e_drug_txt
        public UIClickEvent e_foodBtn; //root/main_ui/content/e_battle_obj/bg_left/food/e_food_btn
        public Image e_foodSliderImg; //root/main_ui/content/e_battle_obj/bg_left/food/e_food_slider_img
        public TextMeshProUGUI e_foodSliderTxt; //root/main_ui/content/e_battle_obj/bg_left/food/e_food_slider_img/e_food_slider_txt
        public TextMeshProUGUI e_foodTxt; //root/main_ui/content/e_battle_obj/bg_left/food/e_food_txt
        public UIClickEvent e_talentBtn; //root/main_ui/content/e_battle_obj/bg_right/talent/e_talent_btn
        public GameObject e_talentLockGo; //root/main_ui/content/e_battle_obj/bg_right/talent/e_talentLock_go
        public TextMeshProUGUI e_talentTxt; //root/main_ui/content/e_battle_obj/bg_right/talent/e_talent_txt
        public UIClickEvent e_skillBtn; //root/main_ui/content/e_battle_obj/bg_right/skill/e_skill_btn
        public TextMeshProUGUI e_skillTxt; //root/main_ui/content/e_battle_obj/bg_right/skill/e_skill_txt
        public override void Init()
        {
            e_drugBtn.AddClickListener(OnDrugBtn);
            e_foodBtn.AddClickListener(OnFoodBtn);
            e_talentBtn.AddClickListener(OnTalentBtn);
            e_skillBtn.AddClickListener(OnSkillBtn);
            e_skillScroll.SetOnInstantiateCellAction(OnSkillScrollInit);
            e_skillScroll.SetRefreshAction(OnSkillScrollRefresh);
        }
        protected virtual void OnDrugBtn()
        {
        }
        protected virtual void OnFoodBtn()
        {
        }
        protected virtual void OnTalentBtn()
        {
        }
        protected virtual void OnSkillBtn()
        {
        }
        protected virtual void OnSkillScrollInit(BaseCell baseCell)
        {
        }
        protected virtual void OnSkillScrollRefresh(int idx, BaseCell baseCell)
        {
        }
        public override void Refresh()
        {
        }

    }

    public class MainUIBattleObj : MainUIBattleObjBase
	{
		private SkillCfg foodCfg;
		private SkillCfg drugCfg;
		private const int drugConstId = 10095;
		private const int foodConstId = 10094;
		private EntityBase heroEntity => BattleDataManager.Instance.GetWorld().HeroEntity;

		public override void Init()
		{
			base.Init();
			drugCfg = ConfigCenter.SkillCfgColl.GetDataById(ConfigCenter.ConstCfgColl.GetDataById(drugConstId).Value);
			foodCfg = ConfigCenter.SkillCfgColl.GetDataById(ConfigCenter.ConstCfgColl.GetDataById(foodConstId).Value);;
		}

		private void OnEnable()
		{
			CheckPopSkillUpUI();
		}

		protected override void OnSkillBtn()
		{
			base.OnSkillBtn(); 
		}
		
		protected override void OnTalentBtn()
		{
			/*if (!FunctionOpenController.Instance.IsUnlock(FunctionType.TalentPassSkill))
				return;*/
		}

		public override void Refresh()
		{
			/*base.Refresh();
			SetTxt();
			e_talentLockGo.SetActive(!FunctionOpenController.Instance.IsUnlock(FunctionType.TalentPassSkill, false));*/
		}
		protected override void OnDrugBtn()
		{
			base.OnDrugBtn();
			if (e_drugSliderImg.gameObject.activeSelf)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain12));
				return;
			}
			if (!GameUtils.CheckCanUseSkill(drugCfg.Id))
			{
				return;
			}
			SkillUtils.DoAttackSkill(BattleDataManager.Instance.GetWorld().EntityList,
				heroEntity,drugCfg);
			SetDragAndFood();
		}

		protected override void OnFoodBtn()
		{
			base.OnFoodBtn();
			if (e_foodSliderImg.gameObject.activeSelf)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain12));
				return;
			}
			if (!GameUtils.CheckCanUseSkill(foodCfg.Id))
			{
				return;
			}
			SkillUtils.DoAttackSkill(BattleDataManager.Instance.GetWorld().EntityList,
				heroEntity,foodCfg);
			SetDragAndFood();
		}

		void SetDragAndFood()
		{
			// var foodSkillData = SkillUtils.GetMainSkillData(heroEntity, foodCfg.Id);
			// var drugSkillData = SkillUtils.GetMainSkillData(heroEntity, drugCfg.Id);
			// SetSkill(foodSkillData, foodCfg, e_foodSliderImg,e_foodSliderTxt);
			// SetSkill(drugSkillData, drugCfg, e_drugSliderImg,e_drugSliderTxt);
		}

		void SetSkill(SkillData skillData,SkillCfg cfg, Image cdImg,TextMeshProUGUI cdTxt)
		{
			DOTween.Kill(cdImg);
			var skillComp = heroEntity.SkillComponent;
			float cd = skillData.SkillUseCD - skillComp.World.CurTime;
			cdImg.gameObject.SetActive(cd > 0);
			if (cd > 0)
			{
				cdTxt.text = (cd / 1000).ToString();
				cdImg.fillAmount = cd / cfg.SkillCd[0];
				var tw = cdImg.DOFillAmount(0, cd / 1000f);
				tw.OnComplete(()=>cdImg.gameObject.SetActive(false));
				tw.SetEase(Ease.Linear);
				tw.OnUpdate(() =>
				{
					cd -= Time.deltaTime * 1000;
					if (cd < 1000)
						cdTxt.text = Math.Round((cd / 1000),1).ToString();
					else
						cdTxt.text = ((int)(cd / 1000)).ToString();
				});
			}
		}

		void ShowBattleUI()
		{
			SetSkillList();
			SetDragAndFood();
		}
		
		void SetSkillList()
		{
			// e_skillScroll.RefillCells(SkillDataHub.ActiveSkillSlotCount);
		}

		protected override void OnSkillScrollInit(BaseCell baseCell)
		{
			base.OnSkillScrollInit(baseCell);
			var skillCell = baseCell as MainUISkillCell;
			skillCell.Init();
		}

		protected override void OnSkillScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnSkillScrollRefresh(idx, baseCell);
			var skillCell = baseCell as MainUISkillCell;
			skillCell.Refresh();
		}

		void SetTxt()
		{
			// e_skillTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips36);
			// e_talentTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain4);
			// e_drugTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain26);
			// e_foodTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain27);
		}

		void CheckPopSkillUpUI()
		{
		}

		public override void InitEventListener()
		{
			base.InitEventListener();
			DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP,HandleRoleLvUp);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillSync,HandleSync);
			GameEvent.GeneralContainer.AddListener(GeneralType.StartBattle,ShowBattleUI);
			DataEvent.SkillContainer.AddListener(SkillEventType.SkillChange,SetSkillList);
			DataEvent.SkillContainer.AddListener(SkillEventType.GlyphChange,SetSkillList);
			
			GameEvent.BattleContainer.AddListener(BattleEventType.SkillRefreshAll ,SetDragAndFood);
		}

		public override void RemoveEventListener()
		{
			base.RemoveEventListener();
			DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP,HandleRoleLvUp);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillSync,HandleSync);
			GameEvent.GeneralContainer.RemoveListener(GeneralType.StartBattle,ShowBattleUI);
			DataEvent.SkillContainer.RemoveListener(SkillEventType.SkillChange,SetSkillList);
			DataEvent.SkillContainer.RemoveListener(SkillEventType.GlyphChange,SetSkillList);
			
			GameEvent.BattleContainer.RemoveListener(BattleEventType.SkillRefreshAll ,SetDragAndFood);

		}
		
		private void HandleRoleLvUp(int lv)
		{
			Refresh();
		}
		
		private void HandleSync(IMessage message)
		{
			CheckPopSkillUpUI();
		}
	}
}

#endif  // [disabled]
