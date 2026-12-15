using Cysharp.Threading.Tasks;
using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using DHFramework.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReportPlayerItemView : BaseItemView
{
    public Button NormalBtn;
    public GameObject SelectObj;
    public Image NormalBgIMg;
    public TMP_Text NormalTitle;

    public string KeyWords
    {
        get => keyWords;
        set
        {
            keyWords = value;
            OnLanguageChanged().Forget();
        }
    }

    private Color selectColor = new Color(16 / 255, 6 / 255, 0);
    private Color unSelectColor = Color.white;
    private string keyWords;

    public override void Create()
    {
        Localization.RegisterLocalize(gameObject.GetInstanceID(), OnLanguageChanged);
        
        BindingSet<ReportPlayerItemView, ReportPlayerItemModel> bindingSet = this.CreateBindingSet<ReportPlayerItemView, ReportPlayerItemModel>();

        bindingSet.Bind(NormalBtn).For(v => v.onClick).To(vm => vm.SelectCmd);
        bindingSet.Bind(SelectObj).For(v => v.activeSelf).To(vm => vm.Selected);
        bindingSet.Bind(NormalBgIMg).For(v => v.color).ToExpression(vm => vm.Selected ? selectColor : unSelectColor);
        bindingSet.Bind(this).For(v => v.KeyWords).To(vm => vm.KeyWords);

        bindingSet.Build();
    }

    public override void Release()
    {
        base.Release();
        Localization.UnRegisterLocalize(gameObject.GetInstanceID());
    }

    private async UniTask OnLanguageChanged()
    {
        NormalTitle.text = DH.UChat.UChat.Instance.ChatAdapter.GetTipContent(KeyWords);
    }
}
