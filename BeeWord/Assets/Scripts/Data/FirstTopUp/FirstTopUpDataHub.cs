using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;

public enum FirstTopUpState
{
    //不能领取
    NotGet,
    //可以领取
    CanGet,
    //已经领取
    AlreadyGet,
    ContinueGet, // 还有剩余天没领取完
}

public class FirstTopUpDataHub : BaseData
{
    /// <summary>
    /// 首充的配置id,对应Activity表
    /// </summary>
    public const int ConfigId = 4;

    /// <summary>
    /// 最大天数
    /// </summary>
    public const int MaxDay = 3;

    public GiftNewPlayer newGiftData;

    public bool IsCharge { get; set; } // 是否充值过充值过

    private Dictionary<int, int> unLockPkgs; // 已经解锁的礼包  k-rechargeId v-当前第几天
    private List<int> gotGift; // 已经领取的奖励  v=rechargeId*10+day
    private float totalCharge; // 累计充值金额

    protected override void InitData()
    {
        base.InitData();
        if (unLockPkgs == null) unLockPkgs = new Dictionary<int, int>();
        else unLockPkgs.Clear();

        if (gotGift == null) gotGift = new List<int>();
        else gotGift.Clear();
    }


    public override void HandleSync(RspSync syncData)
    {
        var mgr = syncData.InitialChargeMgr;
        IsCharge = false;
        if (mgr == null) return;

        var unLockGift = mgr.GitLock;
        foreach (var item in unLockGift)
        {
            int day = item.Value;
            if (day > MaxDay) day = MaxDay;
            unLockPkgs.Add(item.Key, day);
        }
    
        if (unLockPkgs.Count > 0) IsCharge = true;

        var gitDraw = mgr.GitDayDraw;
        for (int i = 0; i < gitDraw.Count; i++)
        {
            gotGift.Add(gitDraw[i]);
        }

        totalCharge = mgr.TotalCharge;

        newGiftData = syncData.GiftMgr.GiftNewPlayer;
        RefreshRedPoint();
    }

    public bool IsUnlockAll()
    {
        return  unLockPkgs.Count >= ConfigCenter.ActivityFirstChargeCfgColl.DataItems.Count;
    }


    public bool IsRewarded(int rechargeId, int day)
    {
        int v = rechargeId * 10 + day;
        return gotGift.Contains(v);
    }

    // 解锁第几天
    public int GetUnLockDay(int rechargeId)
    {
        unLockPkgs.TryGetValue(rechargeId, out var day);
        return day;
    }

    public int GetNextLockedIdx()
    {
        var cfgs = ConfigCenter.ActivityFirstChargeCfgColl.DataItems;
        int idx = cfgs.Count;
        for (int i = 0; i < cfgs.Count; i++)
        { 
            var cfg = cfgs[i];
            int rechargeId = cfg.Id;
            int unlockDay = GetUnLockDay(rechargeId);
            if (unlockDay == 0)
            {
                idx = i;
                break;
            }
        }

        return idx;
    }

    // 所有奖励是否已经领完
    public bool IsGotAll()
    {
        bool gotAll = true;
        var cfgs = ConfigCenter.ActivityFirstChargeCfgColl.DataItems;
        for (int i = 0; i < cfgs.Count; i++)
        {
            int rechargeId = cfgs[i].Id;
            gotAll = IsPackageGotAll(rechargeId);
            if (!gotAll)
            {
                break;
            }
        }

        return gotAll;
    }

    public bool IsPackageGotAll(int rechargeId)
    {
        bool gotAll = true;
        for (int j = 1; j <= 3; j++)
        {
            bool b = IsRewarded(rechargeId, j);
            if (!b)
            {
                gotAll = false;
                break;
            }
        }
        return gotAll;
    }

    public int GetCanRewardDay(int rechargeId)
    {
        int day = 0;
        for (int i = 1; i <= 3; i++)
        {
            if (!IsRewarded(rechargeId, i))
            {
                day = i;
                break;
            }
        }
        return day;
    }

    // 档位礼包是否可领奖
    public bool GetPackageCanReward(int rechargeId)
    {
        int unlockDay = GetUnLockDay(rechargeId);
        if (unlockDay == 0) return false;

        bool rewarded = IsRewarded(rechargeId, unlockDay);
        return !rewarded;
    }

    public FirstTopUpState GetDayState(int rechargeId, int day)
    {
        int unLockDay = GetUnLockDay(rechargeId);
        if(unLockDay < day) return FirstTopUpState.NotGet;

        bool isRewarded = IsRewarded(rechargeId, day);
        if (isRewarded) return FirstTopUpState.AlreadyGet;

        return FirstTopUpState.CanGet;
    }

    /// <summary>
    /// 刷新红点
    /// </summary>
    private void RefreshRedPoint()
    {
        bool showRedPoint = false;

        foreach (var item in unLockPkgs)
        {
            int rechargeId = item.Key;
            int unlockDay = item.Value;
            bool rewarded = IsRewarded(rechargeId, unlockDay);
            if (!rewarded)
            {
                showRedPoint = true;
                break;
            }
        }

        if (showRedPoint)
            DataCenter.RedPointData.AddTriggerId(RPTrigerId.FirstTopUpCanReceive);
        else
            DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.FirstTopUpCanReceive);
    }


    protected override void InitEventListener()
    {
        DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspInitialChargeDraw, HandleInitialChargeDraw);
    }

    protected override void RemoveEventListener()
    {
        DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspInitialChargeDraw, HandleInitialChargeDraw);
    }

    /// <summary>
    /// 支付监听
    /// </summary>
    /// <param name="pendingCfgId"></param>
    /// <param name="isUseCard"></param>
    /// <param name="rewards"></param>
    private void HandlePayReward(int pendingCfgId, bool isUseCard, Rewards rewards)
    {
        RechargeCfg cfg = ConfigCenter.RechargeCfgColl.GetDataById(pendingCfgId);
        if (cfg == null || cfg.ActType != (int)RechargeActType.FirstRecharge)
            return;

        int rechargeId = cfg.Id;
        unLockPkgs[rechargeId] = 1; // 购买之后算第一天, 加入已经解锁的数据里面
        DataUtils.AddReward(rewards);
        RefreshRedPoint();
    }

    private void HandleCrossDay()
    {
        List<int> keys = new List<int>();
        foreach (var item in unLockPkgs)
        {
            if (item.Value > 0) keys.Add(item.Key);
        }

        for (int i = 0; i < keys.Count; i++)
        {
            int k = keys[i];
            int day = unLockPkgs[k];
            day++;
            if (day >= MaxDay) day = MaxDay;
            unLockPkgs[k] = day;
        }

        RefreshRedPoint();
    }

    private void HandleInitialChargeDraw(IMessage message)
    {
        RspInitialChargeDraw data = message as RspInitialChargeDraw;
        if (data?.Status != 0)
        {
            return;
        }

        DataUtils.AddReward(data.Rewards);
        int drawValue = data.RechargeId * 10 + data.Day;
        gotGift.Add(drawValue);

        RefreshRedPoint();
    }
}
