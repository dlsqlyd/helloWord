using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using DHFramework;
using TMPro;
using UChat;
using UnityEngine;
using UnityEngine.UI;

public class ChannelBlockItemView : BaseItemView
{
    public ChannelInfo CurChannelInfo
    {
        get => curChannelInfo;
        set
        {
            curChannelInfo = value;

            if (curChannelInfo != null)
            {
                TitleText.text = DHUtility.Format(chatAdapter.GetTipContent("ChannelBlockItem"),chatAdapter.GetTipContent(CurChannelInfo.ChannelType.ToString()));
            }
        }
    }
    
    public GameObject SelectedObj;
    public TMP_Text TitleText;
    
    private IChatAdapter chatAdapter;
    private ChannelInfo curChannelInfo;

    public override void Create()
    {
        chatAdapter = DH.UChat.UChat.Instance.ChatAdapter;
        
        var button = GetComponent<Button>();
        
        BindingSet<ChannelBlockItemView, ChannelContentItemModel> bindingSet = this.CreateBindingSet<ChannelBlockItemView, ChannelContentItemModel>();
        
        bindingSet.Bind(this).For(v => v.CurChannelInfo).To(vm => vm.ChannelData);
        bindingSet.Bind(button).For(v => v.onClick).To(vm => vm.BlockChannelCmd);
        bindingSet.Bind(SelectedObj).For(v => v.activeSelf).To(vm => vm.ChannelBlocked);
        bindingSet.Build();
    }
}
