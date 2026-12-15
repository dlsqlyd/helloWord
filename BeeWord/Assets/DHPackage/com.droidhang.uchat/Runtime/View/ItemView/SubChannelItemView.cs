using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SubChannelItemView : BaseItemView
{
    public GameObject SelectedObj;
    public TMP_Text TitleText;
    
    private Button selectBtn;
    
    public override void Create()
    {
        selectBtn = GetComponent<Button>();

        BindingSet<SubChannelItemView, SubChannelItemModel> bindingSet = this.CreateBindingSet<SubChannelItemView, SubChannelItemModel>();
        
        bindingSet.Bind(SelectedObj).For(v => v.activeSelf).To(vm => vm.Selected);
        bindingSet.Bind(selectBtn).For(v => v.onClick).To(vm => vm.SelectCmd);
        bindingSet.Bind(TitleText).For(v => v.text).To(vm => vm.Name);
        bindingSet.Build();
    }
}
