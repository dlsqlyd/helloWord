using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework; 

public class SummonDataHub : BaseData 
{
    public int SummonNum {get;set;} 
    private const int gachaId = 101;
    private const int advGachaId = 201;
    public override void HandleSync(RspSync syncData)
    {
        ClearBoxData();
        GachaMgr gachaMgr = syncData.GachaMgr;
        if(gachaMgr != null)
        {
            // SummonNum = gachaMgr.Points;
            // if(gachaMgr.BoxAward.ContainsKey(1))
            //     SetBox1Gain();
            // if(gachaMgr.BoxAward.ContainsKey(2))
            //     SetBox2Gain();
        } 
        CheckRed(); 
    }

    // protected override void InitEventListener()
    // {
    //     DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGachaShop,HandheldGachaShop);
    //     DataEvent.ItemContainer.AddListener<int>(ItemEventType.DiamondNumChange,HandleDiamond);
    // }
    //
    // protected override void RemoveEventListener()
    // {
    //     DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGachaShop,HandheldGachaShop); 
    //     DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.DiamondNumChange,HandleDiamond);
    // }

    public void CheckRed()
    {
        HandleDiamond(0);
        int box1Num = ConfigCenter.SummonBoxRewardCfgColl.GetDataById(1).Power;
        int box2Num = ConfigCenter.SummonBoxRewardCfgColl.GetDataById(2).Power;
      
    }

    private void HandleDiamond(int num)
    {
       
    }

    private void HandheldGachaShop(IMessage message)
    {
        RspGachaShop gachaShop = message as RspGachaShop;
        if(gachaShop.Status != 0)
            return;
        //添加积分奖励
        AddSummonNum(gachaShop.Nums); 
        //扣除使用道具
        // foreach(var key in gachaShop.Consumes.Keys)
        // {
        //     long num = gachaShop.Consumes[key];
        //     DataCenter.BagData.ReduceItem(key,num);
        // }
        //显示英雄奖励
        DataEvent.MainSummonContainer.TriggerEvent(MainSummonType.ShowHerosRewards,gachaShop.Ids);
        //添加奖励
        DataUtils.AddReward(gachaShop.Rewards);
        DataEvent.MainSummonContainer.TriggerEvent(MainSummonType.Refresh); 
        CheckRed();
    } 

    /// <summary>
    /// 累计抽奖次数。
    /// 注意由于是本地累计的可能会导致不同步。
    /// </summary> 
    public void AddSummonNum(int num)
    {
        SummonNum += num;
    }

    public void SendSummonData(int num)
    {
        ReqGachaShop gachaShop = new ReqGachaShop();
        gachaShop.GachaId = gachaId;
        gachaShop.Nums = num;
        ManagerCenter.NetMgr.Send( ReqGameMsg.ReqGachaShop, gachaShop);
    }

    public void SendAdvSummonData(int num)
    {
        ReqGachaShop gachaShop = new ReqGachaShop();
        gachaShop.GachaId = advGachaId;
        gachaShop.Nums = num;
        ManagerCenter.NetMgr.Send( ReqGameMsg.ReqGachaShop, gachaShop);
    }

    public void SendGachaBox(int cfgId,int heroId)
    {
        // ReqGachaBox gachaBox = new ReqGachaBox();
        // gachaBox.GachaId = cfgId; 
        // gachaBox.AwardId = heroId; 
        // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGachaBox,gachaBox);
    }

    private string box1_key = "summon_box1_key";
    private string box2_key = "summon_box2_key";
    public void SetBox1Gain()
    { 
        DataUtils.SetLocalPrivateIntData(box1_key,1);
    }
    public void SetBox2Gain()
    { 
        DataUtils.SetLocalPrivateIntData(box2_key,1);
    }

    public bool GetBox1Gain()
    {
        return DataUtils.GetLocalPrivateIntData(box1_key,0) == 1;
    }

    public bool GetBox2Gain()
    {
        return DataUtils.GetLocalPrivateIntData(box2_key,0) == 1;
    }

    /// <summary>
    /// 清空宝箱数据
    /// </summary>
    public void ClearBoxData()
    {
        DataUtils.SetLocalPrivateIntData(box1_key,0);
        DataUtils.SetLocalPrivateIntData(box2_key,0);
    }
}
