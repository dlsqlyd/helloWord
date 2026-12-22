#if false  // [disabled] Config/Proto/Data 已删除，登录界面整体注解
using Slot.Config;
using Slot.Data;
using SP.Framework;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

namespace Slot.Game
{
    public class LoginUISelectSeverObj : UIObject
    {
        enum SelectType
        {
            register, //已有角色
            all, //全部角色
        }

        public TextMeshProUGUI titleTxt;
        public TextMeshProUGUI state1Txt;
        public TextMeshProUGUI state2Txt;
        public TextMeshProUGUI state3Txt;
        public TextMeshProUGUI state4Txt;
        public TextMeshProUGUI tab1Txt;
        public TextMeshProUGUI tab2Txt;
        public Image tab1SelectImg;
        public Image tab2SelectImg;
        public UIClickEvent closeBtn;
        public UIClickEvent tab1Btn;
        public UIClickEvent tab2Btn;
        public REScrollRectCommon severCom;
        public TextMeshProUGUI e_noRoleTxt;
        private SelectType type;

        public override void Init()
        {
            closeBtn.AddClickListener(() => gameObject.SetActive(false));
            tab1Btn.AddClickListener(OnTab1Click);
            tab2Btn.AddClickListener(OnTab2Click);
            severCom.SetOnInstantiateCellAction(OnInit);
            severCom.SetRefreshAction(OnRefresh);

            gameObject.SetActive(false);
        }

        private void OnTab1Click()
        {
            type = SelectType.register;
            tab1SelectImg.gameObject.SetActive(true);
            tab2SelectImg.gameObject.SetActive(false);
            ColorUtility.TryParseHtmlString("#263647", out Color color);
            tab1Txt.color = color;
            ColorUtility.TryParseHtmlString("#99A5B4", out color);
            tab2Txt.color = color;
            severCom.RefillCells(DataCenter.LoginData.GetRoleTotalCount());
            e_noRoleTxt.gameObject.SetActive(DataCenter.LoginData.ServerRoleIdList.Count == 0 && type == SelectType.register);
        }

        private void OnTab2Click()
        {
            type = SelectType.all;
            tab1SelectImg.gameObject.SetActive(false);
            tab2SelectImg.gameObject.SetActive(true);
            ColorUtility.TryParseHtmlString("#263647", out Color color);
            tab2Txt.color = color;
            ColorUtility.TryParseHtmlString("#99A5B4", out color);
            tab1Txt.color = color;
            severCom.RefillCells(DataCenter.LoginData.GetServerTotalCount());
            e_noRoleTxt.gameObject.SetActive(DataCenter.LoginData.ServerRoleIdList.Count == 0 && type == SelectType.register);
        }

        private void OnInit(BaseCell baseCell)
        {
            var cell = baseCell as LoginCell;
            cell.SetParentUI(baseUI);
            cell.Init(() =>
            {
                gameObject.SetActive(false);
                //severCom.RefreshAll()
            });
        }

        private void OnRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as LoginCell;
            if (type == SelectType.all)
            {
                if (idx >= DataCenter.LoginData.ServerIdList.Count)
                {
                    cell.gameObject.SetActive(false);
                    return;
                }
                cell.gameObject.SetActive(true);
                var sid = DataCenter.LoginData.ServerIdList[idx];
#if BEEWORD_DH_ONLINE
                cell.Refresh(DataCenter.LoginData.GetServerDate(sid), DataCenter.LoginData.GetServerRoleDate(sid));
#endif
            }
            else
            {
                if (idx >= DataCenter.LoginData.ServerRoleIdList.Count)
                {
                cell.gameObject.SetActive(false);
                return;
                }
                cell.gameObject.SetActive(true);
                var sid = DataCenter.LoginData.ServerRoleIdList[idx];
#if BEEWORD_DH_ONLINE
                cell.Refresh(DataCenter.LoginData.GetServerDate(sid), DataCenter.LoginData.GetServerRoleDate(sid));
#endif
            }
        }

        public override void Refresh()
        {
#if UNITY_WEBGL || WECHAT_MINI
            titleTxt.text = "选服";
            state1Txt.text = "流畅";
            state2Txt.text = "拥挤";
            state3Txt.text = "爆满";
            state4Txt.text = "维护";
            tab1Txt.text = "已有角色";
            tab2Txt.text = "所有服务器";
            e_noRoleTxt.text = "当前暂无角色";
#else
            titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLoginServer);
            state1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLogin2);
            state2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLogin3);
            state3Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLogin4);
            state4Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLogin1);
            tab1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfServer_tips1);
            tab2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfServer_tips2);
            e_noRoleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLogin10);
#endif

            if (DataCenter.LoginData.GetRoleTotalCount() != 0)
            {
                OnTab1Click();
            }
            else
            {
                OnTab2Click();
            } 
        }
    }
}
#endif  // [disabled]
