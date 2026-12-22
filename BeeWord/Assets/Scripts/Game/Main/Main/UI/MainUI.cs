#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Threading.Tasks;

namespace Slot.Game
{
    public enum MainUITagType
    {
        None = 0,
        Role = 1, // 角色
        Instance = 2, // 副本
        Adventure = 3, // 冒险
        Guild = 4, // 公会
        Shop = 5, // 商城
    }

    public class MainUI : MainUIBase
    {
        public override bool ExitGame => true;
        public override bool FullScreen => true;
        public override bool NeedRelease => false;
        public Transform guideFinger;

        private readonly List<int> instanceFunctions = new List<int>() { (int)FunctionType.Arena }; // 副本功能子模块

        private Dictionary<MainUITagType, UIObject> loadedObjs;
        private UIObject selectUIObject;
        
        private long lastPower;
        private Color _selectedTabColor;
        private Color _unselectedTabColor;

        public override void Init()
        {
            base.Init();
            AdaptUI();
            loadedObjs = new Dictionary<MainUITagType, UIObject>();
            ColorUtility.TryParseHtmlString("#FBFDFF", out _selectedTabColor);
            ColorUtility.TryParseHtmlString("#D4DCE5", out _unselectedTabColor);
            RefreshTabAppearance(e_guildIconImg, e_guildTxt, false);
            RefreshTabAppearance(e_shopIconImg, e_shopTxt, false);
        }

        private void AdaptUI()
        {
            float bottomeSafeWidth = GameUtils.GetSafeBottomInset();
            float w = e_tabNodesRtf.sizeDelta.x;
            w -= bottomeSafeWidth;
            e_tabNodesRtf.sizeDelta = new Vector2(w, e_tabNodesRtf.sizeDelta.y);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_tabNodesRtf);
        }

        public override void Refresh()
        {
            lastPower = DataCenter.RoleData.Power;
            RefreshTexts();
            FunctionOpenController.Instance.CheckAndShowFunctionUI(); // 检测是否有打开功能解锁的处理 
            //不在引导中才弹首充，避免引导流程被打断，延迟一点，避免引导程序还没走
            RETime.Instance.CreateSchedule(() =>
            {
                if (!GuideController.Instance.InGuide)
                {
                    FirstTopUpController.Instance.CheckAndOpenFirstTopUpUI();
                }
            }, 1f);

            RefreshRoleBtn();
            e_adventureLockGo.SetActive(!GameUtils.CheckModuleIsOpen(FunctionType.Adventure));
            RefreshInstanceBtn();
            OnClickTagBtn(MainUITagType.Adventure, forceRefresh: true);
        }

        private void RefreshTexts()
        {
            e_roleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips1);
            e_instanceTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips2);
            e_guildTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips5);
            e_shopTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips6);
            e_adventureTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips3);
        }

        private void RefreshRoleBtn()
        {
            e_roleLockGo.SetActive(!EquipController.Instance.IsHeroEquipOpen);
        }

        private void RefreshInstanceBtn()
        {
            bool isUnLock = false;
            for (int i = 0; i < instanceFunctions.Count; i++)
            {
                int id = (int)instanceFunctions[i];
                isUnLock = GameUtils.CheckModuleIsOpen(id);
                if (isUnLock) break;
            }

            e_instanceLockGo.SetActive(!isUnLock);
        }

        private void OnClickTagBtn(MainUITagType tagType, int param1 = 0, int param2 = 0, bool forceRefresh = false)
        {
            if (!forceRefresh && MainController.Instance.CurTag == tagType)
            {
                return;
            }

            bool isUnLock = CheckUnLock(tagType, true);
            if (!isUnLock) return;

            MainController.Instance.CurTag = tagType;
            e_tabNodesRtf.gameObject.SetActive(true);
            e_instanceSelectGo.SetActive(tagType == MainUITagType.Instance);
            e_adventureSelectGo.SetActive(tagType == MainUITagType.Adventure);
            e_roleSelectGo.SetActive(tagType == MainUITagType.Role);
            RefreshTabAppearance(e_roleIconImg, e_roleTxt, tagType == MainUITagType.Role);
            RefreshTabAppearance(e_instanceIconImg, e_instanceTxt, tagType == MainUITagType.Instance);
            RefreshTabAppearance(e_adventureIconImg, e_adventureTxt, tagType == MainUITagType.Adventure);

            RefreshObj(tagType, param1, param2);
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.ChangedTag, tagType);
        }

        private void RefreshTabAppearance(Image icon, TextMeshProUGUI text, bool isSelected)
        {
            Vector3 scale = Vector3.one * (isSelected ? 1.2f : 1f);
            icon.rectTransform.localScale = scale;
            text.rectTransform.localScale = scale;
            text.color = isSelected ? _selectedTabColor : _unselectedTabColor;
        }

        private bool CheckUnLock(MainUITagType btnType, bool showTips)
        {
            switch (btnType)
            {
                case MainUITagType.Instance:
                    {
                        int lockId = 0;
                        int lockStage = 99999;
                        bool isUnLock = false;
                        for (int i = 0; i < instanceFunctions.Count; i++)
                        {
                            int id = (int)instanceFunctions[i];
                            var cfg = ConfigCenter.FunctionOpenCfgColl.GetDataById(id);
                            isUnLock = GameUtils.CheckModuleIsOpen(id, false);
                            if (isUnLock) break;

                            if (lockStage > cfg.Stage)
                            {
                                lockStage = cfg.Stage;
                                lockId = id;
                            }
                        }

                        if (!isUnLock)
                        {
                            return GameUtils.CheckModuleIsOpen(lockId, showTips);
                        }

                        return true;
                    }
                case MainUITagType.Role:
                    return GameUtils.CheckModuleIsOpen(EquipController.HeroEquipFunctionId, showTips);
                case MainUITagType.Adventure:
                    return true;
                default:
                    return false;
            }
        }

        private async void RefreshObj(MainUITagType tag, int param1, int param2)
        {
            var curObj = await LoadUIObj(tag);
            if (curObj == null || MainController.Instance.CurTag != tag)
                return;
            if (selectUIObject != null && selectUIObject != curObj)
            {
                selectUIObject.gameObject.SetActive(false);
                selectUIObject.OnClose();
            }

            curObj.gameObject.SetActive(true);
            curObj.Param1 = param1;
            curObj.Param2 = param2;
            curObj.RefreshContent();

            selectUIObject = curObj;
        }

        private async Task<UIObject> LoadUIObj(MainUITagType tag)
        {
            if (loadedObjs.TryGetValue(tag, out var obj))
            {
                return obj;
            }

            string path = string.Empty;
            switch (tag)
            {
                case MainUITagType.Role:
                    path = "prefabs/ui/equip/equip_hero_obj.prefab";
                    break;
                case MainUITagType.Instance:
                    path = "prefabs/ui/instance/instance_main_obj.prefab";
                    break;
                case MainUITagType.Adventure:
                    path = "prefabs/ui/adventure/adventure_battle_main_obj.prefab";
                    break;
            }

            obj = await LoadUIObject<UIObject>(path, e_objsNodeRtf);
            if (!loadedObjs.ContainsKey(tag))
            {
                loadedObjs.Add(tag, obj);
            }
            return obj;
        }

        public void SetTabNodesVisible(bool visible)
        {
            // 切走后冒险页仍会收到战斗事件，底栏要保持可见
            e_tabNodesRtf.gameObject.SetActive(MainController.Instance.CurTag != MainUITagType.Adventure || visible);
        }

        protected override void OnInstanceBtn()
        {
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips8));
        }

        protected override void OnAdventureBtn()
        {
            OnClickTagBtn(MainUITagType.Adventure);
        }

        protected override void OnRoleBtn()
        {
            OnClickTagBtn(MainUITagType.Role);
        }

        protected override void OnGuildBtn()
        {
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips8));
        }

        protected override void OnShopBtn()
        {
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips8));
        }

        public override void InitEventListener()
        {
            DataEvent.RedPointContainer.AddListener<RedPointData>(RPListenerId.MainUIHeroEquipUp, HandleHeroEquipUp);
            DataCenter.RedPointData.AddListenerId(RPListenerId.MainUIHeroEquipUp, RPLiftType.RealTime);
            DataEvent.GuideContainer.AddListener<string>(GuideEventType.NotForceGuide, HandleNotForceGuide);
            GameEvent.MainUIContainer.AddListener<MainUITagType, int, int>(MainUIType.SwitchTag, HandleSwitchTag);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
        }

        public override void RemoveEventListener()
        {
            DataEvent.RedPointContainer.RemoveListener<RedPointData>(RPListenerId.MainUIHeroEquipUp, HandleHeroEquipUp);
            e_heroEquipUpImg.gameObject.SetActive(false);
            DataEvent.GuideContainer.RemoveListener<string>(GuideEventType.NotForceGuide, HandleNotForceGuide);
            GameEvent.MainUIContainer.RemoveListener<MainUITagType, int, int>(MainUIType.SwitchTag, HandleSwitchTag);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
        }
        private void HandleHeroEquipUp(RedPointData data)
        {
            e_heroEquipUpImg.gameObject.SetActive(data.TotalNum > 0);
        }

        private void HandleSyncCampDigest(IMessage message)
        {
            var data = message as RspSyncCampDigest;
            if (data.Status != 0) return;
            long nowPower = DataCenter.RoleData.Power;
            long showPower = nowPower - lastPower;
            lastPower = nowPower;
            if (showPower > 0)
            {
                ManagerCenter.UiMgr.ShowPower(showPower, this);
            }
        }

        private void HandleNotForceGuide(string functionPath)
        {
            var targetTransform = transform.Find(functionPath);
            if (targetTransform == null)
            {
                RELog.LogError($"[MainUI] 找不到目标UI: {functionPath}");
                return;
            }
            guideFinger.position = targetTransform.position;
            guideFinger.localScale = Vector3.one;
        }

        private void HandleSwitchTag(MainUITagType tag, int param1, int param2)
        {
            OnClickTagBtn(tag, param1, param2, true);
        }

        private void HandleSettleMainLevel(IMessage message)
        {
            var data = message as RspSettleMainLevel;
            if (data.Status != 0) return;
            RefreshInstanceBtn();
            RefreshRoleBtn();
        }

        private void Update()
        {
            // 点击屏幕任意位置都能隐藏引导手指
            if (Input.GetMouseButtonDown(0) && guideFinger.localScale != Vector3.zero)
            {
                guideFinger.localScale = Vector3.zero;
            }
        }
    }
}

#endif  // [disabled]
