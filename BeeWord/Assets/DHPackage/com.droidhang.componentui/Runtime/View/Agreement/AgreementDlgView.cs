using System.Collections;
using System.Collections.Generic;
using DH.ComponentUI;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AgreementDlgView : BaseView
{
    public TextMeshProUGUI TitleText;
    public TextMeshProUGUI ContentText;
    public Button CloseBtn;
    public Button BgBtn;
    public ScrollRect ContentScrollRect;

    private ContentSizeFitter contentSizeFitter;
    
    public string TitleKey
    {
        get => titleKey;
        set
        {
            titleKey = value;
            TitleText.text = UComponentUI.Instance.Adapter.GetTipContent(value);
        }
    }
    
    public string Content
    {
        get => content;
        set
        {
            content = value;
            ContentText.text = content;

            if (contentSizeFitter)
            {
                contentSizeFitter.SetLayoutVertical();
            }
        }
    }

    private string titleKey;
    private string content;
    
    public override void Create()
    {
        ContentScrollRect.verticalNormalizedPosition = 1;
        
        contentSizeFitter = ContentText.GetComponent<ContentSizeFitter>();
        ContentText.text = "";
        
        BindingSet<AgreementDlgView, AgreementViewModel> bindingSet = this.CreateBindingSet<AgreementDlgView, AgreementViewModel>();

        bindingSet.Bind(this).For(v => v.Content).To(vm => vm.CurrentItem.Content);
        bindingSet.Bind(this).For(v => v.TitleKey).To(vm => vm.CurrentItem.TitleKey);
        
        if(CloseBtn)
        {
            bindingSet.Bind(CloseBtn).For(v => v.onClick).To(vm => vm.CloseDlgCmd);
        }
        bindingSet.Bind(BgBtn).For(v => v.onClick).To(vm => vm.CloseDlgCmd);
        bindingSet.Build();
    }
}
