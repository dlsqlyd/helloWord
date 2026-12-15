using System;
using Cysharp.Threading.Tasks;
using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using DHFramework.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReportPlayerView : BaseItemView
{
    public TMP_Text TitleText;
    public TMP_Text TxtCount;
    public TMP_Text ConfirmBtnText;
    public TMP_Text CancelBtnText;
    public Button BtnReturn;
    public Button ReportBtn;
    public Button CancelBtn;
    public TMP_InputField Input;
    public TMP_Text Placeholder;
    public ScrollRectExtend Content;

    public override void Create()
    {
        Localization.RegisterLocalize(gameObject.GetInstanceID(), OnLanguageChanged);
        OnLanguageChanged().Forget();
        Input.characterLimit = 100;
        
        BindingSet<ReportPlayerView, ReportPlayerViewModel> bindingSet = this.CreateBindingSet<ReportPlayerView, ReportPlayerViewModel>();
        
        bindingSet.Bind(Input).For(v => v.text, v => v.onEndEdit).To(vm => vm.InputContent).TwoWay();
        bindingSet.Bind(Input).For(v => v.text, v => v.onValueChanged).To(vm => vm.InputEditorContent).OneWayToSource();
        bindingSet.Bind(ReportBtn).For(v => v.onClick).To(vm => vm.ConfirmReportCmd);
        bindingSet.Bind(BtnReturn).For(v => v.onClick).To(vm => vm.CloseCmd);
        bindingSet.Bind(CancelBtn).For(v => v.onClick).To(vm => vm.CloseCmd);
        Input.onValueChanged.AddListener(value => TxtCount.text = $"{DH.UChat.UChat.Instance.GetStringLength(value)}/100");

        Content.PrefabPath = "Chat/Items/ChatReportItem";
        bindingSet.Bind(Content).For(v => v.Items).To(vm => vm.ReportReasons);

        bindingSet.Build();
    }

    public override void Release()
    {
        base.Release();
        Localization.UnRegisterLocalize(gameObject.GetInstanceID());
    }

    private async UniTask OnLanguageChanged()
    {
        Placeholder.text = DH.UChat.UChat.Instance.ChatAdapter.GetTipContent("InputFieldPlaceholder");
        TitleText.text = DH.UChat.UChat.Instance.ChatAdapter.GetTipContent("ReportTitle");
        ConfirmBtnText.text = DH.UChat.UChat.Instance.ChatAdapter.GetTipContent("ConfOk");
        CancelBtnText.text = DH.UChat.UChat.Instance.ChatAdapter.GetTipContent("ConfCancel");
    }
}
