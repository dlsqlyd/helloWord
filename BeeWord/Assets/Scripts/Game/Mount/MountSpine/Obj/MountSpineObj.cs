using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Spine.Unity;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class MountSpineObj : MountSpineObjBase
	{
		public SkeletonGraphic spineGraphic;
		public void SetData(MountEntity mountEntity)
		{ 
			e_lvStarTxt.text = mountEntity.GetLVName(isMaxLv:true);
            SetSpine(mountEntity.Cfg);
        }

        public void SetSpine(MountsCfg cfg)
        {
            spineGraphic.SetSkins(new string[] { $"mount/{cfg.MountsSpine}" });
            GameUtils.SetTmpTextQltColor(e_nameTxt, cfg.MountsQut);
        }

        public void SetLvShow(bool show)
        {
            this.e_lvStarTxt.gameObject.SetActive(show);
        }

        public override void InitEventListener()
        { 
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
        }

        public override void RemoveEventListener()
        { 
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
        }

        private void HandleUpStarMount(IMessage message)
        {
            RspUpStageMount data = message as RspUpStageMount;
            if (data.Status != 0)
                return;
            MountEntity mount = DataCenter.MountData.MountEntity;
            SetData(mount);
        }

        private void HandleUpLvMount(IMessage message)
        {
            RspUpLvMount data = message as RspUpLvMount;
            if (data.Status != 0)
                return;
            MountEntity mount = DataCenter.MountData.MountEntity;
            SetData(mount);
        }
    }
}
