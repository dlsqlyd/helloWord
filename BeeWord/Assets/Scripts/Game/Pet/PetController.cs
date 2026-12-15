using System;
using System.Collections.Generic;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;
using UnityEngine.UI;

namespace Slot.Game
{
    public struct SkillDescInfoParamData
    {
        public RectTransform TargetRectTransform;
        public TipsAlignType TipsAlignType;
        public PetSkillData SkillData;
    }

    public class PetController : BaseController<PetController>
    {
        [Preserve]
        public PetController() { }
        public const string PetMainUI = "prefabs/ui/pet/pet_main_ui.prefab";
        public const string PetResetConfirmUIPath = "prefabs/ui/pet/pet_resetConfirm_ui.prefab";
        public const string PetUnlockUIPath = "prefabs/ui/pet/pet_unlock_ui.prefab"; 
        public string skillDescInfoUIPath = "prefabs/ui/pet/pet_skill_desc_ui.prefab";
        public string PetFightUIPath = "prefabs/ui/pet/pet_fight_ui.prefab";
        public string PetUpgradeUIPath = "prefabs/ui/pet/pet_upgrade_ui.prefab";
        public string PetAllBuffUIPath = "prefabs/ui/pet/pet_all_buff_ui.prefab";
        public string PetUPStarSuccessUIPath = "prefabs/ui/pet/pet_up_star_success_ui.prefab";
        public string PetBuffAttrUIPath = "prefabs/ui/pet/pet_buff_attr_ui.prefab";

        public void OpenPetMainUI(PetTagType type = PetTagType.Main)
        {
            ManagerCenter.UiMgr.OpenUI<PetMainUI>(PetMainUI, type);
        }

        public void OpenPetUnlockUI(PetEntity petEntity)
        {
            ManagerCenter.UiMgr.OpenUI<PetUnlockUI>(PetUnlockUIPath, petEntity);
        }

        public void OpenPetBuffAttrUI(int id,int lv,RectTransform rectTransform)
        {
            PetBuffAttrData petBuffAttrData = new PetBuffAttrData();
            petBuffAttrData.Id = id;
            petBuffAttrData.Lv =lv;
            petBuffAttrData.TargetRectTransform = rectTransform;
            ManagerCenter.UiMgr.OpenUI<PetBuffAttrUI>(PetBuffAttrUIPath,petBuffAttrData);
        }

        public void OpenPetUPStarSuccessUI(PetEntity petEntity)
        {
            ManagerCenter.UiMgr.OpenUI<PetUpStarSuccessUI>(PetUPStarSuccessUIPath, petEntity);
        }

        public void OpenPetAllBuffUI()
        {
            ManagerCenter.UiMgr.OpenUI<PetAllBuffUI>(PetAllBuffUIPath);
        }

        //打开养成界面
        public void OpenPetUpgradeUI(PetEntity petEntity)
        {
            ManagerCenter.UiMgr.OpenUI<PetUpgradeUI>(PetUpgradeUIPath,petEntity);
        }
        //打开上阵界面
        public void OpenPetFightUI(int slot,int petId)
        {
            ManagerCenter.UiMgr.OpenUI<PetFightUI>(PetFightUIPath,slot,petId);
        } 

        public void OpenPetResetConfirmUI(PetEntity petEntity, Action confirm = null)
        {
            ManagerCenter.UiMgr.OpenUI<PetResetConfirmUI>(PetResetConfirmUIPath, petEntity, confirm);
        } 
        
        public void OpenSkillDescInfoUI(RectTransform tarRectTransform, PetSkillData skillData, TipsAlignType tipsAlignType = TipsAlignType.LeftCenter)
        {
            SkillDescInfoParamData data = new SkillDescInfoParamData()
            {
                TargetRectTransform = tarRectTransform,
                TipsAlignType = tipsAlignType,
                SkillData = skillData,
            };
            ManagerCenter.UiMgr.OpenUI<PetSkillDescUI>(skillDescInfoUIPath, data);
        }

        /// <summary>
        /// 随从升级
        /// </summary> 
        public void SendUpLvPet(int petId, int level)
        {
            var data = new ReqUpLvPet()
            {
                PetId = petId,
                Level = level
            };
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUpLvPet, data);
        }

        /// <summary>
        /// 随从升星
        /// </summary>
        /// <param name="petId"></param>
        public void SendUpStarLvPet(int petId,int star)
        {
            var data = new ReqUpStarLvPet()
            {
                PetId = petId,
                Star = star
            };
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUpStarLvPet, data);
        }

        //携带随从
        public void SendCarryPet(int slot, int petId)
        {
            var data = new ReqCarryPet()
            {
                Slot = slot,
                PetId = petId
            };
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqCarryPet, data);
        }

        /// <summary>
        /// 移除随从
        /// </summary> 
        public void SendRemovePet(int slot)
        {
            var data = new ReqRemovePet()
            {
                Slot = slot
            };
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRemovePet, data);
        }

        /// <summary>
        /// 重置随从 
        public void SendResetPet(int petId)
        {
            var data = new ReqResetPet()
            {
                PetId = petId
            };
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqResetPet, data);
        }

        /// <summary>
        /// 召唤随从
        /// </summary> 
        public void SendGachaShop(int gachaId, int nums)
        {
            var data = new ReqGachaShop()
            {
                GachaId = gachaId,
                Nums = nums,
            };
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGachaShop, data);
        } 

        //附灵
        public void SendUpBuffLvPet(int id,int buffLv)
        {
            ReqUpBuffLvPet reqUp = new ReqUpBuffLvPet();
            reqUp.PetId = id;
            reqUp.BuffLv = buffLv;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUpBuffLvPet, reqUp);
        }

        //洗练
        public void SendWashPetTalent(int id,List<int> ids)
        {
            ReqWashPetTalent reqWashPet = new ReqWashPetTalent();
            reqWashPet.PetId = id;
            reqWashPet.SlotIds.Add(ids);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWashPetTalent, reqWashPet);
        }

        //保存还是丢弃;// 1保存 2 丢弃
        public void SendSaveWashPetTalent(int petId,List<int> slotIndexs,int type)
        {
            ReqSaveWashPetTalent reqSaveWash = new ReqSaveWashPetTalent();
            reqSaveWash.PetId = petId;
            reqSaveWash.SlotIds.Add(slotIndexs);
            reqSaveWash.Typ = type;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSaveWashPetTalent, reqSaveWash);
        }

        //属性 1上锁，2解锁
        public void SendLockPetTalent(int id,int slotIndex,int type)
        {
            ReqLockPetTalent reqLockPet = new ReqLockPetTalent();
            reqLockPet.PetId = id;
            reqLockPet.SlotIds.Add(slotIndex);
            reqLockPet.Typ = type;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLockPetTalent, reqLockPet);
        }

        //public override void InitEventListener()
        //{
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCarryPet, HandleCarryPet);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRemovePet, HandleRemovePet);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspResetPet, HandleResetPet);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop); 
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLockPetTalent, HandleLockPetTalent);

        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshPet, HandleRspRefreshPet);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGaChaPet, HandleRspGaChaPet);
        //    // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMountPet, HandleMountPet);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBookPet, HandleRspDrawBookPet);
        //}

        //public override void RemoveEventListener()
        //{
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCarryPet, HandleCarryPet);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRemovePet, HandleRemovePet);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspResetPet, HandleResetPet);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop); 
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLockPetTalent, HandleLockPetTalent);

        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshPet, HandleRspRefreshPet);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGaChaPet, HandleRspGaChaPet);
        //    // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMountPet, HandleMountPet);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBookPet, HandleRspDrawBookPet);
        //}

        private void HandleRspDrawBookPet(IMessage message)
        {
            RspDrawBookPet data = message as RspDrawBookPet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawBookPet, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleRspGaChaPet(IMessage message)
        {
            RspGaChaPet data = message as RspGaChaPet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGaChaPet, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleRspRefreshPet(IMessage message)
        {
            RspRefreshPet data = message as RspRefreshPet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRefreshPet, data.Status);
                return;
            }
        }


        private void HandleLockPetTalent(IMessage message)
        {
            var data = message as RspLockPetTalent;
            if (data.Status != 0)
            { 
                GameUtils.ShowServerCode(RspGameMsg.RspLockPetTalent, data.Status);
                return;
            } 
        }

        private void HandleUpLvPet(IMessage message)
        {
            var data = message as RspUpLvPet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspUpLvPet, data.Status);
                return;
            }
        }

        private void HandleUpLvStarPet(IMessage message)
        {
            var data = message as RspUpStarLvPet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspUpStarLvPet, data.Status);
                return;
            }
        }

        private void HandleCarryPet(IMessage message)
        {
            var data = message as RspCarryPet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspCarryPet, data.Status);
                return;
            }
            bool lifeTime = false;
            if(data.OldPetId != 0)
            {
                EntityBase entity = BattleDataManager.Instance.GetPartnerEntity(BattleDataManager.Instance.GetWorld(), data.OldPetId,CAMP_TYPE.CampAttack);
                //如果是死亡需要复活时间
                if(!BattleUtils.IsLifeBody(entity))
                    lifeTime = true;
                BattleDataManager.Instance.RemovePartner(BattleDataManager.Instance.GetWorld(), data.OldPetId);
            }
            EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
            PetEntity petEntity = DataCenter.PetData.GetPet(data.PetId);
            BattleDataManager.Instance.SummonPartner(BattleDataManager.Instance.GetWorld(), petEntity.CfgId, petEntity.Lv, petEntity.StarLv,petEntity.BuffLv, heroEntity.ID,lifeTime);
        }

        private void HandleRemovePet(IMessage message)
        {
            var data = message as RspRemovePet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRemovePet, data.Status);
                return;
            }
            BattleDataManager.Instance.RemovePartner(BattleDataManager.Instance.GetWorld(), data.PetId);
        }

        private void HandleResetPet(IMessage message)
        {
            var data = message as RspResetPet;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspResetPet, data.Status);
                return;
            }
            if (data.PetPer.IsBattle)
            {
                int id = data.PetPer.Id;
                int lv = data.PetPer.Lv;
                int star = data.PetPer.StarLv;
                int buffLv = data.PetPer.BuffLv;
                BornManager.Instance.UpGradePartner(BattleDataManager.Instance.GetWorld(), id, lv, star, buffLv);
            }
            // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartner32));
        }

        private void HandleGachaShop(IMessage message)
        {
            var data = message as RspGachaShop;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGachaShop, data.Status);
                return;
            }
        }

        public void SetStar(Transform tr,int star,BaseUI baseUI)
        { 
            string starBgPath = "follow_icon_star7";
            int startIndex = Mathf.RoundToInt(star / 5f + 0.4f);
            if(startIndex == 0)
				startIndex = 1;
            string starIconPath = $"follow_icon_star{startIndex}";
            int showNum = star % 5;
            for(int i=0;i<5;i++)
            {
                Transform starTr = tr.GetChild(i);
                Image bg = starTr.Find("bg").GetComponent<Image>();
                Image icon = starTr.Find("icon").GetComponent<Image>();
                baseUI.SetImageSprite(bg,GameConst.ImagePartnerPath,starBgPath);
                baseUI.SetImageSprite(icon,GameConst.ImagePartnerPath,starIconPath);
                icon.gameObject.SetActive((showNum > i || showNum == 0) && star > 0);
            }
        }

        //获取技能
        public Dictionary<int,int>GetPetSkill(PartnerCfg partner,int partnerLv)
        {
             Dictionary<int,int>groupSkills = new Dictionary<int, int>(); 
            for(int i=0;i<partner.SkillGroup.Count;i++)
            {
               int groupId = partner.SkillGroup[i];
               List<int> lvs = partner.PartnerSkillLv[i];
               int lv = 0;
               for(int q=0;q<lvs.Count;q++)
               {
                   int needStarLv = lvs[q];
                   if(partnerLv >= needStarLv)
                       lv += 1;
               }
               groupSkills.Add(groupId,lv);
            }
            return groupSkills;
        }

        //同步宠物id
        public void SendSyncPet(int petId)
        {
            ReqSyncPet reqSync = new ReqSyncPet();
            reqSync.PetId = petId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncPet, reqSync);
        }

        public Dictionary<int, int> GetPetAttrAdd(PetEntity petEntity)
        {
            //等级加成
            PartnerUpgradeCfg upgradeCfg = ConfigCenter.PartnerUpgradeCfgColl.GetDataById(petEntity.Lv);
            //星级加成
            PartnerStarRaiseCfg starRaiseCfg = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(petEntity.GetStarId());
            //附灵加成
            List<Slot.Config.Attribute> attributes = null;
            if (petEntity.BuffLv > 0)
            {
                int possionId = petEntity.GetPossionId();
                PartnerTranscendCfg transcendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(possionId);
                attributes = transcendCfg.Attribute;
            }
            Dictionary<int, int> attriDatas = new Dictionary<int, int>();
            List<int> attributeGive = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_give).ValueList;
            for (int i = 0; i < attributeGive.Count; i++)
            {
                int id = attributeGive[i];
                //int maxAttr = petEntity.PartnerCfg.AttriRebackAddMax[i];
                int count = petEntity.PartnerCfg.AttriRebackAdd[i] + upgradeCfg.GradeupAttri + starRaiseCfg.AttributeAdd;
                if (attributes != null)
                    count += attributes[i].Count;
                // if(count > maxAttr)
                //     count = maxAttr;
                attriDatas.Add(id, count);
            }
            return attriDatas;
        }

        //获取宠物对角色的加成
        public Dictionary<int,int> GetPetAttrAdd(int petId)
        {
            PetEntity petEntity = DataCenter.PetData.GetPet(petId);
            return GetPetAttrAdd(petEntity);
        }

        //获取所有宠物的加成
        public Dictionary<int,int> GetAllPetAttrAdd()
        {
            List<PetEntity> pets = DataCenter.PetData.GetPetList();
            Dictionary<int,int> attrAllDatas = new Dictionary<int, int>();
            foreach(PetEntity entity in pets)
            {
                if(!entity.IsUnlock())
                    continue;
                Dictionary<int,int> attrDatas = GetPetAttrAdd(entity.CfgId);
                foreach(int key in attrDatas.Keys)
                {
                    int attrVal = attrDatas[key];
                    if(!attrAllDatas.TryGetValue(key,out int val))
                        attrAllDatas.Add(key,attrVal);
                    else
                        attrAllDatas[key] = attrAllDatas[key] + attrVal;
                }
            }
            return attrAllDatas;
        }

        //刷新宠物,1 免费刷新 2 道具刷新
        public void SendReqRefreshPet(int type)
        {
            ReqRefreshPet refreshPet = new ReqRefreshPet();
            refreshPet.Typ = type;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRefreshPet, refreshPet);
        }

        //召唤宠物
        public void SendReqGaChaPet(int id,int idx)
        {
            ReqGaChaPet gaChaPet = new ReqGaChaPet();
            gaChaPet.GachaId = id;
            gaChaPet.Idx = idx;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGaChaPet, gaChaPet);
        }

        //领取随从图鉴奖励
        public void SendReqDrawBookPet(int id)
        {
            ReqDrawBookPet data = new ReqDrawBookPet();
            data.Id = id;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawBookPet, data);
        }
    }
}