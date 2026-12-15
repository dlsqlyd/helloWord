using Cysharp.Threading.Tasks;
using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using DHFramework.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatItemRoomItemView : ChatItemBaseView
{
    public Sprite[] BgSprites;
    public Image ContentBgImg;
    public TMP_Text ExpiredTipTxt;
    public TMP_Text ClickTipTxt;
    public HoldButton bgButton;

    public bool Valid
    {
        get => false;
        set
        {
            ExpiredTipTxt.gameObject.SetActive(!value);
            ClickTipTxt.gameObject.SetActive(value);
            ContentBgImg.sprite = value ? BgSprites[0] : BgSprites[1];
        }
    }

    public override void Create()
    {
        base.Create();

        Localization.RegisterLocalize(gameObject.GetInstanceID(), OnLanguageChanged);
        OnLanguageChanged().Forget();
        
        BindingSet<ChatItemRoomItemView, ChatItemModel> bindingSet = this.CreateBindingSet<ChatItemRoomItemView, ChatItemModel>();
        
        BindBaseInfo(bindingSet);
        
        bindingSet.Bind(this).For(v => v.Valid).To(vm => vm.JoinRoomData.Valid);
        
        if (bgButton)
        {
            bindingSet.Bind(bgButton).For(v => v.OnClick).To(vm => vm.JoinRoomData.JoinRoomCmd);
        }

        bindingSet.Build();
    }

    public override void Release()
    {
        base.Release();
        Localization.UnRegisterLocalize(gameObject.GetInstanceID());
    }

    private async UniTask OnLanguageChanged()
    {
        ChatContentText.text = chatAdapter.GetTipContent("JoinRoomTitle");
        ClickTipTxt.text = chatAdapter.GetTipContent("ClickJoinRoom");
        ExpiredTipTxt.text = chatAdapter.GetTipContent("RoomExpired");
    }
}
