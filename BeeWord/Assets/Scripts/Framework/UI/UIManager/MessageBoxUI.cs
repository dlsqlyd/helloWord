using UnityEngine;
using TMPro;
using System;
using Slot.Config;

namespace SP.Framework
{
    public enum MessageBoxType
    {
        OkOnly = 1,
        OkCancel = 2,
    }

    public class MessageBoxParam
    {
        public MessageBoxType boxType;
        public string content;
        public Action okAction;
        public Action cancelAction;

        public MessageBoxParam(string content, MessageBoxType boxType = MessageBoxType.OkOnly, Action okAction = null, Action cancelAction = null)
        {
            this.boxType = boxType;
            this.content = content;
            this.okAction = okAction;
            this.cancelAction = cancelAction;
        }
    }

    public class MessageBoxUI : MonoBehaviour
    {
        public TextMeshProUGUI title;
        public TextMeshProUGUI content;
        public TextMeshProUGUI okText;
        public TextMeshProUGUI cancelText;
        public UIClickEvent okBtn;
        public UIClickEvent cancelBtn;
        public RectTransform okTrans;

        private Action okAction;
        private Action cancelAction;
        public Canvas canvas;
        private Vector3 okOriginPos;

        private void Awake()
        {
            // canvas = GetComponent<Canvas>();
            okBtn.AddClickListener(OnClickOk);
            cancelBtn.AddClickListener(OnClickCancel);
            okOriginPos = okTrans.anchoredPosition3D;
        }

        public void ShowMessageBox(MessageBoxParam param)
        {
#if UNITY_WEBGL || WECHAT_MINI
            title.text = "提示";
            okText.text = "确定";
            cancelText.text = "取消";
#else
            title.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips);
            okText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
            cancelText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
#endif

            if (param.boxType == MessageBoxType.OkCancel)
            {
                cancelBtn.gameObject.SetActive(true);
                okTrans.anchoredPosition3D = okOriginPos;
                cancelAction = param.cancelAction;
            }
            else
            {
                cancelBtn.gameObject.SetActive(false);
                okTrans.anchoredPosition3D = new Vector3(0, okOriginPos.y, 0);
            }

            okAction = param.okAction;
            content.text = param.content;
            canvas.enabled = true;
        }

        private void OnClickOk()
        {
            okAction?.Invoke();
            okAction.Clear();
            okAction = null;
            canvas.enabled = false;
        }

        public void OnClickCancel()
        {
            cancelAction?.Invoke();
            cancelAction.Clear();
            cancelAction = null;
            canvas.enabled = false;
        }
    }
}