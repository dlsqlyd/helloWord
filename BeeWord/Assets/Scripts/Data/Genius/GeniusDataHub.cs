using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using UnityEngine;

namespace Slot.Data
{
    public class GeniusDataHub : BaseData
    {

        /// <summary>
        /// key：天赋类型    value：已使用天赋点数
        /// </summary>
        private Dictionary<int, int> geniusData = new();
        private Dictionary<int, int> copyGeniusData = new();
        private Dictionary<int, bool> changedGenius = new();
        private bool copyDataIsDirty = false;
        private int UsedCopyNum = 0;
        public Dictionary<int, int> GeniusData => geniusData;

        //protected override void InitData()
        //{
        //    base.InitData();
        //}

        //protected override void ClearData() 
        //{
        //    geniusData.Clear();
        //    copyGeniusData.Clear();
        //    copyDataIsDirty = false;
        //    changedGenius.Clear();
        //}

        public void ClearCopyData() 
        {
            copyGeniusData.Clear();
            copyDataIsDirty = true;
        }

        public Dictionary<int, int> GetCopyData() 
        {
            return copyGeniusData;
        }

        public override void HandleSync(RspSync syncData)
        {
            base.HandleSync(syncData);
           /* SyncGeniusData(syncData.TalentAttrMgr);*/
        }

        public override void AfterSync()
        { 
            CheckRedPoint();
        }

        private void SyncGeniusData(TalentAttrMgr talentMgr)
        {
            geniusData.Clear();
            foreach (var pair in talentMgr.Talents)
            {
                geniusData.Add(pair.Key, pair.Value);
            }
        }

        public bool IsChangeGeniusData(int CfgId)
        {
            if (changedGenius.ContainsKey(CfgId))
                return true;
            return false;
        }

        public void RemoveChangeGeniusData(int CfgId)
        {
            changedGenius.Remove(CfgId);
        }

        public int GetTotalGeniusNum()
        {
            var levelCfg = ConfigCenter.PlayerLevelCfgColl.GetDataById(DataCenter.RoleData.RoleLv);
            if(levelCfg == null)
                return 0;
            return 0;/*levelCfg.RewardSum;*/
        }


        private void CheckRedPoint()
        {
            int total = GetTotalGeniusNum();
            if (total <= 0)
            {
                return;
            }
            int num = 0;
            foreach (var pair in geniusData)
            {
                num += pair.Value;
            }
        }


        public int GetGeniusCopyNum(int CfgId)
        {
            if (copyGeniusData.TryGetValue(CfgId, out int num))
            {
                return num;
            }
            return 0;
        }


        public int GetUsedGeniusNumInCopy()
        {
            if (copyDataIsDirty)
            {
                int num = 0;
                foreach (var pair in copyGeniusData)
                {
                    num += pair.Value;
                }
                UsedCopyNum = num;
                copyDataIsDirty = false;
            }
            return UsedCopyNum;
        }
        
        public void CopyGeniusDataToUI()
        {
            copyGeniusData.Clear();
            foreach (var pair in geniusData)
            {
                copyGeniusData.Add(pair.Key, pair.Value);
            }
            copyDataIsDirty = true;
        }

        public void AddGeniusDataToCopy(int cfgId, int addNum)
        {
            if (copyGeniusData.ContainsKey(cfgId))
            {
                copyGeniusData[cfgId] += addNum;
            }
            else
            {
                copyGeniusData.Add(cfgId, addNum);
            }
            copyDataIsDirty = true;
        }

        public void SetGeniusDataToCopy(int cfgId, int setNum)
        {
            if (copyGeniusData.ContainsKey(cfgId))
            {
                copyGeniusData[cfgId] = setNum;
            }
            else
            {
                copyGeniusData.Add(cfgId, setNum);
            }
            copyDataIsDirty = true;
        }


        //protected override void InitEventListener()
        //{
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTalentAttrSetting, HandleRspTalentAttrSetting);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTalentAttrSetting, HandleRspTalentAttrSetting);
        //}

        private void HandleRspTalentAttrSetting(IMessage message)
        {
            var data = message as RspTalentAttrSetting;
            if (data.Status != 0)
            {
                return;
            }
            changedGenius.Clear();
            foreach (var pair in data.Talents)
            {
                if (!geniusData.ContainsKey(pair.Key))
                {
                    changedGenius.Add(pair.Key, true);
                }
                else
                {
                    if (geniusData[pair.Key] !=  pair.Value)
                        changedGenius.Add(pair.Key, true);
                }
            }

            geniusData.Clear();
            foreach (var pair in data.Talents)
            {
                geniusData.Add(pair.Key, pair.Value);
            }
            DataCenter.RoleData.SendSyncCampDigest();
            CheckRedPoint();
            DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
        }
    }
}