using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine.UI;

public class SwitchChannelsDlgView : BaseView
{
    public TMP_Text TitleText;
    public ScrollRectExtend ChannelGroupScrollView;
    public UICircularScrollView SubChannelsScrollView;
    public Button CloseBtn;
    public Button BgBtn;
    public TMP_Text ServerGreenText;
    public TMP_Text ServerRedText;
    public TMP_Text ServerMaintainText;
    
    public override void Create()
    {
        BindingSet<SwitchChannelsDlgView, ChannelContentItemModel> bindingSet = this.CreateBindingSet<SwitchChannelsDlgView, ChannelContentItemModel>();
        var chatAdapter = DH.UChat.UChat.Instance.ChatAdapter;
        TitleText.text = chatAdapter.GetTipContent("SwitchChannelTitle");
        ServerGreenText.text = chatAdapter.GetTipContent("ServerGreen");
        ServerRedText.text = chatAdapter.GetTipContent("ServerRed");
        ServerMaintainText.text = chatAdapter.GetTipContent("ServerMaintain");
        
        ChannelGroupScrollView.PrefabPath = "Chat/Items/ChannelGroupTabItem";
        bindingSet.Bind(this.ChannelGroupScrollView).For(v => v.Items).To(vm => vm.ChannelGroups);
        
        SubChannelsScrollView.PrefabPath = "Chat/Items/SubChannelItem";
        bindingSet.Bind(SubChannelsScrollView).For(v => v.Items).To(vm => vm.CurrentGroup.Channels);
        
        bindingSet.Bind(CloseBtn).For(v => v.onClick).To(vm => vm.CloseSwitchChannelCmd);
        bindingSet.Bind(BgBtn).For(v => v.onClick).To(vm => vm.CloseSwitchChannelCmd);
        bindingSet.Build();
    }
}
