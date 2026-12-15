using System;
using Cysharp.Threading.Tasks;
using DH.UChat;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine;

public class BriefChatDlgView : BaseItemView
{
    public UICircularScrollView scrollView;
    public TMP_Text tmpRefContentText;
    public bool bindRef = true;
    public GameObject redPointObj;

    public ChatContentItemModel CurChatContentItemModel
    {
        get => curChatContentItemModel;
        set
        {
            curChatContentItemModel = value;
        }
    }

    private Func<string, Vector2> calculateTextSizeFunc;
    private Vector2 refContentRtSize;
    private ChatContentItemModel curChatContentItemModel;
    private IChatAdapter chatAdapter;

    private void Awake()
    {
        chatAdapter = DH.UChat.UChat.Instance.ChatAdapter;
        chatAdapter.RefreshTMPFont(gameObject);
  
        calculateTextSizeFunc = CalculateTextSize;

        var refContentRt = tmpRefContentText.transform as RectTransform;
        refContentRtSize = refContentRt.sizeDelta;
        tmpRefContentText.text = null;
    }

    private void OnEnable()
    {
        DelayContentScroll().Forget();
    }

    public override void Create()
    {
        BindingSet<BriefChatDlgView, ChatViewModel> bindingSet = this.CreateBindingSet<BriefChatDlgView, ChatViewModel>();

        if (bindRef)
        {
            bindingSet.Bind(this).For(v => v.calculateTextSizeFunc).To(vm => vm.CalculateBriefTextSizeFunc).OneWayToSource();
        }

        if (redPointObj)
        {
            bindingSet.Bind(redPointObj).For(v => v.activeSelf).ToExpression(vm => !vm.EnterChat && vm.RedPoint);
        }
        
        #region 聊天内容相关
        
        bindingSet.Bind(this).For(v => v.CurChatContentItemModel).To(vm => vm.WorldChannelChat);
        
        scrollView.PrefabPath = "Chat/Items/BriefChatItem";
        bindingSet.Bind(scrollView).For(v => v.Items).To(vm => vm.WorldChannelChat.BriefChatRecords);

        #endregion
        
        bindingSet.Build();
    }

    private Vector2 CalculateTextSize(string content)
    {
        if(tmpRefContentText == null)
            return Vector2.zero;
        tmpRefContentText.text = content;
        tmpRefContentText.ForceMeshUpdate();
        var size = tmpRefContentText.textBounds.size;

        if (tmpRefContentText.preferredWidth < refContentRtSize.x && !content.Contains("\n"))
        {
            size = new Vector2(tmpRefContentText.preferredWidth, tmpRefContentText.preferredHeight);
        }
        else
        {
            size.x = refContentRtSize.x;
            if (size.y > refContentRtSize.y)
            {
                size.y = refContentRtSize.y;
            }
        }

        tmpRefContentText.text = "";
        return size;
    }
    
    private async UniTaskVoid DelayContentScroll()
    {
        await UniTask.Delay(200);
        if(scrollView == null)
            return;
        scrollView.Jump2Start();
    }
}
