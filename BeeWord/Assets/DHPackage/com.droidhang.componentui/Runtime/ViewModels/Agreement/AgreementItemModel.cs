using Cysharp.Threading.Tasks;
using DH.UIFramework.Observables;
using DHFramework;
using DHFramework.Localization;
using UnityEngine.Networking;

public class AgreementItemModel : ObservableObject
{
    public string Content
    {
        get => content;
        set => Set(ref content, value);
    }
    
    public string TitleKey
    {
        get => titleKey;
        set => Set(ref titleKey, value);
    }
    
    private bool hasRequestUrl = false;
    private readonly string url;
    private string content;
    private string titleKey;
    
    public AgreementItemModel(string url, string titleKey)
    {
        this.titleKey = titleKey;
        this.url = url;
    }

    public void OnSelected()
    {
        GetAnnouncementContent().Forget();
    }
        
    private async UniTaskVoid GetAnnouncementContent()
    {
#if BEEWORD_DH_ONLINE
        if (hasRequestUrl)
        {
            return;
        }
                
        //download from network
        UnityWebRequest request = UnityWebRequest.Get(url);
        await request.SendWebRequest();
                
        switch (request.result)
        {
            case UnityWebRequest.Result.ConnectionError:
            case UnityWebRequest.Result.DataProcessingError:
                DHLog.Error($"[Agreement]:{url} Error: {request.error}");
                break;
            case UnityWebRequest.Result.ProtocolError:
                DHLog.Error($"[Agreement]:{url} Error: {request.error}");
                break;
            case UnityWebRequest.Result.Success:
                Content = request.downloadHandler.text;
                hasRequestUrl = true;
                break;
        }
                
        request.Dispose();
#else
        return;
#endif
    }
}
