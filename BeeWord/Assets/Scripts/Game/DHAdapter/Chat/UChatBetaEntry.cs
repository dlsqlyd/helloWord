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
        
        DH.UChat.UChat.Instance.Open();
        ChatGuildBridge.RefreshRedPoint(false);
    }
}
