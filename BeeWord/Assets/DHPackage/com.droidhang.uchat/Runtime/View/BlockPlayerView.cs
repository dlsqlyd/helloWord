using Cysharp.Threading.Tasks;
using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using DHFramework.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BlockPlayerView : BaseItemView
{
    public TMP_Text TitleText;
    public ScrollRectExtend Content;
    public Button CloseBtn;
    public GameObject NoContentTipObj;
    public TMP_Text NoContentTitleText;

    public override void Create()
    {
        Localization.RegisterLocalize(gameObject.GetInstanceID(), OnLanguageChanged);
        OnLanguageChanged().Forget();

        BindingSet<BlockPlayerView, ChatViewModel> bindingSet = this.CreateBindingSet<BlockPlayerView, ChatViewModel>();

        Content.PrefabPath = "Chat/Items/BlockPlayerItem";
        bindingSet.Bind(Content).For(v => v.Items).To(vm => vm.BlockPlayers);
        bindingSet.Bind(CloseBtn).For(v => v.onClick).To(vm => vm.CloseBlockMsgCmd);
        bindingSet.Bind(NoContentTipObj).For(v => v.activeSelf).ToExpression(vm => vm.BlockPlayers.Count == 0);

        bindingSet.Build();

        DelayContentScroll().Forget();
    }

    public override void Release()
    {
        base.Release();
        Localization.UnRegisterLocalize(gameObject.GetInstanceID());
    }

    private async UniTask OnLanguageChanged()
    {
        NoContentTitleText.text = DH.UChat.UChat.Instance.ChatAdapter.GetTipContent("NoBlockContent");
        TitleText.text = DH.UChat.UChat.Instance.ChatAdapter.GetTipContent("BlockTitle");
    }

    private async UniTaskVoid DelayContentScroll()
    {
        await UniTask.Delay(200);
        if(Content == null)
            return;
        Content.verticalNormalizedPosition = 1;
    }
}
