#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using SP.Framework;
using UnityEngine;
using Slot.Config;
using Slot.Game;

public class UChatBetaEntry : MonoBehaviour
{
    private UIClickEvent button;

    // Start is called before the first frame update
    void Start()
    {
        button = GetComponent<UIClickEvent>();
        button.AddClickListener(OpenChat);
    }

    void OpenChat()
    {
        if (!GameUtils.CheckModuleIsOpen((int)FunctionType.Chat, true))
        {
            return;
        }
        
#if BEEWORD_DH_ONLINE
        DH.UChat.UChat.Instance.Open();
#endif
        ChatGuildBridge.RefreshRedPoint(false);
    }
}

#endif  // [disabled]
