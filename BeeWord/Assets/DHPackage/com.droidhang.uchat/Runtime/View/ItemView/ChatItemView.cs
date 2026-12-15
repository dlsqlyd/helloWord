using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatItemView : ChatItemBaseView
{
    public Button translateBtn;
    public GameObject translatingObj;
    public GameObject translateLineObj;
    public TMP_Text translatedContentText;
    
    private TMP_TextEventHandler contentTMPEventHandler;
    private RectTransform translatedContentTextRt;
    
    public override void Create()
    {
        base.Create();
        
        contentTMPEventHandler = ChatContentText.GetComponent<TMP_TextEventHandler>();
        contentTMPEventHandler.onLinkSelection.AddListener(HandleContentLine);
        
        if (translatedContentText != null)
        {
            translatedContentTextRt = translatedContentText.transform as RectTransform;
        }
        
        BindingSet<ChatItemView, ChatItemModel> bindingSet = this.CreateBindingSet<ChatItemView, ChatItemModel>();
        
        BindBaseInfo(bindingSet);

        bindingSet.Bind(ChatContentText).For(v => v.text).To(vm => vm.ChatContent);

        if (translateBtn)
        {
            bindingSet.Bind(translateBtn.gameObject).For(v => v.activeSelf).ToExpression(vm => GetTranslateBtnState(vm.IsShowingFuncItem, vm.IsTranslating, vm.TranslateContent, vm.FromSystem));
            bindingSet.Bind(translateBtn).For(v => v.onClick).To(vm => vm.TranslateCmd);
            bindingSet.Bind(translatingObj).For(v => v.activeSelf).To(vm => vm.IsTranslating);
            bindingSet.Bind(translateLineObj).For(v => v.activeSelf).ToExpression(vm => ShowTranslateContent(vm.IsTranslating, vm.TranslateContent));
            bindingSet.Bind(translatedContentText).For(v => v.text).To(vm => vm.TranslateContent);
        }
        
        bindingSet.Build();
    }

    private bool GetTranslateBtnState(bool isShowingFuncItem, bool translating, string translateContent, bool fromSystem)
    {
#if WECHAT_MINI
        return false;
#endif
        
        if (fromSystem || isShowingFuncItem)
        {
            return false;
        }
        
        return !translating && string.IsNullOrEmpty(translateContent);
    }

    private bool ShowTranslateContent(bool translating, string translateContent)
    {
        return !translating && !string.IsNullOrEmpty(translateContent);
    }

    private void HandleContentLine(string linkId, string txt, int index)
    {
        var content = this.GetDataContext();

        if (content is ChatItemModel chat)
        {
            chat.HandleContentLink();
        }
    }
    
    protected override void OnSizeChanged(bool sizeCalculated)
    {
        base.OnSizeChanged(sizeCalculated);
        
        if (sizeCalculated && translatedContentTextRt != null)
        {
            var vm = this.GetDataContext();
            if (vm is ChatItemModel chatItem && !string.IsNullOrEmpty(chatItem.TranslateContent))
            {
                // 设置翻译文本宽度与原文一致，避免超出聊天框
                translatedContentTextRt.sizeDelta = new Vector2(chatItem.ContentSize.x, translatedContentTextRt.sizeDelta.y);
            }
        }
    }
}
