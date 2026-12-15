/// <summary>
/// Author: ydli
/// Created: 2023/04/24
/// Desc: 红点基础数据额累
/// </summary>
using System.Collections.Generic;
using System;
using UnityEngine;

namespace Slot.Data
{
    public class RedPointData
    {
        public RPListenerId ListenerId; //监听事件

        public Dictionary<int, int> TriggerMap; //触发事件id，num

        public Dictionary<int, RPRemoveType> RMTypeMap; //触发事件id，移除类型

        public RedPointType RPType;

        public int TotalNum; //红点总数

        public RPRemoveType RemoveType;

        public void Init(RPListenerId listenerId, RedPointType rpType)
        {
            ListenerId = listenerId;
            RPType = rpType;
            // RemoveType = removeType;
            TotalNum = 0;
            TriggerMap = new Dictionary<int, int>();
            RMTypeMap = new Dictionary<int, RPRemoveType>();
        }

        public void AddTriggerData(RPTrigerId triggerId, RPRemoveType removeType, bool isCover, int number = 1)
        {
            int id = (int)triggerId;
            int oldNum = 0;
            if (TriggerMap.ContainsKey(id))
            {   
                oldNum = TriggerMap[id];
                if (isCover)
                    TriggerMap[id] = number;
                else
                    TriggerMap[id] += number;
            }
            else
                TriggerMap.Add(id, number);
            int newNum = TriggerMap[id];
            if (!RMTypeMap.ContainsKey(id))
                RMTypeMap.Add(id, removeType);
            if (newNum- oldNum != 0)
            {
                TotalNum += (newNum - oldNum);   
                DataCenter.RedPointData.DoTriggerEvent(ListenerId, this);
            }
        }

        public void RemoveTriggerData(RPTrigerId triggerId, bool isCover, int number = 1)
        {
            int id = (int)triggerId;
            if (TriggerMap.ContainsKey(id) && TriggerMap[id] > 0)
            {
                TriggerMap[id] -= number;
                if (TriggerMap[id] <= 0)
                {
                    TriggerMap.Remove(id);
                    RMTypeMap.Remove(id);
                }
                TotalNum -= number; 
                TotalNum = TotalNum < 0 ? 0 : TotalNum; 
                DataCenter.RedPointData.DoTriggerEvent(ListenerId, this);
            }
            else if (!TriggerMap.ContainsKey(id))
            {
                DataCenter.RedPointData.DoTriggerEvent(ListenerId, this);
            }
        }

        /// <summary>
        /// 移除展示就会消失的红点
        /// </summary>
        public void RemoveTriggerDataByShowType()
        {
            bool isDirty = false;
            foreach(var rmData in RMTypeMap)
            {
                if (rmData.Value == RPRemoveType.ByShow || rmData.Value == RPRemoveType.ByShowNever)
                {
                    if (TriggerMap.ContainsKey(rmData.Key))
                    {
                        TotalNum -= TriggerMap[rmData.Key]; 
                        TriggerMap.Remove(rmData.Key);
                        isDirty = true;
                    }
                }
            }
            if (isDirty)
            {
                DataCenter.RedPointData.DoTriggerEvent(ListenerId, this);
            }
        }
    }
}
