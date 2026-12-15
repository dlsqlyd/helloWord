using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using System.Collections.Generic;
using SP.Base;

namespace Slot.Game
{
	public class FossilSummonResultUI : FossilSummonResultUIBase
	{
        public override bool FullScreen => false;
        public FossilSummonResultObj SummonOneResultObj;
        public List<FossilSummonResultObj> SummonTenResultObjs;
        public CommonRes1Obj SummonOneResObj;
        public CommonRes1Obj SummonTenResObj;
        private FossilDataHub dataHub => DataCenter.FossilData;
        private List<int> summonCfgIds;
        private int summonType;

        private int dailyFreeNum;
        private int maxFreeNum;
        public override void Init()
        {
            base.Init();
            SummonOneResObj.SetBaseUI(this);
            SummonTenResObj.SetBaseUI(this);
            SummonOneResObj.Init();
            SummonTenResObj.Init();

            SummonOneResultObj.SetBaseUI(this);
            SummonOneResultObj.Init();
            for (int i = 0; i < SummonTenResultObjs.Count; i++)
            {
                var obj = SummonTenResultObjs[i];
                obj.SetBaseUI(this);
                obj.Init();
            }
        }

        public override void Refresh()
        {
            summonType = (int)uiParams[0];
            summonCfgIds = (List<int>)uiParams[1];
            SummonOneResObj.SetData(ItemConst.FossilSummonID, 1, this);
            SummonTenResObj.SetData(ItemConst.FossilSummonID, 10, this);
            RefreshPanel();
        }

        private void RefreshPanel()
        {
            RefreshInfo();
            RefreshRewards();
        }

        private void RefreshInfo()
        {
            // e_summon1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil19);
            // e_summon10Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil20);
            int dailyRemainTime = dataHub.GetDailyRemainTime();
            // e_resultSummonTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil21, dailyRemainTime, dataHub.SummonLimitTimes);

            //每日免费抽取最大次数
            maxFreeNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.fossil_summon_free_times).Value;
            dailyFreeNum = dataHub.GetDailyFreeGachaTimes();
            if (maxFreeNum - dailyFreeNum > 0)
            {
                SummonOneResObj.gameObject.SetActive(false);
                e_freeNumTxt.gameObject.SetActive(true);
                e_freeNumTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew36", maxFreeNum - dailyFreeNum, maxFreeNum);
            }
            else
            {
                SummonOneResObj.gameObject.SetActive(true);
                e_freeNumTxt.gameObject.SetActive(false);
            }
        }

        private void RefreshRewards()
        {
            int rewardsCount = summonCfgIds.Count;
            e_oneResultGo.SetActive(summonType != (int)SummonType.SummonTen);
            e_tenResultGo.SetActive(summonType == (int)SummonType.SummonTen);

            if (summonType == (int)SummonType.SummonTen)
            {
                for (int i = 0; i < SummonTenResultObjs.Count; i++)
                {
                    var obj = SummonTenResultObjs[i];
                    obj.gameObject.SetActive(false);
                }

                for (int i = 0; i < summonCfgIds.Count; i++)
                {
                    int id = summonCfgIds[i];
                    var cfg = ConfigCenter.FossilSummonCfgColl.GetDataById(id);
                    var reward = cfg.Reward[0];
                    var obj = SummonTenResultObjs[i];
                    obj.gameObject.SetActive(true);
                    obj.Refresh(reward.Id, reward.Count);
                }

                if (summonCfgIds.Count < 10)
                {
                    RELog.LogError($"化石十连抽数量不对， 当前收到的奖励数量 = {summonCfgIds.Count}");
                }
            }
            else
            {
                int cfgId = summonCfgIds[0];
                var cfg = ConfigCenter.FossilSummonCfgColl.GetDataById(cfgId);
                var reward = cfg.Reward[0];
                SummonOneResultObj.Refresh(reward.Id, reward.Count);
            }
        }

        protected override void OnSummon1Btn()
        {
            //有免费次数
            if (maxFreeNum - dailyFreeNum > 0)
            {
                FossilController.Instance.SendReqFossilGaCha((int)SummonType.SummonFree);
                return;
            }

            long ownNum = DataCenter.BagData.GetItemNum(ItemConst.FossilSummonID);
            if (ownNum < 1)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }
            summonType = (int)SummonType.SummonOne;
            FossilController.Instance.SendReqFossilGaCha((int)SummonType.SummonOne);
        }

        protected override void OnSummon10Btn()
        {
            long ownNum = DataCenter.BagData.GetItemNum(ItemConst.FossilSummonID);
            if (ownNum < 10)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }
            summonType = (int)SummonType.SummonTen;
            FossilController.Instance.SendReqFossilGaCha((int)SummonType.SummonTen);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            SummonOneResObj.InitEventListener();
            SummonTenResObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha);
        }

        public override void RemoveEventListener()
        {
            SummonOneResObj.RemoveEventListener();
            SummonTenResObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha);
        }

        private void HandleRspFossilGaCha(IMessage message)
        {
            var data = message as RspFossilGaCha;
            if (data.Status != 0) return;
            var animator = GetComponent<Animator>();

            if (animator != null)
            {
                animator.Rebind();
                animator.Play(0);
            }

            summonCfgIds.Clear();
            summonCfgIds.AddRange(data.Ids);
            RefreshPanel();
        }

    }
}
