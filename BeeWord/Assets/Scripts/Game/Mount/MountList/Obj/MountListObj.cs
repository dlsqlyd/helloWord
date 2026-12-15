using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using Google.Protobuf;
using System.Linq;
using System.Collections.Generic;
namespace Slot.Game
{
	public class MountListObj : MountListObjBase
	{
        public CommonResObj commonRes;
        public CommonRes2Obj commonRes2;
        public MountItemObj mountItem;
        public MountSpineObj mountSpine;
        public RectTransform rectScroll;
        private int id;
        public override void Init()
        {
            base.Init();
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
        }
        public override void Refresh()
        {
            int id = DataCenter.MountData.MountEntity.Id;
            SetData(id);
        }

        private List<MountsCfg> GetSort()
        {
            var mountDatas = ConfigCenter.MountsCfgColl.DataItems.ToList();
            mountDatas.Sort((a,b)=>
            {
                //可以解锁
                bool aCanUnlock = DataCenter.MountData.IsUnlockCase(a.Id) == 0 && !DataCenter.MountData.IsUnlock(a.Id);
                bool bCanUnlock = DataCenter.MountData.IsUnlockCase(b.Id) == 0 && !DataCenter.MountData.IsUnlock(b.Id);
                if (aCanUnlock || bCanUnlock)
                {
                    if (aCanUnlock && bCanUnlock)
                    {
                        if (a.MountsQut == b.MountsQut)
                        { 
                            return b.Id - a.Id;
                        }
                        return b.MountsQut - a.MountsQut;
                    }
                    return aCanUnlock ? -1 : 1;
                }
                //已经解锁
                bool aUnlock = DataCenter.MountData.IsUnlock(a.Id);
                bool bUnlock = DataCenter.MountData.IsUnlock(b.Id);
                if (aUnlock || bUnlock)
                {
                    if (aUnlock && bUnlock)
                    {

                        if (a.MountsQut == b.MountsQut)
                        {
                            return b.Id - a.Id;
                        }
                        return b.MountsQut - a.MountsQut;
                    }
                    return aUnlock ? -1 : 1;
                }
                //未解锁
                if (!aUnlock || !bUnlock)
                {
                    if (!aUnlock && !bUnlock)
                    {

                        if (a.MountsQut == b.MountsQut)
                        {
                            return b.Id - a.Id;
                        }
                        return b.MountsQut - a.MountsQut;
                    }
                    return !aUnlock ? -1 : 1;
                }
                return a.Id - b.Id;
            });
            return mountDatas;
        }

        private void SetData(int id,bool isUnlock = false)
        {
            this.id = id;
            var mountDatas = ConfigCenter.MountsCfgColl.DataItems;//GetSort();
            for (int i = 0; i < mountDatas.Count; i++)
            {
                MountItemObj itemObj;
                MountsCfg cfg = mountDatas[i];
                if (i >= e_contentRtf.childCount)
                    itemObj = GameObject.Instantiate(mountItem, e_contentRtf);
                else
                    itemObj = e_contentRtf.GetChild(i).GetComponent<MountItemObj>();
                itemObj.SetBaseUI(this.baseUI);
                itemObj.Init();
                itemObj.SetData(cfg.Id);
                itemObj.SetClick(MountItemClick);
                itemObj.Select(cfg.Id == id);
                if (isUnlock && cfg.Id == id)
                    itemObj.ShowEffect();
                else
                    itemObj.HideEffect();
            }
            e_infoTxt.text = ConfigCenter.GetGlobalString("ConfMountsText12"); 
            //竞技场数据 
            MountsCfg mountsCfg = ConfigCenter.MountsCfgColl.GetDataById(id);
            if(mountsCfg.AddAttri == null)
            {
                e_attrTxt.gameObject.SetActive(false);
            }
            else
            {
                e_attrTxt.gameObject.SetActive(true);
                int attrId = mountsCfg.AddAttri[0].Id;
                AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
                AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
                string attrMsg = ConfigCenter.GetGlobalString("ConfMountsText7", languageCfg.AttribName +"+"+ (attributesCfg.AttribType == 1 ? mountsCfg.AddAttri[0].Count.ToString() : $"{mountsCfg.AddAttri[0].Count / 10f}%"));
                e_attrTxt.text = ConfigCenter.GetGlobalString("ConfMountsText16", attrMsg);
            }
            //设置获取方式
            string getMsg;
            if (mountsCfg.UnlockCondition != null)
            {
                ItemLanguageCfg languageCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(mountsCfg.UnlockCondition[0].Id);
                getMsg = ConfigCenter.GetGlobalString(mountsCfg.MountsGet, languageCfg.Name);
            }
            else if (mountsCfg.UnlockCondition2 != 0)
                getMsg = ConfigCenter.GetGlobalString(mountsCfg.MountsGet, mountsCfg.UnlockCondition2);
            else if (mountsCfg.UnlockCondition3 != 0)
                getMsg = ConfigCenter.GetGlobalString(mountsCfg.MountsGet, mountsCfg.UnlockCondition3);
            else
                getMsg = ConfigCenter.GetGlobalString(mountsCfg.MountsGet);
            e_getMountTxt.text = ConfigCenter.GetGlobalString("ConfMountsText17", getMsg);
            //
            GameUtils.SetGreyText(e_mountTxt, false);
            GameUtils.SetGrey(e_mountBtn.GetComponent<Image>(),false);
            if (DataCenter.MountData.IsUnlock(id))
            { 
                e_mountTxt.text = ConfigCenter.GetGlobalString("ConfMountsText15");
                if (DataCenter.MountData.MountEntity.Id == id)
                {
                    GameUtils.SetGreyText(e_mountTxt,true);
                    GameUtils.SetGrey(e_mountBtn.GetComponent<Image>());
                }
                else
                {
                    e_mountTxt.text = ConfigCenter.GetGlobalString("ConfMountsText14");
                }
                commonRes2.gameObject.SetActive(false);
                commonRes.gameObject.SetActive(false);
            }
            else
            {
                e_mountTxt.text = ConfigCenter.GetGlobalString("ConfSkill17");
                //未解锁条件？ 
                commonRes.gameObject.SetActive(mountsCfg.UnlockCondition != null);
                commonRes2.gameObject.SetActive(mountsCfg.UnlockCondition != null);
                int unlockIndex = DataCenter.MountData.IsUnlockCase(id);
                if (unlockIndex != 0)
                {
                    GameUtils.SetGreyText(e_mountTxt, true);
                    GameUtils.SetGrey(e_mountBtn.GetComponent<Image>());
                } 
                if (mountsCfg.UnlockCondition != null)
                {
                    commonRes.SetData(mountsCfg.UnlockCondition[0].Id);
                    commonRes2.SetData(mountsCfg.UnlockCondition[0].Id, mountsCfg.UnlockCondition[0].Count);
                }
                else if (mountsCfg.UnlockCondition2 != 0)
                { 
                }
                else if (mountsCfg.UnlockCondition3 != 0)
                { 
                }
            }
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUnlockMount, HandleUnlockMount);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUnlockMount, HandleUnlockMount);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        }

        private void HandleItemNumChange(int itemId)
        {
            var mounts = ConfigCenter.MountsCfgColl.DataItems;
            foreach (var mount in mounts)
            {
                if (mount.UnlockCondition == null)
                    continue;
                if (mount.UnlockCondition[0].Id == itemId)
                {
                    SetData(id);
                    break;
                }
            }
        }

        private void HandleWearMount(IMessage message)
        {
            RspWearMount data = message as RspWearMount;
            if (data.Status != 0)
            { 
                return;
            }
            SetData(id);
        }

        private void HandleUnlockMount(IMessage message)
        {
            RspUnlockMount data = message as RspUnlockMount;
            if (data.Status != 0)
            { 
                return;
            }
            SetData(id,true);
        }

        private void MountItemClick(int id)
        {
            SetData(id);
            MountsCfg mountsCfg = ConfigCenter.MountsCfgColl.GetDataById(id);
            mountSpine.SetSpine(mountsCfg);
        }

        protected override void OnMountBtn()
        {
            //穿戴
            if (DataCenter.MountData.IsUnlock(id))
            {
                if(id == DataCenter.MountData.MountEntity.Id)
                {
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfMountsText15"));
                    return;
                }
                MountController.Instance.SendWearMount(id);
                return;
            }
            //判断解锁条件
            int unlockIndex = DataCenter.MountData.IsUnlockCase(id);
            if(unlockIndex != 0)
            {
                return;
            }
            MountController.Instance.SendUnlockMount(id);
        }
    }
}
