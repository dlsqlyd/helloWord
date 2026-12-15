using DH.UIFramework;
using UnityEngine.UI;

public class MainUIInfoView : BaseItemView
{
    public Button button;

    public override void Create()
    {
        DH.UChat.UChat.Instance.ChatAdapter.RefreshTMPFont(gameObject);
        this.SetDataContext(DH.UChat.UChat.Instance.ChatVM);
        button.onClick.AddListener(() =>
        {
            DH.UChat.UChat.Instance.Open();
        });
    }
}
