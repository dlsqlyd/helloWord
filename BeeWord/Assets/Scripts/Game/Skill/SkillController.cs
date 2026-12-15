using System;
using System.Collections.Generic;
using Slot.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using SP.Framework;
using UnityEngine;
using BGame.Battle;
using UnityEngine.Scripting;
using BGame.Battle;
using SP.Base;


namespace Slot.Game
{
    public class SkillController : BaseController<SkillController>
    {
        private const string SkillMainUIPath = "prefabs/ui/skill/skill_main_ui.prefab";
        private const string SkillInfoUIPath = "prefabs/ui/skill/skill_info_ui.prefab";
        private const string SkillSummonResultUIPath = "prefabs/ui/skill/skill_summon_result_ui.prefab";
        private const string SkillPreviewInfoUIPath = "prefabs/ui/skill/skill_preview_info_ui.prefab";
        private const string SkillRelationUIPath = "prefabs/ui/skill/skill_relation_ui.prefab";
        private const string CommonnSkillDetialUIPath = "prefabs/ui/common/common_skill_tips_ui.prefab";
        private const string SkillSummonInfoUIPath = "prefabs/ui/skill/skill_summon_info_ui.prefab";

        [Preserve]
        public SkillController() { }
     
        public void OpenSkillMainUI(BottomPageTag pageTag = BottomPageTag.SkillMain)
        {
            ManagerCenter.UiMgr.OpenUI<SkillMainUI>(SkillMainUIPath,pageTag);
        }

         public void OpenSkillInfoUI(SkillEntity skillEntity, List<SkillEntity> list, Action closeCallback = null, bool isView = false, bool isMax = false, bool isNotShowUpgrade = false)
        {
            ManagerCenter.UiMgr.OpenUI<SkillInfoUI>(SkillInfoUIPath, skillEntity, list, closeCallback, isView, isMax, isNotShowUpgrade);
        }

         public void OpenSkillSummonResultUI(MapField<int, global::Qd.Proto.SkillPer> skills)
        {
            ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiHeroDraw);
            ManagerCenter.UiMgr.OpenUI<SkillSummonResultUI>(SkillSummonResultUIPath, skills);
        }

         public void OpenSkillPreviewInfoUI(SkillEntity skillEntity)
        {
            ManagerCenter.UiMgr.OpenUI<SkillPreviewInfoUI>(SkillPreviewInfoUIPath, skillEntity);
        }

        public void OpenSkillRelationUI()
        {
            ManagerCenter.UiMgr.OpenUI<SkillRelationUI>(SkillRelationUIPath);
        }

          public void OpenCommonSkillTipsUI(RectTransform rt, string title, string des, TipsAlignType tipsAlignType = TipsAlignType.TopLeft)
        {
            ManagerCenter.UiMgr.OpenUI<CommonSkillTipsUI>(CommonnSkillDetialUIPath,rt, tipsAlignType, title, des);
        }
          
        public void OpenSkillSummonInfoUI()
        {
            // ManagerCenter.UiMgr.OpenUI<SkillRelationUI>(SkillRelationUIPath);
            ManagerCenter.UiMgr.OpenUI<SkillSummonInfoUI>(SkillSummonInfoUIPath);
        }

        /// <summary>
        /// 同步整体数据
        /// </summary> 
        public void SendSync()
        {
            var data = new ReqSkillSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSkillSync, data);
        }

        //技能升级 
        public void SendSkillLvUp(int skillId, bool isUpgradeAll = false)
        {
            var data = new ReqSkillLvUp();
            data.Id = skillId;
            data.Typ = isUpgradeAll ? 2 : 1;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSkillLvUp, data);
        }

        public void SendSkillGaCha(SkillGaChaTyp gaChaTyp, int gaChaTimes)
        {
            var data = new ReqSkillGaCha();
            data.GaChaTyp = (int)gaChaTyp;
            data.GaChaTimes = gaChaTimes;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSkillGaCha, data);
        }

        public void SendSkillBookLvUp(int bookId, int bookLv)
        {
            var data = new ReqSkillBookLvUp();
            data.BookId = bookId;
            data.BookLv = bookLv;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSkillBookLvUp, data);
        }

        public void SendSkillGaChaLvReward(List<int> lv)
        {
            var data = new ReqSkillGaChaLvReward();
            data.Lv.Add(lv);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSkillGaChaLvReward, data);
        }


        public override void InitEventListener()
        {
            base.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillLvUp, HandleSkillLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillSync, HandleSkillSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillGaCha, HandleSkillGaCha);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillBookLvUp, HandleSkillBookLvUp); 
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillGaChaLvReward, HandleSkillGaChaLvReward); 
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossyDay);
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillLvUp, HandleSkillLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillSync, HandleSkillSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillGaCha, HandleSkillGaCha); //图腾契约升级
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillBookLvUp, HandleSkillBookLvUp); 
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillGaChaLvReward, HandleSkillGaChaLvReward); 
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossyDay);
        }

        private void HandleCrossyDay()
        {
            SendSync();
        }
        
        private void HandleSkillGaCha(IMessage message)
        {
            RspSkillGaCha data = message as RspSkillGaCha;
            if (data.Status != 0)
            {
               GameUtils.ShowServerCode(RspGameMsg.RspSkillGaCha, data.Status);
               return;
            }
            if (ManagerCenter.UiMgr.GetUI(SkillSummonResultUIPath) == null)
            {
                RETime.Instance.CreateSchedule(() =>
                {
                    OpenSkillSummonResultUI(data.Rewards.Skill);
                }, 1.65f);
            }
            else
                OpenSkillSummonResultUI(data.Rewards.Skill);
        }

        private void HandleSkillBookLvUp(IMessage message)
        {
            RspSkillBookLvUp data = message as RspSkillBookLvUp;
            if (data.Status != 0)
            {
               GameUtils.ShowServerCode(RspGameMsg.RspSkillBookLvUp, data.Status);
               return;
            }
            ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiHeroLevelup);
        }

        private void HandleSkillGaChaLvReward(IMessage message)
        {
            RspSkillGaChaLvReward data = message as RspSkillGaChaLvReward;
            if (data.Status != 0)
            {
               GameUtils.ShowServerCode(RspGameMsg.RspSkillGaChaLvReward, data.Status);
               return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }



        private void HandleSkillLvUp(IMessage message)
        {
            RspSkillLvUp data = message as RspSkillLvUp;
            if (data.Status != 0)
            {
               GameUtils.ShowServerCode(RspGameMsg.RspSkillLvUp, data.Status);
               return;
            }
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText41));
            ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiHeroLevelup);

        }

        private void HandleSkillSync(IMessage message)
        {
            RspSkillSync rsp = message as RspSkillSync;
            if (rsp?.Status != 0)
            {
                return;
            }
        }

       
    }
}