using Cysharp.Threading.Tasks;
using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using DHFramework.Localization;
using TMPro;
using UnityEngine.UI;

public class BlockPlayerItemView : BaseItemView
{
    public MaskableGraphic HeadImg;
    public TMP_Text PlayNameText;
    public TMP_Text DeleteBtnText;
    public Button DeleteBtn;
    public Image GuildTitleImg;
    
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

        Localization.RegisterLocalize(gameObject.GetInstanceID(), OnLanguageChanged);
        OnLanguageChanged().Forget();
        
        BindingSet<BlockPlayerItemView, BlockPlayerItemModel> bindingSet = this.CreateBindingSet<BlockPlayerItemView, BlockPlayerItemModel>();

        #region playerHead
     
        bindingSet.Bind(this).For(v => v.PlayerIcon).To(vm => vm.RoleDigest.Icon);
        bindingSet.Bind(this).For(v => v.FrameId).To(vm => vm.RoleDigest.Frame);
        bindingSet.Bind(this).For(v => v.FrameEndTime).To(vm => vm.RoleDigest.FrameEndTime);
        bindingSet.Bind(PlayNameText).For(v => v.text).To(vm => vm.RoleDigest.NameWithGuildSimpleName);
        //bindingSet.Bind(GuildTitleImg).For(v => v.sprite).ToExpression(vm => GetGuildJobSpritePath((int)vm.RoleDigest.Job)).WithConversion(this);

        #endregion

        bindingSet.Bind(DeleteBtn).For(v => v.onClick).To(vm => vm.UnblockCmd);
        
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

    private string GetGuildJobSpritePath(int title)
    {
        if (title == 0) title = 1;
        return $"img/guild.spriteatlas[guild_title_{title}]";
        //if (job == RoleDigest.Types.GuildJob.Boss)
        //{
        //    return "img/guild.spriteatlas[GuildCdr1]";
        //}

        //if (job == RoleDigest.Types.GuildJob.Vice)
        //{
        //    return "img/chat.spriteatlas[GuildCdr2]";
        //}

        //return "";
    }

    private async UniTask OnLanguageChanged()
    {
        DeleteBtnText.text = DH.UChat.UChat.Instance.ChatAdapter.GetTipContent("CancelBlock");
    }
}
