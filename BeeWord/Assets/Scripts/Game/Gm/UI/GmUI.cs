#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using DHFramework;
using SP.Framework;
using Slot.Data;
using Qd.Proto;
using Google.Protobuf;
using TMPro;
using UnityEngine;
using DHFramework.Json;
using System;
using SP.Base;
using BGame.Battle;

namespace Slot.Game
{
    public class GmUI : BaseUI
    {
        public UIClickEvent simulateButton;
        public TextMeshProUGUI simulateButtonText;
        public UIClickEvent reloginButton;
        public REScrollRectGrid scrollRect;
        public UIClickEvent guideBtn;
        public UIClickEvent localSkinBtn;
        public UIClickEvent guideClick;
        public UIClickEvent goPVEBtnClick;
        public TextMeshProUGUI guideTxt;
        public UIClickEvent battleGmBtn;

        public override void InitEventListener()
        {
            guideClick.AddClickListener(OnGuideClick);
            simulateButton.AddClickListener(() =>
            {
                var simulate = DataCenter.GmData.SimulateEnvironment;
                PlayerPrefs.SetInt("simulate_environment", simulate ? 0 : 1);
                PlayerPrefs.Save();
                RefreshSimulateButtonText();
            });

            reloginButton.AddClickListener(() =>
            {
                // var chatUI = GameObject.Find("chat_menu_var(Clone)");
                // DHLog.Debug($"[GmUI] check chatUI is null? {chatUI == null}");

                // var refContent = GameObject.Find("chat_menu_var(Clone)/Content/OtherRefContent");
                // if (refContent)
                // {
                //     var tmpText = refContent.GetComponent<TextMeshProUGUI>();
                //     DHLog.Debug($"[GmUI] check OtherRefContent tmpText shared mat? {tmpText.fontSharedMaterial == null}");
                // }

                // ManagerCenter.NetMgr.GoLoginUI();
                //todo 临时测试代码
                CloseUI();
            });

            guideBtn.AddClickListener(JumpAllGuide);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGm, HandleGm); 
            localSkinBtn.AddClickListener(OnLoadLocalSkin);
            goPVEBtnClick.AddClickListener(OnGoPVEBtnClick);
            battleGmBtn.AddClickListener(OnBattleGmBtnClick);
        }

        private void OnBattleGmBtnClick()
        {        
            GmController.Instance.OpenBattleGmUI();
        }

        private void OnGoPVEBtnClick()
        {
            // BattleController.Instance.GoPVEBattle();

            
        }

        private void OnGuideClick()
        {
            bool isGuide = GuideController.Instance.IsEnableGuide;
            DataUtils.SetLocalPublicIntData(GuideController.EnableGuideKey, isGuide ? 0 : 1);
            ReFreshGuide();
        }

        private void OnLoadLocalSkin()
        {
            TextAsset t = Resources.Load<TextAsset>("localskin");
            string s = t.text;
            RELog.Log(s);
            GmSkinEntity localJsonData = DHUtility.Json.ToObject<GmSkinEntity>(s);
            DataEvent.GMContainer.TriggerEvent(GMEventDataType.UseLocalSkin, localJsonData);
            GameUtils.ShowToast("加载本地皮肤成功");
            CloseUI();
            // BattleDataManager.Instance.SetIsInSampleBattle(!BattleDataManager.Instance.IsInSampleBattle);
        }

        private void JumpAllGuide()
        {
        }

        public override void Init()
        {
            scrollRect.SetOnInstantiateCellAction(OnInstantiateCell);
            scrollRect.SetRefreshAction(OnRefreshCell); 
        }

        public override void Refresh()
        {
            scrollRect.RefillCells(DataCenter.GmData.gmList.Count);
            RefreshSimulateButtonText();
            ReFreshGuide();
        }

        private void ReFreshGuide()
        {
            bool isGuide = GuideController.Instance.IsEnableGuide;
            guideTxt.text = isGuide ? "引导已启用" : "引导未启用"; 
        }

        private void OnInstantiateCell(BaseCell baseCell)
        {
            var gmCell = baseCell as GmCell;
            gmCell.btn.AddClickListener(() =>
            {
                var gm = DataCenter.GmData.gmList[gmCell.dataIndex];
                if (gm.gmType == GMType.GetTimeStamp)
                {
                    GetCurServeTime();
                }
                else
                    GmController.Instance.OpenGmSendUi(gmCell.dataIndex);
            });
        }

        private void OnRefreshCell(int dataIndex, BaseCell baseCell)
        {
            var gmCell = baseCell as GmCell;
            gmCell.Refresh();
        }

        private void HandleGm(IMessage message)
        {
            var data = message as RspGm;
            if (data.Status == 0 )
            {
                if(data.Type == GMType.GetTimeStamp)
                {
                    if (data.ExtData != "")
                    {
                        var str = DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(data.ExtData) * 1000).DateTime.ToLocalTime().ToString(); ;
                        var param = new MessageBoxParam(str);
                        ManagerCenter.UiMgr.ShowMessageBox(param);
                    }
                } 
            }
            CloseUI();
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGm, HandleGm);
        }

        private void RefreshSimulateButtonText()
        {
            var simulate = DataCenter.GmData.SimulateEnvironment;
            simulateButtonText.text = simulate ? "关闭模拟登录支付" : "打开模拟登录支付";
        }

        private void GetCurServeTime()
        {
            GmController.Instance.SendGm(GMType.GetTimeStamp, string.Empty);
        }
    }
}
#endif  // [disabled]
