using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;

public class GiftLimitDataHub : BaseData
{
    private AlterGiftMgr alterGiftMgr;
    private Dictionary<int,GiftLimitEntity> giftLimits = new Dictionary<int, GiftLimitEntity>();
    private float giftTime;             //��¼���µ�ʱ�����ʱ��
    public override void HandleSync(RspSync syncData)
    {
        alterGiftMgr = syncData.AlterGiftMgr;
        SyncGift(alterGiftMgr.Gift);
        CheckRed();
    }

    private void SyncGift(IDictionary<int, AlterGift> gifts)
    {
        giftTime = Time.realtimeSinceStartup;
        giftLimits.Clear();
        foreach(int id in gifts.Keys)
        {
            PackageCfg packageCfg = ConfigCenter.PackageCfgColl.GetDataById(id);
            if (packageCfg.Rule != (int)PackageRuleType.LimitGift)
                continue;
            AlterGift alterGift = gifts[id];
            GiftLimitEntity giftLimit = new GiftLimitEntity(alterGift, id);
            giftLimits.Add(id,giftLimit);
        }
    }

    //protected override void InitEventListener()
    //{
    //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectOptionReward, HandleSelectOptionReward);
    //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTriggerEventAlterGift, HandleTriggerEventAlterGift);
    //    DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
    //}

    //protected override void RemoveEventListener()
    //{
    //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectOptionReward, HandleSelectOptionReward);
    //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTriggerEventAlterGift, HandleTriggerEventAlterGift);
    //    DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
    //}

    private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
    {
        var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
        var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
        if (packageCfgList == null)
            return;
        var packageCfg = packageCfgList[0];
        //��ʱ���
        if (packageCfg.Rule == (int)PackageRuleType.LimitGift)
        {
            DataUtils.AddReward(rewards);
            AddGiftBuyNum(packageCfg.Id);
        }
    }

    private void HandleTriggerEventAlterGift(IMessage message)
    {
        RspTriggerEventAlterGift data = message as RspTriggerEventAlterGift;
        if (data.Status != 0)
        { 
            return;
        } 
        SyncGift(data.AlterGiftMgr.Gift); 
        int lv = data.RuleLevel;
        int triggerVal = data.TriggerValue;
        foreach(GiftLimitEntity limitEntity in giftLimits.Values)
        {
            if (limitEntity.Cfg.RuleLevel != lv)
                continue;
            for (int i = 0; i < limitEntity.Cfg.TriggerValue.Count; i++)
            {
                int val = limitEntity.Cfg.TriggerValue[i];
                if (val == triggerVal && i == limitEntity.Index)
                {
                    SetRed(limitEntity.Cfg.Id, limitEntity.Index, 1);
                    break;
                }
            }
        } 
    }

    private void HandleSelectOptionReward(IMessage message)
    {
        RspSelectOptionReward data = message as RspSelectOptionReward;
        if (data.Status != 0)
        { 
            return;
        }
        if (giftLimits.TryGetValue(data.PkgId, out GiftLimitEntity giftLimit))
        {
            giftLimit.SetSelectReward(data.OptionRewardIndex);
        }
    }

    //���ӹ������
    private void AddGiftBuyNum(int packageId)
    {
        giftLimits[packageId].AddBuyNum(1);
    }

    //��ȡ�������
    public int GetPackageBuyTimes(int packageId)
    {
        if(giftLimits.TryGetValue(packageId,out GiftLimitEntity giftLimit))
        {
            return giftLimit.BuyNum;
        }
        return 0;
    }

    //�жϵ�ǰ�Ƿ��е������
    public bool IsHaveGift(int packageId,int triggerIndex)
    {
        if(giftLimits.TryGetValue(packageId,out GiftLimitEntity giftLimit))
        {
            return giftLimit.Index == triggerIndex;
        }
        return false;
    }

    //��ȡ�������õ���� 
    public List<GiftLimitEntity> GetEnbaleGift()
    {
        List<GiftLimitEntity> giftDatas = new List<GiftLimitEntity>(10);
        foreach (GiftLimitEntity giftLimit in giftLimits.Values)
        {
            PackageCfg packageCfg = giftLimit.Cfg;
            //��������µ���ȥ�˶��ʱ��
            float time = Time.realtimeSinceStartup - giftTime + 0.5f;
            //�ܹ�����û�г�ʱ
            if (giftLimit.BuyNum < packageCfg.BuyLimit && giftLimit.TriggerCD - time > 0)
                giftDatas.Add(giftLimit);
        }
        return giftDatas;
    }

    public List<GiftLimitEntity> GetSort()
    {
        List<GiftLimitEntity> datas = GetEnbaleGift();
        datas.Sort((a, b) => 
        { 
            if(a.TriggerCD == b.TriggerCD)
                return a.Cfg.Id.CompareTo(b.Cfg.Id);
            return a.TriggerCD.CompareTo(b.TriggerCD);
        });
        return datas;
    }

    public bool Open()
    {
        foreach (GiftLimitEntity giftLimit in giftLimits.Values)
        {
            PackageCfg packageCfg = giftLimit.Cfg;
            //��������µ���ȥ�˶��ʱ��
            float time = Time.realtimeSinceStartup - giftTime + 0.5f;
            //�ܹ�����û�г�ʱ
            if (giftLimit.BuyNum < packageCfg.BuyLimit && giftLimit.TriggerCD - time > 0)
                return true;
        }
        return false;
    }

    //��ȡʣ��ʱ��
    public float GetResultTime(int id)
    {
        GiftLimitEntity giftLimit = GetGiftLimitEntity(id);
        float time = Time.realtimeSinceStartup - giftTime + 0.5f;
        return (giftLimit.TriggerCD - time);
    }

    public GiftLimitEntity GetGiftLimitEntity(int id)
    {
        return giftLimits[id];
    }

    //����Ƿ����Ѿ���ʱ��
    public bool CheckTimeFinish(List<GiftLimitEntity> giftLimits)
    {
        foreach (GiftLimitEntity giftLimit in giftLimits)
        {
            float val = GetResultTime(giftLimit.Cfg.Id);
            if (val <= 0)
                return true;
        }
        return false;
    }

    private string giftLimitKey = "giftLimitKey_";
    private void CheckRed()
    {
        bool isRedData = false;
        foreach(int id in giftLimits.Keys)
        {
            GiftLimitEntity giftLimit = giftLimits[id];
            bool isRed =  DataUtils.GetLocalPrivateIntData(giftLimitKey + id + "_" + giftLimit.Index, 0) == 1;
            if(isRed)
            {
                isRedData = true;
                break;
            }
        }
    }

    public bool IsRed()
    {
        bool isRedData = false;
        foreach (int id in giftLimits.Keys)
        {
            GiftLimitEntity giftLimit = giftLimits[id];
            bool isRed = DataUtils.GetLocalPrivateIntData(giftLimitKey + id + "_" + giftLimit.Index, 0) == 1;
            if (isRed)
            {
                isRedData = true;
                break;
            }
        }
        return isRedData;
    }

    //���ú��
    public void SetRed(int id, int triggerIndex, int val)
    {
        DataUtils.SetLocalPrivateIntData(giftLimitKey +id+"_"+ triggerIndex, val);
        CheckRed();
    }
}
