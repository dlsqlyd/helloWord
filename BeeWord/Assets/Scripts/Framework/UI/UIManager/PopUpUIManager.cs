/// <summary>
/// Author: ydli
/// Created: 2023/04/27
/// Desc: 红点模块逻辑
/// 被动弹框界面 队列管理，依次弹出 （礼包 公告 结算 解锁界面）
/// 子类界面 一定不要覆盖 OnClose/OnLoadFinish 函数
/// </summary>
using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Base;

namespace SP.Framework
{
    public class  PopUpUIData
    {
        public string UIPath; 
        public object[] UIParams; 
        public Action<PopUpUI> Callback;
        public PopUpUIData(string uiPath, object[] uiParams, Action<PopUpUI> callback)
        {
            UIPath = uiPath;
            UIParams = uiParams;
            Callback= callback;
        } 
        public PopUpUIData(string uiPath, object[] uiParams)
        {
            UIPath = uiPath;
            UIParams = uiParams;
        }
    }

    public class PopUpUIManager : IManager, ICleanable
    {
        public bool NowOpenUI { get; private set;} = true;       //本次是否弹出礼包队列
        private Queue<PopUpUIData> uiQueue; //待出现的Cell 
        public bool IsInOpen;
        private PopUpUIData openCacheData;
        public PopUpUIManager()
        {
            IsInOpen = false;
            uiQueue = new Queue<PopUpUIData>();
        } 
        //
        public void OpenUI(string uiPath, params object[] uiParams)
        {
            PopUpUIData cacheData = new PopUpUIData(uiPath, uiParams);
            uiQueue.Enqueue(cacheData);
            if (!IsInOpen && NowOpenUI)
                OpenNextUI();
        }

        public void SetNowOpenUI(bool val)
        {
            this.NowOpenUI = val;
        }

        public void OpenUI(string uiPath, Action<PopUpUI> callback, params object[] uiParams)
        {
            PopUpUIData cacheData = new PopUpUIData(uiPath, uiParams, callback);
            uiQueue.Enqueue(cacheData);
            if (!IsInOpen)
                OpenNextUI();
        }

        //调用下一个窗口
        public void OpenNextUI()
        {
            if (IsInOpen)
            {
                RELog.LogWarning("open popup ui but have other popui in opening.");
                return;
            }
            if (uiQueue.Count <= 0)
                return;
            openCacheData = uiQueue.Dequeue();
            if (openCacheData != null)
            {
                IsInOpen = true;
                ManagerCenter.UiMgr.OpenUI<PopUpUI>(openCacheData.UIPath, openCacheData.Callback, openCacheData.UIParams);
            }
        }

        //判断窗口是否打开
        public bool IsOpen(string path)
        {
            if (openCacheData != null && openCacheData.UIPath == path)
                return true;
            foreach (var ui in uiQueue)
            {
                if (ui.UIPath == path)
                    return true;
            }
            return false;
        }

        public void Clear()
        {
            IsInOpen = false;
            uiQueue.Clear();
        }

        public void SetPopUpUIData(PopUpUIData PopUpUIData)
        {
            openCacheData = PopUpUIData;
        }
    }
}