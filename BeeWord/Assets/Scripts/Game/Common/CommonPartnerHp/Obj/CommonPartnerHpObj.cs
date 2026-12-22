#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
    public class CommonPartnerHpObj : CommonPartnerHpObjBase
    {
        private EntityWorld world;
        private EntityBase entity;
        private LifeComponent lifeComp;
        private PartnerData partnerData;
        private PartnerCfg partnerCfg;
        private PartnerLanguageCfg partnerLanguageCfg;
        private int partnerId;
        private bool inited = false;

        public override void Init()
        {
            base.Init();
            inited = true;
        }

        public override void Refresh()
        {
            base.Refresh();
        }

        public void Refresh(EntityWorld world, PartnerData partnerData)
        {
            this.world = world;
            this.partnerData = partnerData;

            if (!inited || partnerData == null) 
                return;
            if (partnerData.CfgId != partnerId)
            {
                partnerId = partnerData.CfgId;
                RefreshPartnerInfo();
            }
            if (entity == null)
            {
                for (int i = 0; i < world.m_entityList.Count; i++)
                {
                    EntityBase entityBase = world.m_entityList[i]; 
                    CampComponent camp = entityBase.CampComponent;
                    if (!BattleUtils.IsPartner(camp))
                        continue;
                    if (camp.CampType == partnerData.CampType && camp.CfgId == partnerData.CfgId)
                    {
                        entity = entityBase;
                        break;
                    }
                }
            }

            //等待复活
            PartnerState state = partnerData.State;
            if (state == PartnerState.Revive || state == PartnerState.Summon)
            { 
                RefreshRevive();
            }

            if (!BattleUtils.IsLifeBodyEx(entity))
            {
                return;
            }

            lifeComp = entity.LifeComponent;
            if (state == PartnerState.Battle)
            {
                long curHp = lifeComp.LifeHP;
                RefreshHp(curHp);
                SetArenaDead();
            }
            else
            {
                e_hpImg.fillAmount = 1;
                e_mpImg.fillAmount = 1;
            } 
        } 

        private void SetGreyAvatar(bool isGrey)
        {
            GameUtils.SetGrey(e_partnerHeadCimg.transform, isGrey);
        }

        private void RefreshPartnerInfo()
        {
            partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(partnerId);

            GameUtils.SetTmpTextQltColor(e_partnerNameTxt, partnerCfg.Qlt);
			e_partnerNameTxt.text = partnerLanguageCfg.Name;

            // 随从头像
            baseUI.SetCircleImageSprite(e_partnerHeadCimg, GameConst.IconItemPath, partnerCfg.HeadPartner);
        }

        private void RefreshHp(long curHp)
        {
            long totalHp = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);
            var r = (double)curHp / totalHp;
            e_hpImg.fillAmount = (float)r;
            e_hpImg.gameObject.SetActive(true);
            e_reviveImg.gameObject.SetActive(false);
        }

        private long reviveResultTime = 0;
        // 复活
        private void RefreshRevive()
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if(world == null)
                return;
            if(reviveResultTime == 0)
                reviveResultTime = partnerData.EndTime - world.CurTime;
            long remainTime = partnerData.EndTime - world.CurTime;
            if (remainTime < 0) 
                remainTime = 0;
            float r = (reviveResultTime - (float)remainTime) / reviveResultTime;
            e_reviveImg.fillAmount = r;
            e_hpImg.gameObject.SetActive(false);
            e_reviveImg.gameObject.SetActive(true);
            e_partnerNameTxt.text = string.Format( ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter5), (int)(remainTime/1000f));
        }

        private void SetArenaDead()
        {
            SetGreyAvatar(true);
            // e_partnerNameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText25);
            e_reviveImg.fillAmount = 0;
            e_hpImg.fillAmount = 0;
            e_mpImg.fillAmount = 0;
        }

        public override void InitEventListener()
        {
            GameEvent.BattleContainer.AddListener<PartnerState, int>(BattleEventType.Partner, HandlePartnerState);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSetLang, HandleRspSetLang);
        }

        public override void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener<PartnerState, int>(BattleEventType.Partner, HandlePartnerState);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSetLang, HandleRspSetLang);
        }

        private void HandlePartnerState(PartnerState state, int cfgId)
        {
            if(partnerData == null)
                return;
            if(partnerData.CfgId != cfgId)
                return;
            switch(state)
            {
                case PartnerState.Summon:
                case PartnerState.Revive:
                    SetGreyAvatar(true);
                    entity = null;
                    break;
                case PartnerState.Battle:
                    partnerId = cfgId;
                    reviveResultTime = 0;
                    RefreshPartnerInfo();
                    SetGreyAvatar(false);
                    entity = BattleDataManager.Instance.GetPartnerEntity(BattleDataManager.Instance.GetWorld(), cfgId,partnerData.CampType);
                    gameObject.SetActive(true);
                    break;
            }
        }


        private void HandleRspSetLang(IMessage msg)
        {
            var data = msg as RspSetLang;
            if (data.Status != 0) return;
            if (partnerLanguageCfg != null && partnerCfg != null && reviveResultTime == 0)
            {
                GameUtils.SetTmpTextQltColor(e_partnerNameTxt, partnerCfg.Qlt);
			    e_partnerNameTxt.text = partnerLanguageCfg.Name;
            }
        }

    }
}

#endif  // [disabled]
