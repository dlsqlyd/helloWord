using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChannelTabItemView : BaseItemView
{
    public Button SelectBtn;
    public GameObject SelectedObj;
    public TMP_Text NormalTitleText;
    public GameObject RedPointObj;
    public TMP_Text UnReadTxt;
    public GameObject WorldIconGo;
    public GameObject GuildIconGo;

    private Color selectColor = new Color(1, 1, 1);
    private Color unSelectColor = new Color(200 / 255f, 193 / 255f, 180 / 255f);

    public bool Selected
    {
        get => selected;
        
        set
        {
            selected = value;
            
            SelectedObj.SetActive(value);
        }
    }

    private bool isPrivateChannel = false;
    private bool selected = false;
    private RectTransform titleRectTrans;

    public override void Create()
    {
        BindingSet<ChannelTabItemView, ChannelContentItemModel> bindingSet = this.CreateBindingSet<ChannelTabItemView, ChannelContentItemModel>();

        ColorUtility.TryParseHtmlString("#e4cfa7", out selectColor);
        ColorUtility.TryParseHtmlString("#c4b090", out unSelectColor);

        bindingSet.Bind(SelectBtn).For(v => v.onClick).To(vm => vm.SelectCmd);
        bindingSet.Bind(NormalTitleText).For(v => v.text).ToExpression(vm => DH.UChat.UChat.Instance.ChatAdapter.GetTipContent($"Tab{vm.ChannelData.ChannelType.ToString()}"));
        bindingSet.Bind(NormalTitleText).For(v => v.color).ToExpression(vm => (vm.Selected ? selectColor : unSelectColor));
        bindingSet.Bind(UnReadTxt).For(v => v.text).To(vm => (vm.UITipMessageCount));
        bindingSet.Bind(this).For(v => v.Selected).To(vm => vm.Selected);
        bindingSet.Bind(RedPointObj).For(v => v.activeSelf).ToExpression(vm => vm.UITipMessageCount > 0);
        bindingSet.Bind(WorldIconGo).For(v => v.activeSelf).ToExpression(vm => vm.ChannelData.ChannelType == UChat.ChannelType.World);
        bindingSet.Bind(GuildIconGo).For(v => v.activeSelf).ToExpression(vm => vm.ChannelData.ChannelType == UChat.ChannelType.Guild);
        bindingSet.Build();
    }
}
