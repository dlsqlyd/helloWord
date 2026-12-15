/// <summary>
/// Author: ydli
/// Created: 2023/04/24
/// Desc: 红点模块逻辑
/// 触发事件 和 监听事件是多对多关系 甚至是模糊匹配关系
// 1、触发
// 	对新数据判断 需要有红点 就累计+1（实际是对监听事件+1）
// 2、监听
// 	表现节点上监听，监听事件
// 3、移除
// 	是点击后就移除，还是数据层处理后移出
// 4、表现
// 	红点 绿点 new 数字
/// </summary>
using System.Collections.Generic;
using System;
using UnityEngine;
using SP.Base;

namespace Slot.Data
{
    public class RedPointDataHub : BaseData
    {
 
        private Dictionary<int, RedPointData> redPointMap; // 基础属性
        private Dictionary<int, int> showHistory; // 红点展示的次数 (todo 跨天后 需要清理)

        protected override void InitData()
        {
            showHistory = new Dictionary<int, int>();
            redPointMap = new Dictionary<int, RedPointData>();
        }

        protected override void ClearData()
        {
            if (redPointMap != null)
                redPointMap.Clear();
            if (showHistory != null)
                showHistory.Clear();
        }
       
        public void AddListenerId(RPListenerId listenerId, RPLiftType liftType)
        {   
            if (!showHistory.ContainsKey((int)listenerId) && liftType != RPLiftType.RealTime)
            {
                showHistory.Add((int)listenerId, 0);
            }
            if (!redPointMap.ContainsKey((int)listenerId))      
            {
                RedPointData data = new RedPointData();
                RedPointType rdType = RedPointMapping.Instance.GetRedTypeByListenerId(listenerId);
                data.Init(listenerId, rdType);
                redPointMap.Add((int)listenerId, data);
            }
            else
            {
                RedPointData data = redPointMap[(int)listenerId];
                DoTriggerEvent(listenerId, data);
            }
        }


        public void AddTriggerId(RPTrigerId triggerId, int number = 1)
        {        
            List<RPMappingCfgData> list = RedPointMapping.Instance.GetMapConfigsByTriggerId(triggerId);
            if (list == null)
            {
                return;
            }
            foreach(var cfgData in list)
            {
                if (IsHaveShow(cfgData.ListenerId) && cfgData.RPRemoveType == RPRemoveType.ByShowNever) 
                {
                    continue;
                }
                if (redPointMap.ContainsKey((int)cfgData.ListenerId))
                {
                    redPointMap[(int)cfgData.ListenerId].AddTriggerData(triggerId, cfgData.RPRemoveType, cfgData.IsCoverNum, number);
                }
                else
                {
                    RedPointData data = new RedPointData();
                    RedPointType rdType = RedPointMapping.Instance.GetRedTypeByListenerId(cfgData.ListenerId);
                    data.Init(cfgData.ListenerId, rdType);
                    redPointMap.Add((int)cfgData.ListenerId, data);
                    data.AddTriggerData(triggerId, cfgData.RPRemoveType, cfgData.IsCoverNum, number);
                }
            }
        }

        public void RemoveTriggerId(RPTrigerId triggerId, int number = 1)
        {    
            List<RPMappingCfgData> list = RedPointMapping.Instance.GetMapConfigsByTriggerId(triggerId);
            if (list == null)
            {
                return;
            }
            foreach(var cfgData in list)
            {
                if (redPointMap.ContainsKey((int)cfgData.ListenerId))
                {
                    redPointMap[(int)cfgData.ListenerId].RemoveTriggerData(triggerId, cfgData.IsCoverNum, number);
                }
            }    
        }
        
        public void ClickRedPoint(RPListenerId listenerId)
        {        
            int id = (int)listenerId;
            if (!redPointMap.ContainsKey(id))    
                return;
            RedPointData data = redPointMap[(int)listenerId];
            data.RemoveTriggerDataByShowType();
            if (data.TotalNum <= 0 && showHistory.ContainsKey(id) && showHistory[id] < 100)
            {
                showHistory[id] += 100; //有红点移除统计在百位数
            }
        }

        public bool IsHaveShow(RPListenerId listenerId)
        {
            int id = (int)listenerId;
            if (!showHistory.ContainsKey(id))
                return false;
            int num = showHistory[id];
            return num >= 101;//101的意思是，触发过新增也触发过移除
        }
        public void DoTriggerEvent(RPListenerId listenerId, RedPointData data)
        {        
            int id = (int)listenerId;
            if (showHistory.ContainsKey(id))
            {
                int num = showHistory[id];
                if (IsHaveShow(listenerId) && data.TotalNum > 0)
                {
                    RELog.LogWarning("red point DoTriggerEvent fail because num > 0 and num = " + num +  " / listenerId = " + id);
                    return;
                }
                if (data.TotalNum > 0)
                    showHistory[id] = num + 1;//有红点新增统计在个位数
                DataEvent.RedPointContainer.TriggerEvent(listenerId, data);
            }
            else
                DataEvent.RedPointContainer.TriggerEvent(listenerId, data);
        }
        
        //获取红点数量
        public int GetRedCount(RPListenerId rPListenerId)
        {
            return redPointMap[(int)rPListenerId].TotalNum;
        }
    }
}
