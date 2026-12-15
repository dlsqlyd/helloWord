using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChannelGroupTabItemView : BaseItemView
{
    public GameObject SelectedObj;
    public TMP_Text TitleText;
    public TMP_Text NormalTitleText;
    public GameObject lineObj;
    
    public bool Selected
    {
        get => selected;
        set
        {
            selected = value;
            
            var context = this.GetDataContext();

            if (context is SubChannelGroupItemModel group)
            {
                lineObj.SetActive(!group.IsLastItem && !value);
            }
            
            SelectedObj.SetActive(value);
            NormalTitleText.gameObject.SetActive(!value);
        }
    }

    private Button selectBtn;
    private bool selected;
    
    public override void Create()
    {
        selectBtn = GetComponent<Button>();
        
        BindingSet<ChannelGroupTabItemView, SubChannelGroupItemModel> bindingSet = this.CreateBindingSet<ChannelGroupTabItemView, SubChannelGroupItemModel>();
        
        bindingSet.Bind(this).For(v => v.Selected).To(vm => vm.Selected);
        bindingSet.Bind(selectBtn).For(v => v.onClick).To(vm => vm.SelectCmd);
        bindingSet.Bind(TitleText).For(v => v.text).To(vm => vm.Name);
        bindingSet.Bind(NormalTitleText).For(v => v.text).To(vm => vm.Name);
        
        bindingSet.Build();
    }
}
