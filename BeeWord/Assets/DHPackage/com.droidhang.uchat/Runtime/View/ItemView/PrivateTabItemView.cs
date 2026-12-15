using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PrivateTabItemView : BaseItemView
{
    public MaskableGraphic HeadImg;
    public TMP_Text PlayNameText;
    public TMP_Text SelectedPlayNameText;
    
    public GameObject SelectedObj;
    public GameObject RedPointObj;
    public TMP_Text RedPointText;
    public Button DeleteBtn;
    
    public string PlayerIcon
    {
        get => playerIcon;
        set
        {
            playerIcon = value;
            OnPlayerIconChanged();
        }
    }
    
    public int FrameId
    {
        get => frameId;
        set
        {
            frameId = value;
            OnPlayerIconChanged();
        }
    }
    
    public long FrameEndTime
    {
        get => frameEndTime;
        set
        {
            frameEndTime = value;
            OnPlayerIconChanged();
        }
    }
    
    private string playerIcon;
    private int frameId;
    private long frameEndTime;

    public override void Create()
    {
        BindingSet<PrivateTabItemView, ChatContentItemModel> bindingSet = this.CreateBindingSet<PrivateTabItemView, ChatContentItemModel>();

        #region playerHead
        
        var holdButton = gameObject.GetOrAddComponent<HoldButton>();
        holdButton.holdTime = 0.6f;
        bindingSet.Bind(holdButton).For(v => v.OnClick).To(vm => vm.SelectCmd);
        
        bindingSet.Bind(this).For(v => v.PlayerIcon).To(vm => vm.DigestData.Icon);
        bindingSet.Bind(this).For(v => v.FrameId).To(vm => vm.DigestData.Frame);
        bindingSet.Bind(this).For(v => v.FrameEndTime).To(vm => vm.DigestData.FrameEndTime);
        bindingSet.Bind(PlayNameText).For(v => v.text).To(vm => vm.DigestData.NameWithGuildSimpleName);
        bindingSet.Bind(SelectedPlayNameText).For(v => v.text).To(vm => vm.DigestData.NameWithGuildSimpleName);
        bindingSet.Bind(SelectedObj).For(v => v.activeSelf).To(vm => vm.Selected);
        bindingSet.Bind(PlayNameText.gameObject).For(v => v.activeSelf).ToExpression(vm => !vm.Selected);

        #endregion
        
        bindingSet.Bind(RedPointObj).For(v => v.activeSelf).ToExpression(vm => !vm.EditingChannelItem && vm.UITipMessageCount > 0);
        bindingSet.Bind(RedPointText).For(v => v.text).ToExpression(vm => vm.UITipMessageCount.ToString());
        bindingSet.Bind(DeleteBtn.gameObject).For(v => v.activeSelf).ToExpression(vm => vm.EditingChannelItem);
        bindingSet.Bind(DeleteBtn).For(v => v.onClick).ToExpression(vm => vm.DeleteCmd);
        
        bindingSet.Build();
    }
    
    private void OnPlayerIconChanged()
    {
        if (int.TryParse(PlayerIcon, out var icon))
        {
            DH.UChat.UChat.Instance.ChatAdapter.SetRoleHead(HeadImg, icon);
        }
        else
        {
            DH.UChat.UChat.Instance.ChatAdapter.SetRoleHead(HeadImg, -1);
        }
    }
}
