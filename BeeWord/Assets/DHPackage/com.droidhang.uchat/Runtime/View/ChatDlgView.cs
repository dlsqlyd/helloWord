using System;
using System.Text;
using Cysharp.Threading.Tasks;
using DH.NativeCore.Platform;
using DH.UChat;
using DH.UChat.Support;
using DH.UIFramework;
using DH.UIFramework.Builder;
using DHFramework.Localization;
using TMPro;
using UChat;
using UnityEngine;
using UnityEngine.UI;

public class ChatDlgView : BaseView
{
    [SerializeField] private RectTransform _safeGo;
    public Button CloseBtn;
    public Button BgBtn;
    public Button SendBtn;
    public TMP_Text SendBtnText;
    public Button JumpButton;
    public TMP_Text JumpButtonText;
    public ScrollRectExtend ChannelTabsScrollView;
    public UICircularScrollView scrollView;
    public RectTransform ChatContentRt;
    public GameObject PrivateTabsPartObj;
    public ScrollRectExtend PrivateTabsScrollView;
    public Button EditorBtn;
    public Button CompleteBtn;
    public GameObject NoContentTipObj;
    public TMP_Text NoContentTitleText;
    public GameObject InputPartObj;
    public TMP_Text Placeholder;
    public TMP_InputField InputField;
    public TMP_Text TmpRefContentText;

    #region Emoji part

    public Button EmojiButton;
    public RectTransform EmojiContent;
    public Button EmojiCloseBtn;
    public TMP_Text EmojiTxt;

    #endregion
    
    public RectTransform PastePartRt;
    public Button PasteButton;
    public Button OpenBlockBtn;

    public TMP_Text chatTitle;

    public ChatContentItemModel CurChatContentItemModel
    {
        get => curChatContentItemModel;
        set
        {
            curChatContentItemModel = value;
            OnCurChatContentVMChanged();
        }
    }

    public ChatTipsType TipsType
    {
        get => tipsType;
        set
        {
            tipsType = value;
            OnChatTipsTypeChanged();
        }
    }

    public int ChatRecordsCount
    {
        get => chatRecordsCount;
        set
        {
            chatRecordsCount = value;

            if (value > 0)
            {
                NoContentTipObj.SetActive(false);
            }
        }
    }

    public int TipsNewMsgCount
    {
        get => tipsNewMsgCount;
        set
        {
            tipsNewMsgCount = value;
            OnChatTipsTypeChanged();
        }
    }

    public int PrivateChannelsCount
    {
        get => privateChannelsCount;
        set
        {
            privateChannelsCount = value;
            RefreshPrivateChannelState();
        }
    }

    private Func<string, Vector2> calculateTextSizeFunc;
    private Vector2 refContentRtSize;
    private Func<bool> isShowingLastChatItemFunc;
    private Action<int> jump2SpecificItemAction;
    private Action activeChatInputFieldAction;
    private RectTransform settingsPartRt;
    private RectTransform settingsBtnRt;
    private ChatContentItemModel curChatContentItemModel;
    private IChatAdapter chatAdapter;
    private ChatTipsType tipsType;
    private int tipsNewMsgCount;
    private int chatRecordsCount;
    private Camera uiCamera;
    private Vector2 msgContentSize;
    private HoldButton inputHoldBtn;
    private int privateChannelsCount;

    private void OnEnable()
    {
        Rect safeArea = Screen.safeArea;
        float aspect = (float)Screen.height / Screen.width;
#if UNITY_WEBGL && WECHAT_MINI
        float safeHeight = aspect < 1.8f ? 0f : safeArea.y * 2f;
#else
        float safeHeight = safeArea.y;
        if (safeHeight <= 0f)
        {
            safeHeight = Screen.height - safeArea.height;
            if (safeHeight <= 0f && aspect > 2f)
                safeHeight = 81f;
        }
#endif
        _safeGo.offsetMax = new Vector2(_safeGo.offsetMax.x, -safeHeight);
    }

    private void Awake()
    {
        InputField.characterLimit = DH.UChat.UChat.Instance.ChatAdapter.GetCharacterLimit() + 100;
        
        chatAdapter = DH.UChat.UChat.Instance.ChatAdapter;
        chatAdapter.RefreshTMPFont(gameObject);
  
        calculateTextSizeFunc = CalculateTextSize;
        isShowingLastChatItemFunc = scrollView.IsShowingLastItem;
        jump2SpecificItemAction = Jump2SpecificItem;
        activeChatInputFieldAction = ActiveChatInputField;
        
        var refContentRt = TmpRefContentText.transform as RectTransform;
        refContentRtSize = refContentRt.sizeDelta;

        msgContentSize = ChatContentRt.sizeDelta;

        PasteButton.onClick.AddListener(OnPasteBtnClick);
        InputField.onValueChanged.AddListener(HidePasteObjWhenInput);

        inputHoldBtn = InputField.GetComponent<HoldButton>();

        if (inputHoldBtn)
        {
            inputHoldBtn.OnHoldClick.AddListener(ShowPasteObj);
        }
        
        uiCamera = DH.UChat.UChat.Instance.ChatAdapter.GetUICamera();
        Localization.RegisterLocalize(gameObject.GetInstanceID(), OnLanguageChanged);
        OnLanguageChanged().Forget();
        InitEmojiInput();
        chatTitle.text = "聊天";
    }

    public override void Create()
    {
        JumpButton.gameObject.SetActive(false);
        ChangeEmojiContentState(false);
        HidePasteObj();

        BindingSet<ChatDlgView, ChatViewModel> bindingSet = this.CreateBindingSet<ChatDlgView, ChatViewModel>();
        
        ChannelTabsScrollView.PrefabPath = "Chat/Items/ChannelTabItem";
        bindingSet.Bind(this.ChannelTabsScrollView).For(v => v.Items).To(vm => vm.ChatShowChannels);

        PrivateTabsScrollView.PrefabPath = "Chat/Items/PrivateTabItem";
        bindingSet.Bind(this.PrivateTabsScrollView).For(v => v.Items).To(vm => vm.PrivateChatChannels);
        
        bindingSet.Bind(this.BgBtn).For(v => v.onClick).To(vm => vm.OnCloseDlgCmd);
        bindingSet.Bind(this.CloseBtn).For(v => v.onClick).To(vm => vm.OnCloseDlgCmd);
        bindingSet.Bind(this).For(v => v.calculateTextSizeFunc).To(vm => vm.CalculateTextSizeFunc).OneWayToSource();
        
        #region 聊天内容相关
        
        scrollView.m_FuncGetPrefabTemplate = GetChatItemPrefabPath;
        bindingSet.Bind(scrollView).For(v => v.Items).To(vm => vm.CurrentChat.ChatRecords);
        bindingSet.Bind(scrollView).For(v => v.OnReleaseTopCallback).To(vm => vm.CurrentChat.OnReleaseTopCallback);
        bindingSet.Bind(scrollView).For(v => v.m_ShowBottomTipCallBack).To(vm => vm.CurrentChat.ShowJumpBottomTipAction);
        bindingSet.Bind(this).For(v => v.isShowingLastChatItemFunc).To(vm => vm.IsShowingLastChatItemFunc).OneWayToSource();
        bindingSet.Bind(this).For(v => v.jump2SpecificItemAction).To(vm => vm.Jump2SpecificItemAction).OneWayToSource();
        bindingSet.Bind(this).For(v => v.activeChatInputFieldAction).To(vm => vm.ActiveChatInputFieldAction).OneWayToSource();

        bindingSet.Bind(InputField).For(v => v.text, v => v.onValueChanged)
            .To(vm => vm.CurrentChat.InputEditorContent).OneWayToSource();
        bindingSet.Bind(InputField).For(v => v.text, v => v.onEndEdit)
            .To(vm => vm.CurrentChat.InputContent).TwoWay();
        bindingSet.Bind(SendBtn).For(v => v.onClick).To(vm => vm.CurrentChat.SendMsgCmd);
        bindingSet.Bind(JumpButton).For(v => v.onClick).To(vm => vm.CurrentChat.JumpSpecificPositionCommand);
        bindingSet.Bind(this).For(v => v.TipsType).To(vm => vm.CurrentChat.TipsType);
        bindingSet.Bind(this).For(v => v.TipsNewMsgCount).To(vm => vm.CurrentChat.TipsNewMsgCount);
        
        #endregion

        #region 自定义功能
        
        bindingSet.Bind(this).For(v => v.PrivateChannelsCount).To(vm => vm.PrivateChatChannels.Count);
        bindingSet.Bind(CompleteBtn.gameObject).For(v => v.activeSelf).ToExpression(vm => vm.PrivateChatChannels.Count > 0 && vm.EditingPrivateChannel);
        bindingSet.Bind(EditorBtn.gameObject).For(v => v.activeSelf).ToExpression(vm => vm.PrivateChatChannels.Count > 0 && !vm.EditingPrivateChannel);
        bindingSet.Bind(EditorBtn).For(v => v.onClick).To(vm => vm.BeginEditPrivateCmd);
        bindingSet.Bind(CompleteBtn).For(v => v.onClick).To(vm => vm.EndEditPrivateCmd);
        bindingSet.Bind(OpenBlockBtn).For(v => v.onClick).To(vm => vm.OpenBlockPlayerListCmd);

        #endregion
        
        bindingSet.Bind(this).For(v => v.CurChatContentItemModel).To(vm => vm.CurrentChat);
        bindingSet.Bind(NoContentTipObj).For(v => v.activeSelf).ToExpression(vm => CheckShowNoContent(vm.CurrentChat));
        bindingSet.Bind(this).For(v => v.ChatRecordsCount).To(vm => vm.CurrentChat.ChatRecords.Count);
        
        bindingSet.Build();
    }

    private bool CheckShowNoContent(ChatContentItemModel curChat)
    {
        return curChat != null && curChat.ChatRecords.Count == 0;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var mousePos = Input.mousePosition;

            if (pasteObjState)
            {
                if (!RectTransformUtility.RectangleContainsScreenPoint(PastePartRt,new Vector2(mousePos.x, mousePos.y), uiCamera))
                {
                    HidePasteObj();
                }
            }


            if (emojiContentShowing)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(ChatContentRt, new Vector2(mousePos.x, mousePos.y), uiCamera))
                {
                    ChangeEmojiContentState(false);
                }
            }
        }
    }

    private void Jump2SpecificItem(int itemIndex)
    {
        if (itemIndex == -1)
        {
            scrollView.Jump2Start();
        }
        else
        {
            scrollView.Jump2SpecificItem(itemIndex);
        }
    }

    private void ActiveChatInputField()
    {
        
    }

    private Vector2 CalculateTextSize(string content)
    {
        TmpRefContentText.text = content;
        TmpRefContentText.ForceMeshUpdate();
        
        // 使用 preferredWidth/preferredHeight 而不是 textBounds，更准确
        var preferredWidth = TmpRefContentText.preferredWidth;
        var preferredHeight = TmpRefContentText.preferredHeight;
        
        Vector2 size;
        if (preferredWidth < refContentRtSize.x && !content.Contains("\n"))
        {
            // 文本宽度小于最大宽度 且 没有手动换行符 → 使用实际宽度
            size = new Vector2(preferredWidth, preferredHeight);
        }
        else
        {
            // 文本宽度超过最大宽度 或 有手动换行符 → 限制为最大宽度
            size = new Vector2(refContentRtSize.x, preferredHeight);
        }
            
        TmpRefContentText.text = "";
        return size;
    }

    private string GetChatItemPrefabPath(int idx)
    {
        var item = scrollView.Items[idx];

        if (item is ChatItemModel chatItem)
        {
            if (chatItem.ItemType == ChatItemType.Timeline)
            {
                return "Chat/Items/TimeLine";
            }
            
            switch (chatItem.ChatData.CurChatType)
            {
                case ChatType.Text:
                case ChatType.Template:
                case ChatType.Share:
                    if (chatItem.ShareType == UChatShareType.JoinRoom)
                    {
                        return chatItem.ItemType == ChatItemType.Other ? "Chat/Items/ChatItemJoinRoomOther" : "Chat/Items/ChatItemJoinRoomSelf";
                    }
                    return chatItem.ItemType == ChatItemType.Other ? "Chat/Items/ChatItemOther" : "Chat/Items/ChatItemSelf";
                case ChatType.GuildRecruit:
                    return chatItem.ItemType == ChatItemType.Other ? "Chat/Items/ChatItemGuildRecruitOther" : "Chat/Items/ChatItemGuildRecruitSelf";
            }
        }

        return "";
    }

    private void OnCurChatContentVMChanged()
    {
        ChangeEmojiContentState(false);
        
        if (CurChatContentItemModel == null)
        {
            NoContentTipObj.SetActive(true);
            return;
        }

        long curChatContentItemModelId = CurChatContentItemModel.Id;
        var isRecruit = curChatContentItemModelId == (long)ChannelType.Recruit;
        /*ChatContentRt.offsetMin = isRecruit ? new Vector2(0, -70) : new Vector2(0, 390);*/
        chatTitle.gameObject.SetActive(true);
        bool isPrivate = curChatContentItemModelId >= (long)ChannelType.Private; // curChatContentItemModelId有可能是通过私聊传过来的玩家id
        var isChannel = isPrivate || curChatContentItemModelId < (long) ChannelType.Private;
        if (isChannel)
        {
            PrivateTabsPartObj.SetActive(isPrivate);
            var isRecruitTab = isRecruit;
            InputPartObj.SetActive(!isRecruitTab);
            var channelType = isPrivate ? ChannelType.Private : (ChannelType)curChatContentItemModelId;
            chatTitle.text = DH.UChat.UChat.Instance.ChatAdapter.GetTipContent(channelType.ToString());
        }

        RefreshPrivateChannelState();
    }

    private void RefreshPrivateChannelState()
    {
        if (CurChatContentItemModel == null)
        {
            return;
        }
        
        var isChannel = CurChatContentItemModel.Id < (long) ChannelType.Private;
        if (isChannel)
        {
            return;
        }
        
        InputPartObj.SetActive(PrivateChannelsCount > 0);
    }

    private void OnChatTipsTypeChanged()
    {
        JumpButton.gameObject.SetActive(tipsType > ChatTipsType.None);
        
        switch (tipsType)
        {
            case ChatTipsType.BackBottom:
                JumpButtonText.text = chatAdapter.GetTipContent("BackBottom");
                break;
            case ChatTipsType.NewMessage:
                JumpButtonText.text = chatAdapter.GetTipContent("NewMessageCount", CurChatContentItemModel.TipsNewMsgCount);
                break;
            case ChatTipsType.NewAtMeMessage:
                JumpButtonText.text = chatAdapter.GetTipContent("AtMeTip");
                break;
        }
    }

    #region 复制粘贴按钮

    private string pasteTargetContent;
    private bool pasteObjState = false;

    private void ShowPasteObj()
    {
        pasteTargetContent = DeviceUtility.PasteTextByClipboard();

        if (!string.IsNullOrEmpty(pasteTargetContent))
        {
            pasteTargetContent = pasteTargetContent.Replace('<', '＜');
            pasteTargetContent = pasteTargetContent.Replace('>', '＞');
        }

        pasteObjState = true;
        PastePartRt.gameObject.SetActive(true);

        var pos = Input.compositionCursorPos;
        var inputRt = InputPartObj.transform as RectTransform;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(inputRt, pos, uiCamera, out var localPos))
        {
            PastePartRt.localPosition = new Vector3(localPos.x, PastePartRt.localPosition.y, 0);
        }
    }

    private void HidePasteObjWhenInput(string str)
    {
        HidePasteObj();
    }

    private void HidePasteObj()
    {
        if (pasteObjState)
        {
            pasteObjState = false;
            PastePartRt.gameObject.SetActive(false);
            InputField.Select();
        }
    }

    private void OnPasteBtnClick()
    {
        HidePasteObj();
        //激活InputField输入功能，在输入字符串以后才能将光标设置到最后
        if (KeyboardHelper.HandleInputEmoji(InputField, pasteTargetContent, -1))
        {
            InputField.MoveTextEnd(false);
            InputField.ActivateInputField();
        }
    }

    #endregion

    #region Emoji Part

    private bool emojiContentShowing = false;
    private float emojiContentHeight = 270f;
    private TMP_TextEventHandler emojiTxtEvent;

    private void InitEmojiInput()
    {
        emojiContentHeight = EmojiContent.sizeDelta.y;
        EmojiButton.onClick.AddListener(OnEmojiButtonClick);
        EmojiCloseBtn.onClick.AddListener(OnCloseEmojiButtonClick);
        emojiTxtEvent = EmojiTxt.GetComponent<TMP_TextEventHandler>();
        emojiTxtEvent.onLinkSelection.AddListener(OnEmojiLinkSelection);

        EmojiTxt.text = GenerateEmojiContent();
        InitEmojiFilter();
    }

    private string GenerateEmojiContent()
    {
        StringBuilder emojiSB = new StringBuilder();
        var list = ChatEmojiConfig.GetEmojiList();
        
        for(int i = 0; i < list.Count; ++i)
        {
            emojiSB.Append($"<link={i}>{list[i]}</link>");
        }

        return emojiSB.ToString();
    }

    private void InitEmojiFilter()
    {
        if (!EmojiFilter.HasInit)
        {
            StringBuilder emojiSB = new StringBuilder();
            var list = ChatEmojiConfig.GetEmojiList();
        
            for(int i = 0; i < list.Count; ++i)
            {
                emojiSB.Append(list[i]);
            }
  
            EmojiFilter.InitEmojiArray(emojiSB.ToString(), UChatEmojiFilter.FilterEmojis);
        }
    }

    private void ChangeEmojiContentState(bool show)
    {
        if (emojiContentShowing == show)
        {
            return;
        }

        emojiContentShowing = show;
        EmojiContent.gameObject.SetActive(emojiContentShowing);

        if (show)
        {
            // 输入栏贴在消息区底部，腾出一个表情面板的高度即可
            ChatContentRt.sizeDelta = new Vector2(msgContentSize.x, msgContentSize.y - emojiContentHeight);
        }
        else
        {
            ChatContentRt.sizeDelta = msgContentSize;
        }
        
        scrollView.Jump2Start();
    }

    private void OnEmojiButtonClick()
    {
        ChangeEmojiContentState(!emojiContentShowing);
    }

    private void OnCloseEmojiButtonClick()
    {
        ChangeEmojiContentState(false);
    }

    private void OnEmojiLinkSelection(string linkID, string linkTxt, int index)
    {
        //激活InputField输入功能，在输入字符串以后才能将光标设置到最后
        var caretPosition = InputField.selectionStringAnchorPosition;
        var success = KeyboardHelper.HandleInputEmoji(InputField, ChatEmojiConfig.GetEmojiByIndex(int.Parse(linkID)), -1);
        if (!success)
            return;
        InputField.onEndEdit.Invoke("");

        if (InputField.caretPosition <= caretPosition)
            InputField.caretPosition += 1;
    }

    #endregion

    private async UniTask OnLanguageChanged()
    {
        NoContentTitleText.text = chatAdapter.GetTipContent("NoChatContent");
        Placeholder.text = chatAdapter.GetTipContent("InputFieldPlaceholder");
        SendBtnText.text = chatAdapter.GetTipContent("Send");
    }
}
