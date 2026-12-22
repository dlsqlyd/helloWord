#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine.Rendering.Universal;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class SettingController : BaseController<SettingController>
    {
        [Preserve]
        public SettingController() { }
        public const string SettingUIPath = "prefabs/ui/setting/setting_ui.prefab";
        public const string SettingAvatarUIPath = "prefabs/ui/setting/setting_avatar_ui.prefab";
        public const string SettingReNameUIPath = "prefabs/ui/setting/setting_rename_ui.prefab";
        public const string NOISE_KEY = "noise";//噪点
        public bool NoiseStatus =>DataUtils.GetLocalPublicIntData(NOISE_KEY,1) > 0;
        public float NoiseDefault;

        private readonly Dictionary<string, int> serverLanIds = new Dictionary<string, int>()
        {
            { "en", 0},
            { "es", 5},
            { "cn", 1},
            { "ko", 8},
            { "ja", 9},
            { "pt", 11},
            { "zh", 13},
            { "th", 15},
        };

        public override void InitController()
        {
            base.InitController();
            // if (ManagerCenter.UiMgr.volume.profile.TryGet(out FilmGrain filmGrain))
            // {
            //     NoiseDefault = filmGrain.intensity.value;
            // }
        }

        public void OpenSettingUI()
        {
            ManagerCenter.UiMgr.OpenUI<SettingUI>(SettingUIPath);
        }
        
        public void OpenSettingAvatarUI()
        {
            ManagerCenter.UiMgr.OpenUI<SettingAvatarUI>(SettingAvatarUIPath);
        }
        
        public void OpenSettingReNameUI()
        {
            ManagerCenter.UiMgr.OpenUI<SettingRenameUI>(SettingReNameUIPath);
        }

        // public void SendReqRoleInfo(int roleId, bool isShowInfo = false)
        // {
        //     var data = new ReqRoleInfo();
        //     data.RoleId = roleId;
        //     data.IsShowInfo = isShowInfo;
        //     ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRoleInfo, data);
        // }
        
        public void SendSetLang()
        {
            string curLan = ManagerCenter.I18NMgr.CurLanguageName;
            serverLanIds.TryGetValue(curLan, out int lanId);
            var data = new ReqSetLang();
            data.Lang = lanId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSetLang, data);
        }
        
        public void SendChangeName(string name)
        {
            var data = new ReqChangeName();
            data.Name = name;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqChangeName, data);
        }
        
        public void SendChangeHead(int headId)
        {
            var data = new ReqChangeAvatar();
            data.AvatarId = headId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqChangeAvatar, data);
        }
        
        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChangeName, HandleRspChangeName);
            DataEvent.AvatarContainer.AddListener<int>(AvatarEventType.TimeEnd, OnAvatarTimeEnd);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChangeName, HandleRspChangeName);
            DataEvent.AvatarContainer.RemoveListener<int>(AvatarEventType.TimeEnd, OnAvatarTimeEnd);
        }
        
        private void HandleRspChangeName(IMessage message)
        {
            var data = message as RspChangeName;
            if (data.Status != 0)
            {
                if (data.Status == 1)
                {
                    // var str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips50);
                    // ManagerCenter.UiMgr.ShowToast(str);
                    return;
                }
                GameUtils.ShowServerCode(RspGameMsg.RspChangeName, data.Status);
            }
            
        }
        
        private void OnAvatarTimeEnd(int avatarId)
        {
            if (avatarId == DataCenter.RoleData.CurRole.Logo)
            {
                SendChangeHead(1); // 如果正在使用有效期头像，到期后自动切回默认头像
            }
        }
    }
}
#endif  // [disabled]
