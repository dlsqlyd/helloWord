using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UChat;
using UnityEngine;
using UnityEngine.UI;

public class ChatItemBaseView : BaseItemView
{
    public TMP_Text ChatContentText;
    public RectTransform ChatContentBgRt;
    public RectTransform headRoot;
    public MaskableGraphic HeadImg;
    public TextMeshProUGUI PlayerTitleText;
    public RectTransform GuildJobRt;
    public TMP_Text PlayNameText;
    public Button ReSendBtn;
    public TMP_Text PlayLevelText;
    public RectTransform PlayerNameRect;
    public RectTransform PlayerTitleRect;
    private Vector3 PlayerNameOriginPos;
    private Vector3 PlayerTitleOriginPos;

    public bool SizeCalculated
    {
        get => sizeCalculated;
        set
        {
            sizeCalculated = value;

            OnSizeChanged(value);
        }
    }
    
    public string PlayerIcon
    {
        get => playerIcon;
        set
        {
            playerIcon = value;
            OnPlayerIconChanged();
        }
    }

    public string Title
    {
        get => title;
        set
        {
            title = value;
            int titleQlt = 0;
            if (int.TryParse(value, out titleQlt))
            {
                DH.UChat.UChat.Instance.ChatAdapter.SetPlayerTitle(PlayerTitleText, titleQlt);
            }
            OnPlayerTitleChanged(titleQlt);
        }
    }
    public RoleDigest.Types.GuildJob Job
    {
        get => guildJob;
        set
        {
            guildJob = value;
            OnPlayerGuildJobChanged();
        }
    }
    
    protected IChatAdapter chatAdapter;
    
    private object commonHeadObj;
    private string playerIcon;
    private string title;
    private RoleDigest.Types.GuildJob guildJob;
    private int frameId;
    private long frameEndTime;
    private bool sizeCalculated;
    private RectTransform chatContentTextRt;
    private Image guildTitleImg;
    
    public override void Create()
    {
        guildTitleImg = GuildJobRt.GetComponent<Image>();
        chatAdapter = DH.UChat.UChat.Instance.ChatAdapter;
        chatAdapter.RefreshTMPFont(gameObject);

        PlayerNameRect = PlayNameText.GetComponent<RectTransform>();
        PlayerTitleRect = PlayerTitleText.GetComponent<RectTransform>();
        PlayerNameOriginPos = PlayerNameRect.anchoredPosition;
        PlayerTitleOriginPos = PlayerTitleRect.anchoredPosition;
    }

    protected void BindBaseInfo<T>(BindingSet<T, ChatItemModel> bindingSet) where T : ChatItemBaseView
    {
        bindingSet.Bind(PlayNameText).For(v => v.text).To(vm => vm.ChatData.SenderDigest.NameWithGuildSimpleName);
        bindingSet.Bind(PlayLevelText).For(v => v.text).To(vm => vm.ChatData.SenderDigest.Level);

        #region playerHead

        // 暂时屏蔽头像点击
        var headObj = headRoot.gameObject;
        var headButton = headObj.GetOrAddComponent<HoldButton>();
        //bindingSet.Bind(headButton).For(v => v.OnClick).To(vm => vm.ClickHeaderCmd);
        bindingSet.Bind(headButton).For(v => v.OnHoldClick).To(vm => vm.HoldHeaderCmd);

        var holdButton = headObj.GetOrAddComponent<HoldButton>();
        holdButton.holdTime = 0.6f;
        bindingSet.Bind(holdButton).For(v => v.OnHoldClick).To(vm => vm.HoldHeaderCmd);
        bindingSet.Bind(this).For(v => v.ChatContentBgRt).To(vm => vm.ContentBgRect).OneWayToSource();
        
        bindingSet.Bind(this).For(v => v.SizeCalculated).To(vm => vm.SizeCalculated);
        bindingSet.Bind(this).For(v => v.PlayerIcon).To(vm => vm.ChatData.SenderDigest.Icon);
        bindingSet.Bind(this).For(v => v.Title).To(vm => vm.ChatData.SenderDigest.Title);
        bindingSet.Bind(this).For(v => v.Job).To(vm => vm.ChatData.SenderDigest.Job);
        bindingSet.Bind(guildTitleImg).For(v => v.sprite).ToExpression(vm => GetGuildJobSpritePath(vm.ChatData.SenderDigest)).WithConversion(this);

        #endregion

        #region 长按时的提示

        var bgBtn = ChatContentBgRt.GetComponent<HoldButton>();
        if (bgBtn)
        {
            bindingSet.Bind(bgBtn).For(v => v.OnHoldClick).To(vm => vm.ShowLongPressMenuCmd);
            bindingSet.Bind(this).For(v => v.ChatContentBgRt).To(vm => vm.ContentBgRect).OneWayToSource();
        }

        #endregion
        
        if(ReSendBtn)
        {
            bindingSet.Bind(ReSendBtn).For(v => v.onClick).To(vm => vm.ReSendMessageCmd);
            bindingSet.Bind(ReSendBtn.gameObject).For(v => v.activeSelf).To(vm => vm.SendingError);
        }
    }

    private string GetGuildJobSpritePath(RoleDigestDataModel data)
    {
        //Debug.LogError($"GetGuildJobSpritePath    name = {data.Name}    data.Job = {data.Job}   expend = {data.Expend}    fullName = {data.NameWithGuildSimpleName}");

        var job = data.Job;
        if (job == RoleDigest.Types.GuildJob.Boss)
        {
            return $"ui/img/guild.spriteatlas[guild_flag1]";
        }

        if (job == RoleDigest.Types.GuildJob.Vice)
        {
            return $"ui/img/guild.spriteatlas[guild_flag2]";
        }

        return "";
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

    private void OnPlayerGuildJobChanged()
    {
        var showJob = false;
        var currentChat = DH.UChat.UChat.Instance.ChatVM.CurrentChat;

        if (currentChat is ChannelContentItemModel channelChat)
        {
            if (channelChat.ChannelData.ChannelType == ChannelType.Guild)
            {
                showJob = Job > RoleDigest.Types.GuildJob.None && Job <= RoleDigest.Types.GuildJob.Vice;
            }
        }

        GuildJobRt.sizeDelta = new Vector2(showJob ? 64 : 0, 66);
    }

    private void OnPlayerTitleChanged(int titleId)
    {
        bool isOther = PlayerNameRect.parent == PlayerTitleRect;
        if (isOther)
        {
            float x = PlayerNameOriginPos.x;
            PlayerNameRect.anchoredPosition = new Vector3(x + 10, PlayerNameOriginPos.y, 0);
        }
        else
        {
            float x = PlayerTitleOriginPos.x;
            PlayerTitleRect.anchoredPosition = new Vector3 (x - 10, PlayerTitleOriginPos.y, 0);
        }
    }

    protected virtual void OnSizeChanged(bool sizeCalculated)
    {
        if (chatContentTextRt == null)
        {
            chatContentTextRt = ChatContentText.transform as RectTransform;
        }
        
        if (sizeCalculated)
        {
            var vm = this.GetDataContext();

            if (vm is ChatItemModel chatItem)
            {
                var contentBgOffset = ChatItemSizeSettings.ChatContentBgWidthOffset;
                
                if (chatItem.ShareType == UChatShareType.JoinRoom)
                {
                    return; //不需要设置背景bg
                }

                var oriSizeDelta = ChatContentBgRt.sizeDelta;

                ChatContentBgRt.sizeDelta = new Vector2(contentBgOffset.x < 0 ? oriSizeDelta.x : chatItem.ContentSize.x + contentBgOffset.x,
                contentBgOffset.y < 0 ? oriSizeDelta.y : chatItem.ContentSize.y + contentBgOffset.y);

                if (!string.IsNullOrEmpty(chatItem.TranslateContent))
                {
                    var sizeDelta = ChatContentBgRt.sizeDelta;
                    var translateWidth = chatItem.TranslatedContentSize.x + contentBgOffset.x;
                    sizeDelta = new Vector2(Mathf.Max(translateWidth, sizeDelta.x), sizeDelta.y + chatItem.TranslatedContentSize.y);
                    ChatContentBgRt.sizeDelta = sizeDelta;
                }
                
                chatContentTextRt.sizeDelta = chatItem.ContentSize;
            }
        }
    }
}
