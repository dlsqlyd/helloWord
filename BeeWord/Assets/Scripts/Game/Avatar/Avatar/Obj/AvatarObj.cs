#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine.UI;
using Qd.Proto;

namespace Slot.Game
{
	public class AvatarObj : UIObject
    {
        public UIClickEvent avatarBtn;
        public Image iconImg;

        // public TextMeshProUGUI cdTimeTxt;
        
        public Action ClickCall;
		private bool bShowTime;
        private int headId;
        private int roleId = 0;

        public override void Init()
        {
            base.Init();
            
            avatarBtn.AddClickListener(OnAvatarBtn);
        }

        public override void Refresh()
        {
            // cdTimeTxt.gameObject.SetActive(false);
            // var cfg = ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo);
            // baseUI.SetImageSprite(iconImg, GameConst.IconItemPath, cfg.HeadIcon);
        }

        public void Refresh(AvatarDataEntity entity, bool showTime = false)
        {
            // Refresh(entity.Cfg, showTime, entity.Cd);
            RefreshIcon(entity.Cfg);
        }

        public void Refresh(int headCfgId, bool showTime = false)
        {
            HeadIconCfg headCfg = null;
            if(headCfgId == 0)
                headCfg = ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo);
            else
                headCfg = ConfigCenter.HeadIconCfgColl.GetDataById(headCfgId);
            if(headCfg == null)
            {
                RELog.LogError("头像id错误:"+headCfgId);
                return;
            }
            RefreshIcon(headCfg);
        }


        public void Refresh(CampDigestDetail detail, bool showTime = false)
        {
            
            HeadIconCfg headCfg = null;
            PlayerInfoEntity playerInfo = DataCenter.PlayerInfoData.Get(detail.RoleId);
            if (playerInfo == null)
            {
                UnityEngine.Debug.LogWarning("====DataCenter.PlayerInfoData not have  this player ! RoleId = " + detail.RoleId);
                return;
            }
            roleId = detail.RoleId;
            int headCfgId = playerInfo.roleInfo.Avatar;
            if(headCfgId == 0)
                headCfg = ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo);
            else
                headCfg = ConfigCenter.HeadIconCfgColl.GetDataById(headCfgId);
            if(headCfg == null)
            {
                RELog.LogError("头像id错误:"+headCfgId);
                return;
            }
            RefreshIcon(headCfg);
        }

        public void Refresh(HeadIconCfg cfg, bool showTime, long cd)
        {
            headId = cfg.Id;
            bShowTime = showTime;
            RefreshIcon(cfg);
            // cdTimeTxt.gameObject.SetActive(showTime);
            if (showTime) RefreshTime(cd, cfg.HeadTime);
        }

        private void RefreshTime(long cd, long cfgTime)
        {
            // if (cfgTime > 0)
            // {
            //     long time = cd <= 0 ? cfgTime : cd;
            //     cdTimeTxt.text = GameUtils.FormatTime(time);
            // }
        }

        private void RefreshIcon(HeadIconCfg cfg)
        {
            // baseUI.SetImageSprite(iconImg, GameConst.IconHeadPath, cfg.HeadIcon);
            baseUI.SetImageSprite(iconImg, GameConst.IconHeadPath, "head_r_1");
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
        }

        private void HandleTimeTick()
        {
            // if (!bShowTime) return;
            //
            // var entity = DataCenter.AvatarData.GetAvatarEntity(headId);
            // if (entity != null && entity.Cd > 0)
            // {
            //     RefreshTime(entity.Cd, entity.Cfg.HeadTime);
            // }
        }

        private void OnAvatarBtn()
        {
            if(ClickCall != null)
            {
                ClickCall.Invoke();
                return;
            } 
            // if (roleId == 0 || roleId == DataCenter.RoleData.CurRole.Id)
            //     // SettingController.Instance.OpenSettingUI();
            //     return;
            // else
            // {
            //     RoleInfoController.Instance.OpenPlayerInfoUI(roleId);
            // }
        }
    }
}

#endif  // [disabled]
