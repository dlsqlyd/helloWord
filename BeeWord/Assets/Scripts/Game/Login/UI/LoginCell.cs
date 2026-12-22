#if false  // [disabled] Config/Proto/Data 已删除，登录界面整体注解
using System;
using Slot.Data;
using SP.Framework;
using TMPro;
using UnityEngine.UI;
using UnityEngine;
using Slot.Config;

namespace Slot.Game
{
    public class LoginCell : BaseCell
    {
        public Image stateImg;
        public CircleImage headImg;
        public TextMeshProUGUI serverName;
        public TextMeshProUGUI serverState;
        public TextMeshProUGUI lv;
        public GameObject headGo;
        public GameObject selectGo;
        public UIClickEvent selectBtn;
        public TextMeshProUGUI name;
        private int curSid;

        public void Init(Action action)
        {
            selectBtn.AddClickListener(() =>
            {
                DataCenter.LoginData.CurrentServerId = curSid;
                action?.Invoke();
            });
        }

#if BEEWORD_DH_ONLINE
        public void Refresh(DH.NativeCore.Server data, DH.NativeCore.RoleDigest roleData)
        {
            RefreshSever(data);
            RefreshInfo(roleData);
        }
#endif

#if BEEWORD_DH_ONLINE
        private void RefreshSever(DH.NativeCore.Server data)
        {
            if (data != null)
            {
                curSid = data.sid;
                serverName.text = data.name;
                LoginController.Instance.SetServerStatusText(data.status, serverState);
                string sprite = LoginController.Instance.GetServerStatusSprite(data.status);
                baseUI.SetImageSprite(stateImg, GameConst.ImageLoginPath, sprite);

                if (curSid == DataCenter.LoginData.GetCurrentServerItem().sid)
                {
                    selectGo.SetActive(true);
                }
                else
                {
                    selectGo.SetActive(false);
                }
            }
        }
#endif

#if BEEWORD_DH_ONLINE
        private void RefreshInfo(DH.NativeCore.RoleDigest data)
        {
            if (GameUtils.IsNull(data))
            {
                headGo?.SetActive(false);
            }
            else
            {
                headGo?.SetActive(true);
                name.text = data.name;
                lv.text = "Lv." + data.lv.ToString();
                //加载头像
                // HeadIconCfg iconCfg = ConfigCenter.HeadIconCfgColl.GetDataById(data.logo);
                // GameUtils.SetHeadIcon(baseUI, headImg, iconCfg.HeadIcon);
              
                // baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, iconCfg?.HeadIcon);
            } 
        }
#endif
    }
}
#endif  // [disabled]
