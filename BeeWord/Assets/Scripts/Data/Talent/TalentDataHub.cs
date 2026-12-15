using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using UnityEngine;

namespace Slot.Data
{
    public class TalentDataHub : BaseData
    {
        public int TreeLevel { get; private set; } // 天赋树当前等级
        public TalentTreeCfg TreeCfg { get; private set; }
        public int OwnPointNum { get; private set; } // 天赋点总数量
        public bool TreeIsMaxLevel { get; private set; } // 天赋树是否最大等级

        private List<int> treeGrowthAttrCurNums; // 果树属性养成情况 对应TalentTree的treeGrowth字段
        private Dictionary<int, List<TalentPointEntity>> talentPointsDic; // 天赋点 k-角色id v-对应使用的天赋点数(TalentAttributes表 k-id v-当前点数)


        protected override void InitData()
        {
            base.InitData();
            if (treeGrowthAttrCurNums == null) treeGrowthAttrCurNums = new List<int>();
            else treeGrowthAttrCurNums.Clear();

            if (talentPointsDic == null) talentPointsDic = new Dictionary<int, List<TalentPointEntity>>();
            else talentPointsDic.Clear();

            InitTalentPointDatas();
        }

        public override void HandleSync(RspSync syncData)
        {
            base.HandleSync(syncData);
        }

        private void InitTalentPointDatas()
        {
            var cfgs = ConfigCenter.TalentAttributesCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int roleId = cfg.AttriHero;
                TalentPointEntity entity = new TalentPointEntity(cfg);
                if (talentPointsDic.ContainsKey(roleId))
                {
                    talentPointsDic[roleId].Add(entity);
                }
                else
                {
                    talentPointsDic.Add(roleId, new List<TalentPointEntity> { entity });
                }
            }
        }

        private void SetTalentData(TalentMgr data)
        {
            treeGrowthAttrCurNums.Clear();

            TreeLevel = data.TreeLv;
            var treeGrowth = data.TreeGrowth;
            for (int i = 0; i < treeGrowth.Count; i++)
            {
                treeGrowthAttrCurNums.Add(treeGrowth[i]);
            }

            var talentPoint = data.TalentPoint;
            foreach (var item in talentPointsDic)
            {
                int roleId = item.Key;
                var entities = item.Value;
                talentPoint.TryGetValue(roleId, out var points);
                var pointValues = points?.TalentPoint;
                for (int i = 0; i < entities.Count; i++)
                {
                    var entity = entities[i];
                    int cfgId = entity.CfgId;
                    if (pointValues != null && pointValues.ContainsKey(cfgId))
                    {
                        entity.SetPoint(pointValues[cfgId]);
                    }
                    else
                    {
                        entity.SetPoint(0);
                    }
                }
            }

            TreeCfg = ConfigCenter.TalentTreeCfgColl.GetDataById(TreeLevel);
            OwnPointNum = TreeCfg.PointNumSum;
            TreeIsMaxLevel = TreeLevel >= ConfigCenter.TalentTreeCfgColl.DataItems.Count;
            CheckTreeRedPoint();
            CheckTalentPointRedPoint();
        }

        // 获取天赋树属性养成次数， idx:属性对应的索引
        public int GetTreeAttrCurGrowthNum(int idx)
        {
            int count = treeGrowthAttrCurNums.Count;
            if (idx < count) return treeGrowthAttrCurNums[idx];
            return 0;
        }

        // 获取剩余天赋点数量
        public int GetRemainPointNum(int roleId)
        {
            var points = GetTalentPoints(roleId);
            int usedPoint = 0;
            for (int i = 0; i < points.Count; i++)
            {
                usedPoint += points[i].PointValue;
            }
            int remainPoint = OwnPointNum - usedPoint;
            if(remainPoint < 0) remainPoint = 0;
            return remainPoint;
        }

        public int GetUsedPointNum(int roleId)
        {
            var points = GetTalentPoints(roleId);
            int usedPoint = 0;
            for (int i = 0; i < points.Count; i++)
            {
                usedPoint += points[i].PointValue;
            }
            return usedPoint;
        }

        // 获取天赋属性(天赋树+天赋点)
        public Dictionary<int, long> GetTalentAttrs(int roleId)
        {
            Dictionary<int, long> dic = GetTalentTreeAttrs();
            var poinitDic = GetTalentPointAttrs(roleId);
            foreach ( var po in poinitDic ) 
            {
                int attrId = po.Key;
                long attrValue = po.Value;
                if (dic.ContainsKey(attrId)) dic[attrId] += attrValue;
                else dic.Add(attrId, attrValue);
            }
            return dic;
        }

        // 获取天赋树提供的属性加成
        public Dictionary<int, long> GetTalentTreeAttrs()
        {
            Dictionary<int, long> dic = new Dictionary<int, long>();
            for (int i = 1; i <= TreeLevel; i++)
            {
                var cfg = ConfigCenter.TalentTreeCfgColl.GetDataById(i);
                var attrs = cfg.TreeAttribute;
                var attrValues = cfg.TreeGrowthAttri;
                var growthCounts = cfg.TreeGrowth;
                bool isCurLevel = i == TreeLevel;
                for (int j = 0; j < attrs.Count; j++)
                { 
                    int attrId = attrs[j];
                    int growthCount = growthCounts[j];
                    if (isCurLevel)                        // 当前等级
                    {
                        growthCount = GetTreeAttrCurGrowthNum(j);
                    }
                    int attrValue = attrValues[j] * growthCount;
                    if (dic.ContainsKey(attrId)) dic[attrId] += attrValue;
                    else dic.Add(attrId, attrValue);
                }
            }

            return dic;
        }

        public Dictionary<int, long> GetTalentPointAttrs(int roleId)
        {
            Dictionary<int, long> dic = new Dictionary<int, long>();

            var points = GetTalentPoints(roleId);
            for (int i = 0; i < points.Count; i++)
            { 
                var pointEntity = points[i];
                int point = pointEntity.PointValue;
                if (point == 0) continue;

                int attrId = pointEntity.AttrId;
                int perAddValue = pointEntity.PerAddValue;
                int attrValue = perAddValue * point;

                if (dic.ContainsKey(attrId)) dic[attrId] += attrValue;
                else dic.Add(attrId, attrValue);
            }
            return dic;
        }


        // 获取角色所有天赋点
        public List<TalentPointEntity> GetTalentPoints(int roleId)
        {
            talentPointsDic.TryGetValue(roleId, out var points);
            return points;
        }


        // 获取天赋树属性养成单次消耗  attrIdx:天赋树配置表对应的属性养成索引
        public int GetTreeAttrUpCost(int attrIdx)
        {
            var consumes = TreeCfg.TreeGrowthConsume;
            return consumes[attrIdx];
        }

        private void CheckTreeRedPoint()
        {
            var isOpen = DataUtils.CheckModuleIsOpen((int)FunctionType.Talent);
            if (!isOpen)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TalentTreeAttrCanUp);
                return;
            }

            // 天赋等级满级也不显示红点
            if (TreeIsMaxLevel)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TalentTreeAttrCanUp);
                return;
            }

            bool showRedPoint = false;

            long ownItemNum = DataCenter.BagData.GetItemNum(ItemConst.TalentTreeAttrItemId);
            var attrs = TreeCfg.TreeAttribute;
            for (int i = 0; i < attrs.Count; i++)
            {
                // 属性当前阶段是否养成满了
                int maxNum = TreeCfg.TreeGrowth[i];
                int curNum = GetTreeAttrCurGrowthNum(i);
                if (curNum >= maxNum) continue;

                int consume = TreeCfg.TreeGrowthConsume[i];
                if (ownItemNum >= consume)
                {
                    showRedPoint = true;
                    break;
                }
            }
            if (showRedPoint)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.TalentTreeAttrCanUp);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TalentTreeAttrCanUp);
            }
        }

        // 天赋点红点
        private void CheckTalentPointRedPoint()
        {
            var isOpen = DataUtils.CheckModuleIsOpen((int)FunctionType.Talent);
            if (!isOpen)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TalentPointCanAdd);
                return;
            }

            bool showRedPoint = false;
            var points = GetTalentPoints(1);
            for (int i = 0; i < points.Count; i++)
            {
                var pointEntity = points[i];
                int roleId = pointEntity.RoleId;
                int remainPoint = GetRemainPointNum(roleId);
                bool isLock = pointEntity.UnLockCondition > TreeLevel;
                if (isLock) continue;
                bool isFull = pointEntity.IsFull;
                if (isFull) continue;
                if (remainPoint >= pointEntity.ConsumePoint)
                {
                    showRedPoint = true;
                    break;
                }
            }

            if (showRedPoint)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.TalentPointCanAdd);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TalentPointCanAdd);
            }
        }


        protected override void InitEventListener()
        {
            DataEvent.FunctionOpenContainer.AddListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleOnItemNumChange);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTalentSync, HandleRspTalentSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpTalentTree, HandleRspUpTalentTree);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSetPointTalent, HandleRspSetPointTalent);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.FunctionOpenContainer.RemoveListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleOnItemNumChange);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTalentSync, HandleRspTalentSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpTalentTree, HandleRspUpTalentTree);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSetPointTalent, HandleRspSetPointTalent);
        }

        private void HandleFunctionUnLock(int functionId)
        {
            //if (functionId != (int)FunctionType.Talent) return;
            //CheckTreeRedPoint();
            //CheckTalentPointRedPoint();
        }

        private void HandleOnItemNumChange(int itemId)
        {
            if (itemId == ItemConst.TalentTreeAttrItemId)
            {
                CheckTreeRedPoint();
            }
        }

        private void HandleRspTalentSync(IMessage message)
        {
            var data = message as RspTalentSync;
            if (data.Status != 0) return;
            SetTalentData(data.Data);
        }

        private void HandleRspUpTalentTree(IMessage message)
        {
            var data = message as RspUpTalentTree;
            if (data.Status != 0) return;
            int cost = GetTreeAttrUpCost(data.Index);
            DataCenter.BagData.ReduceItem(ItemConst.TalentTreeAttrItemId, cost);
            SetTalentData(data.Data);
            DataCenter.RoleData.SendSyncCampDigest();

            // DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.TalentTreeLevelTask, 1);
            DataEvent.TitleTaskContainer.TriggerEvent(TitleTaskEventType.DoTask, TitleTaskType.TalentTreeLevelTask, 1);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.TalentTreeUpgradeTask, 1);
        }

        private void HandleRspSetPointTalent(IMessage message)
        {
            var data = message as RspSetPointTalent;
            if (data.Status != 0) return;
            SetTalentData(data.Data);
            DataCenter.RoleData.SendSyncCampDigest();
        }
    }

    public class TalentPointEntity
    {
        public int CfgId { get; private set; }
        public int RoleId { get; private set; }
        public int AttrId { get; private set; } // 属性Id
        public int UnLockCondition { get; private set; } // 解锁条件，天赋树等级
        public int PerAddValue { get; private set; } // 每点天赋点增加值
        public int TalentCostLimit { get; private set;  } // 使用天赋点上限
        public int ConsumePoint { get; private set; } // 每次加点消耗熟练度
        public int PointValue { get; private set; } // 当前点数
        public bool IsFull => TalentCostLimit < 99999 && PointValue >= TalentCostLimit; // 天赋点是否已满

        public TalentPointEntity(TalentAttributesCfg cfg)
        {
            CfgId = cfg.Id;
            RoleId = cfg.AttriHero;
            AttrId = cfg.AttributesId;
            UnLockCondition = cfg.AttriUnlockCondi;
            PerAddValue = cfg.AddedValue;
            TalentCostLimit = cfg.TalentCost;
            ConsumePoint = cfg.ConsumePoint;
        }

        public void SetPoint(int point)
        {
            PointValue = point;
        }
    }

}