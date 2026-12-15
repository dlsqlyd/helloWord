using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;

public class SoulGearController : BaseController<SoulGearController>
{
    public const string SoulGearUIPath = "prefabs/ui/soul_gear/soul_gear_ui.prefab";
    public const string SoulGearGuideUIPath = "prefabs/ui/soul_gear/soul_gear_guide_ui.prefab";
    public const string SoulGearEquipUIPath = "prefabs/ui/soul_gear/soul_gear_equip_ui.prefab";
    public const string SoulGearResolveUIPath = "prefabs/ui/soul_gear/soul_gear_resolve_ui.prefab";
    public const string SoulResolvePopUIPath = "prefabs/ui/soul_gear/soul_resolve_pop_ui.prefab";
    public const string SoulGearEquipPreviewUIPath = "prefabs/ui/soul_gear/soul_gear_equip_preview_ui.prefab";
    public const string SoulGearAttributeUIPath = "prefabs/ui/soul_gear/soul_gear_attribute_ui.prefab";
    public const string SoulRefineResultUIPath = "prefabs/ui/soul_gear/soul_refine_result_ui.prefab";
    public static string[] QualityColors =
        {
            "#c5c5c5", // 灰色
            "#a1be6c", // 绿色
            "#609ac2", // 蓝色
            "#ba71c1", // 紫色
            "#d58e5a", // 橙色
            "#fde838", // 金色
            "#d36060", // 红色
            "#d36060", // 红色1
            "#d36060", // 红色2
        };
    public static string NoEnableColor = "#a2997e";
    //缓存DinoSoulRandomAttr区间
    private Dictionary<int, Dictionary<int, int[]>> cacheDinoSoulRandom = new Dictionary<int, Dictionary<int, int[]>>();
    public void OpenSoulGearAttributeUI(MapList<int, long> attr)
    {
        ManagerCenter.UiMgr.OpenUI<SoulGearAttributeUI>(SoulGearAttributeUIPath, attr);
    }

    public void OpenSoulGearEquipPreviewUI(int cfgId)
    {
        ManagerCenter.UiMgr.OpenUI<SoulGearEquipPreviewUI>(SoulGearEquipPreviewUIPath, cfgId);
    }

    public void OpenSoulResolvePopUI(List<long>pkId )
    {
        ManagerCenter.UiMgr.OpenUI<SoulResolvePopUI>(SoulResolvePopUIPath, pkId);
    }

    public void OpenSoulGearUI()
    {
        ManagerCenter.UiMgr.OpenUI<SoulGearUI>(SoulGearUIPath);
    }

    public void OpenSoulGearGuideUI()
    {
        ManagerCenter.UiMgr.OpenUI<SoulGearGuideUI>(SoulGearGuideUIPath);
    }

    public void OpenSoulGearEquipUI(long quipPid,long pId,int type = 0)
    {
        ManagerCenter.UiMgr.OpenUI<SoulGearEquipUI>(SoulGearEquipUIPath, quipPid, pId, type);
    }

    public void OpenSoulGearResolveUI()
    {
        ManagerCenter.UiMgr.OpenUI<SoulGearResolveUI>(SoulGearResolveUIPath);
    }

    //打开洗练结果
    public void OpenSoulRefineResultUI(SoulGearEntity soulEntity)
    {
        ManagerCenter.UiMgr.OpenUI<SoulRefineResultUI>(SoulRefineResultUIPath, soulEntity);
    }

    public override void InitEventListener()
    {
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvDinoSoul, HandleUpLvDinoSoul);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAddCapDinoSoul, HandleAddCapDinoSoul);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBookDinoSoul, HandleDrawBookDinoSoul);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMoniWearDinoSoul, HandleMoniWearDinoSoul);
        //洗练
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefineDinoSoul, HandleRefineDinoSoul);
        GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUseRefineAttrDinoSoul, HandleUseRefineAttrDinoSoul);
    }

    public override void RemoveEventListener()
    {
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvDinoSoul, HandleUpLvDinoSoul);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAddCapDinoSoul, HandleAddCapDinoSoul);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBookDinoSoul, HandleDrawBookDinoSoul);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMoniWearDinoSoul, HandleMoniWearDinoSoul);
        //洗练
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefineDinoSoul, HandleRefineDinoSoul);
        GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUseRefineAttrDinoSoul, HandleUseRefineAttrDinoSoul);
    }

    private void HandleRefineDinoSoul(IMessage message)
    {
        RspRefineDinoSoul data = message as RspRefineDinoSoul;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspRefineDinoSoul, data.Status);
            return;
        } 
    }

    private void HandleUseRefineAttrDinoSoul(IMessage message)
    {
        RspUseRefineAttrDinoSoul data = message as RspUseRefineAttrDinoSoul;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspUseRefineAttrDinoSoul, data.Status);
            return;
        } 
    }

    private void HandleMoniWearDinoSoul(IMessage message)
    {
        var data = message as RspMoniWearDinoSoul;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspMoniWearDinoSoul, data.Status);
            return;
        }
        SyncAllPower();
    }

    private void HandleDrawBookDinoSoul(IMessage message)
    {
        var data = message as RspDrawBookDinoSoul;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspDrawBookDinoSoul, data.Status);
            return;
        }
    }

    private void HandleAddCapDinoSoul(IMessage message)
    {
        var data = message as RspAddCapDinoSoul;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspAddCapDinoSoul, data.Status);
            return;
        }
    }

    private void HandleLockDinoSoul(IMessage message)
    {
        var data = message as RspLockDinoSoul;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspLockDinoSoul, data.Status);
            return;
        }
    }


    private void HandleWearDinoSoul(IMessage message)
    {
        var data = message as RspWearDinoSoul;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspWearDinoSoul, data.Status);
            return;
        }
    }

    private void HandleDismissDinoSoul(IMessage message)
    {
        var data = message as RspDismissDinoSoul;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspDismissDinoSoul, data.Status);
            return;
        }
    }

    private void HandleUpLvDinoSoul(IMessage message)
    {
        var data = message as RspUpLvDinoSoul;
        if (data.Status != 0)
        {
            GameUtils.ShowServerCode(RspGameMsg.RspUpLvDinoSoul, data.Status);
            return;
        }
    }

    //强化: key部位，强化后的等级
    public void SendReqUpLvDinoSoul(Dictionary<int,int> part)
    {
        ReqUpLvDinoSoul reqUpLvDino = new ReqUpLvDinoSoul();
        foreach(int key in part.Keys)
        {
            int lv = part[key];
            reqUpLvDino.PartMLv.Add(key, lv);
        }
        //同步修改
        foreach (var type in DataCenter.SoulGearData.ComSoulGears.Keys)
        {
            int key = (int)type;
            SoulGearEquipEntity val = DataCenter.SoulGearData.ComSoulGears[type];
            if (!reqUpLvDino.PartMLv.ContainsKey((int)type) && val.EquipPId != 0)
            {
                reqUpLvDino.PartMLv.Add(key, val.StrengLv);
            }
        }
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUpLvDinoSoul, reqUpLvDino);
    }

    //分解
    public void SendReqDismissDinoSoul(List<long> ids)
    {
        ReqDismissDinoSoul reqDismissDino = new ReqDismissDinoSoul();
        reqDismissDino.PkIds.Add(ids);
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDismissDinoSoul, reqDismissDino);
    }

    //穿戴
    public void SendReqWearDinoSoul(long pkId)
    {
        ReqWearDinoSoul reqWearDino = new ReqWearDinoSoul();
        reqWearDino.PkId = pkId;
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWearDinoSoul, reqWearDino);
    }

    //锁定
    public void SendReqLockDinoSoul(long pkId,bool isLock)
    {
        ReqLockDinoSoul reqLockDino = new ReqLockDinoSoul();
        reqLockDino.PkId = pkId;
        reqLockDino.IsLock = isLock;
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLockDinoSoul, reqLockDino);
    }

    //背包扩容
    public void SendReqAddCapDinoSoul()
    {
        ReqAddCapDinoSoul reqAddCap = new ReqAddCapDinoSoul();
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqAddCapDinoSoul, reqAddCap);
    }

    //领取图鉴奖励
    public void SendReqDrawBookDinoSoul(List<int> cfgIds)
    {
        ReqDrawBookDinoSoul bookDinoSoul = new ReqDrawBookDinoSoul();
        bookDinoSoul.CfgId.Add(cfgIds);
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawBookDinoSoul, bookDinoSoul);
    }

    //模拟穿上后的战力变化
    public void SendReqMoniWearDinoSoul(long pkId)
    {
        ReqMoniWearDinoSoul wearDinoSoul = new ReqMoniWearDinoSoul();
        wearDinoSoul.PkIds.Add(pkId);
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMoniWearDinoSoul, wearDinoSoul);
    }

    //龙魂洗练请求
    public void SendReqRefineDinoSoul(long pId, int attrIndex)
    {
        ReqRefineDinoSoul reqRefine = new ReqRefineDinoSoul();
        reqRefine.PkId = pId;
        reqRefine.AttrIndex = attrIndex;
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRefineDinoSoul, reqRefine);
    }

    //替换/放弃洗练的属性
    public void SendReqUseRefineAttrDinoSoul(long pId, int attrIndex, bool isUse)
    {
        ReqUseRefineAttrDinoSoul reqUseRefine = new ReqUseRefineAttrDinoSoul();
        reqUseRefine.PkId = pId;
        reqUseRefine.AttrIndex = attrIndex;
        reqUseRefine.IsUse = isUse;
        ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUseRefineAttrDinoSoul, reqUseRefine);
    }

    //获取装备的龙魂的所有属性
    public MapList<int, long> GetAttr()
    {
        MapList<int, long> attr = new MapList<int, long>();
        foreach (SoulGearType gearType in DataCenter.SoulGearData.ComSoulGears.Keys)
        {
            if(DataCenter.SoulGearData.ComSoulGears.TryGetValue(gearType,out SoulGearEquipEntity equipEntity))
            {
                if (equipEntity.EquipPId == 0)
                    continue;
                //基础部件属性
                SoulGearEntity gearEntity = DataCenter.SoulGearData.GetSoulGearEntity(equipEntity.EquipPId);
                if(!attr.ContainsKey(gearEntity.MainAttrId))
                    attr.Add(gearEntity.MainAttrId, gearEntity.GetMainAttrVal());
                else
                    attr[gearEntity.MainAttrId] = attr[gearEntity.MainAttrId] + gearEntity.GetMainAttrVal();
                //附加属性
                foreach (AttrKV attrKV in gearEntity.ExtraAttr)
                {
                    if (!attr.ContainsKey(attrKV.Key))
                        attr.Add(attrKV.Key, attrKV.Value);
                    else
                        attr[attrKV.Key] = attr[attrKV.Key] + attrKV.Value;
                }
            }
        }
        return attr;
    }

    public void SetTextQlt(TextMeshProUGUI text, int qlt)
    {
        ColorUtility.TryParseHtmlString(QualityColors[qlt-1], out Color color);
        text.enableVertexGradient = false;
        Color tempcolor = color;
        text.color = tempcolor;
    }

    public void SetTextQlt(TextMeshProUGUI text, string colorStr)
    {
        ColorUtility.TryParseHtmlString(colorStr, out Color color);
        text.enableVertexGradient = false;
        Color tempcolor = color;
        text.color = tempcolor;
    }

    public Color GetQltColor(int qlt)
    {
        ColorUtility.TryParseHtmlString(QualityColors[qlt - 1], out Color color); 
        return color;
    }

    //public override void InitController()
    //{
    //    base.InitController();
    //    SyncAllPower();
    //}

    private void FreshPower(List<SoulGearEntity> soulGears)
    { 
        for (int i = 0; i < soulGears.Count; i++)
        {
            Dictionary<int, long> roleAttrs = DataCenter.RoleData.GetRoleAttrs();
            SoulGearEntity soulGear = soulGears[i];
            Dictionary<int, int> dic = soulGear.GetAttri();
            foreach (int id in dic.Keys)
            {
                if (!roleAttrs.ContainsKey(id))
                    roleAttrs.Add(id, dic[id]);
                else
                    roleAttrs[id] = roleAttrs[id] + dic[id];
                
            }
            long power = BattleCalcUtils.GetPower(roleAttrs);
            long addPower = power - DataCenter.RoleData.Power;
            soulGear.SetPower(addPower);
        }
    }

    public void SyncAllPower(float delayLoad = 3f)
    {
        List<SoulGearEntity> soulGears = DataCenter.SoulGearData.SoulGears;
        this.FreshPower(soulGears);
        DataCenter.SoulGearData.CheckRed();
    }

    //获取属性区间的属性
    public int[] GetDinoSoulRandom(int id,int attrId)
    {
        if(cacheDinoSoulRandom.TryGetValue(id,out var datas))
        {
            if(datas.TryGetValue(attrId,out int[] attData))
                return attData;
            DinoSoulRandomAttrCfg randomAttrCfg = ConfigCenter.DinoSoulRandomAttrCfgColl.GetDataById(id);
            for(int i=0;i< randomAttrCfg.RandomAttr.Count;i++)
            {
                List<int> attrData = randomAttrCfg.RandomAttr[i];
                int aId = attrData[0];
                if (aId != attrId)
                    continue;
                attData = new int[] { attrData[1], attrData[2] };
                datas.Add(attrId,attData);
                return attData;
            }
            //这里是出错了。
            return new int[] { 0,100 };
        }
        else
        {
            DinoSoulRandomAttrCfg randomAttrCfg = ConfigCenter.DinoSoulRandomAttrCfgColl.GetDataById(id);
            Dictionary<int, int[]> attrDatas = new Dictionary<int, int[]>();
            cacheDinoSoulRandom.Add(id, attrDatas);
            for (int i = 0; i < randomAttrCfg.RandomAttr.Count; i++)
            {
                List<int> attrData = randomAttrCfg.RandomAttr[i];
                int aId = attrData[0];
                if (aId != attrId)
                    continue;
                int[] attData = new int[] { attrData[1], attrData[2] };
                attrDatas.Add(attrId, attData);
                return attData;
            }
            //这里是出错了。
            return new int[] { 0, 100 };
        }
    }
}
