using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine;

public class BriefChatItemView : BaseItemView
{
    public TMP_Text ChatContentText;

    private IChatAdapter chatAdapter;
    private bool sizeCalculated;
    private RectTransform chatContentTextRt;
    private RectTransform bgContentTextRt;

    public bool SizeCalculated
    {
        get => sizeCalculated;
        set
        {
            sizeCalculated = value;

            OnSizeChanged(value);
        }
    }


    public override void Create()
    {
        chatAdapter = DH.UChat.UChat.Instance.ChatAdapter;
        chatAdapter.RefreshTMPFont(gameObject);
        
        BindingSet<BriefChatItemView, BriefChatItemModel> bindingSet = this.CreateBindingSet<BriefChatItemView, BriefChatItemModel>();
        bindingSet.Bind(ChatContentText).For(v => v.text).To(vm => vm.ChatContent);
        bindingSet.Bind(this).For(v => v.SizeCalculated).To(vm => vm.SizeCalculated);
        bindingSet.Build();
    }


    private void OnSizeChanged(bool sizeCalculated)
    {
        if (chatContentTextRt == null)
        {
            chatContentTextRt = ChatContentText.transform as RectTransform;
            bgContentTextRt = transform as RectTransform;
        }

        if (sizeCalculated)
        {
            var vm = this.GetDataContext();

            if (vm is BriefChatItemModel chatItem)
            {
                var contentSize = chatItem.ContentSize;
                contentSize.y += 10; // 高度增加10个像素的偏移
                bgContentTextRt.sizeDelta = contentSize;
                chatContentTextRt.sizeDelta = contentSize;
            }
        }
    }

}
