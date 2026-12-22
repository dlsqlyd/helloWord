#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class MainMountObj : MainMountObjBase
	{
        public bool IsPrew = false;
		private UIClickEvent uIClickEvent;
        private MountEntity mountEntity;
        public override void Init()
        {
            uIClickEvent = gameObject.GetComponent<UIClickEvent>();
            uIClickEvent.AddClickListener(OnClick);
            e_lvTxt.text = "";
        }

        public override void Refresh()
        {
            mountEntity = DataCenter.MountData.MountEntity;
            SetData(mountEntity);

        }

        public void SetData(MountEntity mount)
        {
            this.mountEntity = mount;
            if (mountEntity != null)
            {
                e_lvTxt.text = mountEntity.GetLVName(isMaxLv:true);
                baseUI.SetImageSprite(e_qltImg, GameConst.ImageEquipPath, $"equip_d{mountEntity.Cfg.MountsQut}");
                baseUI.SetImageSprite(e_iconImg, GameConst.IconMountPath, mountEntity.Cfg.MountsPic);
            }
            else
            {
                baseUI.SetImageSprite(e_qltImg, GameConst.ImageCommonPath, "battle_alpha");
                baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "battle_alpha");
            }
            e_lvTxt.gameObject.CheckSetActive(mountEntity != null);
            bool isUnlock = /*FunctionOpenController.Instance.IsUnlock(Slot.Config.FunctionType.Mount,false) ||*/ IsPrew;
            e_lockGo.SetActive(!isUnlock || this.mountEntity == null);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
        }

        private void HandleWearMount(IMessage message)
        {
            RspWearMount data = message as RspWearMount;
            if (data.Status != 0)
            { 
                return;
            }
            Refresh();
        }

        private void HandleUpLvMount(IMessage message)
        {
            RspUpLvMount data = message as RspUpLvMount;
            if (data.Status != 0)
            { 
                return;
            }
            Refresh();
        }

        private void HandleUpStarMount(IMessage message)
        {
            RspUpStageMount data = message as RspUpStageMount;
            if (data.Status != 0)
            { 
                return;
            }
            Refresh();
        }

        private void OnClick()
        { 
            if (IsPrew)
            {
                if (this.mountEntity == null)
                {
                    return;
                }
                MountController.Instance.OpenMountInfoUI(IsPrew, mountEntity);
                return;
            }
         /*   if (!FunctionOpenController.Instance.IsUnlock(Slot.Config.FunctionType.Mount))
                return;*/
            if (this.mountEntity == null)
            {
                return;
            }
            MountController.Instance.OpenMountInfoUI(IsPrew, mountEntity);
        }
    }
}

#endif  // [disabled]
