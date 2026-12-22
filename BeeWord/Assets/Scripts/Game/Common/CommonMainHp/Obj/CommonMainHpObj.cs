#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using DG.Tweening;
using System.Collections.Generic;
using Slot.Battle;
using Slot.Config;
using Slot.Data;
using SP.Base;
using Google.Protobuf;
using Qd.Proto;
using System.Linq;

namespace Slot.Game
{
	public class CommonMainHpObj : CommonMainHpObjBase
	{
        public BuffIconObj buffIconObj;
        private EntityWorld world;
        private EntityBase entity;
        private LifeComponent lifeComp;
        private Dictionary<int, BuffIconObj> buffIconObjs = new Dictionary<int, BuffIconObj>();
        private float delayTime = 0.5f;
        private float tweenDuration = 0.3f;

        public override void Init()
        {
            base.Init();
            buffIconObj.gameObject.SetActive(false);
        }

        public void Refresh(bool showUpgradeBtn = true)
        {
            e_upgradeBtn.gameObject.SetActive(showUpgradeBtn);
            e_upgradeGreyBtn.gameObject.SetActive(!showUpgradeBtn);
            // e_upgradeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPromote1);
            // e_upgradeGreyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPromote1);
            e_mpTopImg.fillAmount = 1;
            e_hpTopImg.fillAmount = 1;
        }

        public void UpdateInfo(EntityWorld world)
        {
            this.world = world;
            if (entity == null)
            {
                entity = BattleDataManager.Instance.GetWorld().HeroEntity;
                return;
            }

            if (lifeComp == null)
            {
                lifeComp = entity.LifeComponent;
                return;
            }

            RefreshHp();
            RefreshMp();
            RefreshExp();
            RefreshPower();
            RefreshBuffs();
        }

        private void RefreshBuffs()
        {
            int buffEndId = 0;
            foreach (var buffId in buffIconObjs.Keys)
            {
                var buffIcon = buffIconObjs[buffId];
                buffIcon.SetProgress(world.CurTime);
                if (buffIcon.IsFInish())
                {
                    buffEndId = buffId;
                    GameObject.Destroy(buffIcon.gameObject);
                    break;
                }
            }
            buffIconObjs.Remove(buffEndId);
        }


        private void RefreshHp()
        {
            if(!BattleUtils.IsLifeBodyEx(entity))
                return;
            long curHp = lifeComp.LifeHP;
            long totalHp = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);//lifeComp.LifeMaxHP;
            var r = (double)curHp / totalHp;
            e_hpTopImg.fillAmount = (float)r;

            // 第二段血条变化
            DOVirtual.DelayedCall(delayTime, () =>
            {
                e_hpBottomImg.DOFillAmount((float)r, tweenDuration);
            });
        }

        private void RefreshMp()
        {
        }

        private void RefreshPower()
        {
            // 刷新战力
            long power = DataCenter.RoleData.Power;
            e_fightTxt.text = GameUtils.Num2Str(power);
        }

        private void RefreshExp()
        { 
            int lv = DataCenter.RoleData.RoleLv;
            e_lvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, lv);
            long allExp = DataCenter.BagData.GetItemNum(ItemConst.PlayerAdvanceExp);
            var nextPlayLv = ConfigCenter.PlayerLevelCfgColl.GetDataById(lv + 1);
            if (nextPlayLv == null)
            {
                e_expProgressImg.fillAmount = 1;
                // e_expTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerLevel3);
            }
            else
            {
                e_expProgressImg.fillAmount = allExp / ((float)nextPlayLv.Allitem);
                e_expTxt.text = $"{allExp}/{nextPlayLv.Allitem}";
            }
        }

        private void AddBuffIcon(int buffId, long endTime, int addBuffNum)
        {
            if (!buffIconObjs.TryGetValue(buffId, out var buffObj))
            {
                buffObj = GameObject.Instantiate(buffIconObj, e_buffLayoutNodeRtf, false);
                buffObj.gameObject.SetActive(true);
                buffObj.SetBaseUI(this.baseUI);
                buffIconObjs.Add(buffId, buffObj);
            }
            buffObj.SetData(buffId, addBuffNum, endTime);
        }

        private void RemoveBuffIcon(int buffId)
        {
            if (buffIconObjs.TryGetValue(buffId, out var buffObj))
            {
                buffObj.buffInex -= 1;
                if (buffObj.buffInex <= 0)
                {
                    GameObject.Destroy(buffObj.gameObject);
                    buffIconObjs.Remove(buffId);
                }
            }
        }

        protected override void OnAttrBtn()
        {
            RoleInfoController.Instance.OpenPlayerAttrDetailUI(); // 打开属性详情
        }

        protected override void OnUpgradeBtn()
        {
            // 升级按钮
            TitleController.Instance.OpenTitleMainUI();
        }

        public void OnDisable()
        {
            e_hpTopImg.fillAmount = 1;
            e_mpTopImg.fillAmount = 1;
        } 

        public override void InitEventListener()
        {
            GameEvent.BattleContainer.AddListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd);
            GameEvent.BattleContainer.AddListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove);

            DataEvent.SkillContainer.AddListener(SkillEventType.GlyphChange, HandleGlyphChange);
            DataEvent.BattleContainer.AddListener(BattleHubEventType.SyncCollecAttr, RefreshPower);
            DataEvent.SkillContainer.AddListener(SkillEventType.SkillChange, HandleOnSkillChange);
            GameEvent.BattleContainer.AddListener(BattleEventType.CreateHero, RefreshPower);

            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, OnPlayerUP); 

            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            GameEvent.BattleContainer.AddListener(BattleEventType.BeginGame, BeginGame);
            GameEvent.GeneralContainer.AddListener<bool>(GeneralType.ResetBattle, ResetGame); 
            GameEvent.BattleContainer.AddListener(BattleEventType.InitLogicGame, InitLogicGame);
            GameEvent.GeneralContainer.AddListener(GeneralType.StartResetBattle, HandleStartResetBattle);
        }

        public override void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd);
            GameEvent.BattleContainer.RemoveListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove);

            DataEvent.SkillContainer.RemoveListener(SkillEventType.GlyphChange, HandleGlyphChange);
            DataEvent.BattleContainer.RemoveListener(BattleHubEventType.SyncCollecAttr, RefreshPower);
            DataEvent.SkillContainer.RemoveListener(SkillEventType.SkillChange, HandleOnSkillChange);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.CreateHero, RefreshPower);

            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, OnPlayerUP); 

            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.BeginGame, BeginGame);
            GameEvent.GeneralContainer.RemoveListener<bool>(GeneralType.ResetBattle, ResetGame); 
            GameEvent.BattleContainer.RemoveListener(BattleEventType.InitLogicGame, InitLogicGame);
            GameEvent.GeneralContainer.RemoveListener(GeneralType.StartResetBattle, HandleStartResetBattle);
        }

        private void HandleStartResetBattle()
        {
            RemoveAllBuffIcon();
        }

        private void ResetGame(bool isReset)
        {
            BeginGame(); 
        }

        public void BeginGame()
        {
            entity = null;
            lifeComp = null;
        }

        private void InitLogicGame()
        {
            RemoveAllBuffIcon();
        }

        private void RemoveAllBuffIcon()
        {
            //移除所有buff
            int []buffIds = buffIconObjs.Keys.ToArray();
            foreach (var buffId in buffIds)
            {
                if (buffIconObjs.TryGetValue(buffId, out BuffIconObj buffObj))
                {
                    GameObject.Destroy(buffObj.gameObject);
                    buffIconObjs.Remove(buffId);
                }
            }
            buffIconObjs.Clear();
        }

        public void OnRefreshExp()
		{
			int lv = DataCenter.RoleData.RoleLv;
			e_lvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, lv);
			long allExp = DataCenter.BagData.GetItemNum(ItemConst.PlayerAdvanceExp);
			var nextPlayLv = ConfigCenter.PlayerLevelCfgColl.GetDataById(lv + 1);
			if (nextPlayLv == null)
			{
				e_expProgressImg.fillAmount = 1;
				// e_expTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerLevel3);
			}
			else
			{
				e_expProgressImg.fillAmount = allExp / ((float)nextPlayLv.Allitem);
				e_expTxt.text = $"{allExp}/{nextPlayLv.Allitem}";
			}
		}

        private void OnBuffAdd(BuffIconData iconData)
        {
            entity = BattleDataManager.Instance.GetWorld().HeroEntity;
            int entityId = iconData.EntityId;
            if (entityId != entity.ID) 
                return;
            int cfgId = iconData.CfgId;
            long endTime = iconData.EndTime;
            SkillStatusCfg statusCfg = ConfigCenter.SkillStatusCfgColl.GetDataById(cfgId);
            if (statusCfg == null || string.IsNullOrEmpty(statusCfg.Icon))
                return;
            AddBuffIcon(cfgId, endTime, iconData.AddNum);
        }

        private void OnBuffRemove(int entityId, int cfgId)
        {
            entity = BattleDataManager.Instance.GetWorld().HeroEntity;
            if (entity == null) 
                return;
            if (entityId != entity.ID) 
                return;
            RemoveBuffIcon(cfgId);
        }

        void OnPlayerUP(int lv)
        {
            RefreshExp();
        }  

        private void HandleSyncCampDigest(IMessage message)
        {
            var data = message as RspSyncCampDigest;
            if (data.Status != 0) return;
            RefreshPower();
        }

        private void HandleGlyphChange()
        {
            RefreshPower();
        }

        private void HandleOnSkillChange()
        {
            RefreshPower();
        }

    }
}

#endif  // [disabled]
