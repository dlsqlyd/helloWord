using UnityEngine;

public interface IMrAdapter
{
    void UploadAdData(string adId, int status, long startTime, long endTime);
    void ReportSceneToWeChat(int sceneId, int costTimeMs); 
    void RefreshTMPFont(GameObject obj);
    void OpenCustomer();
    void CleanAllFileCache();
}
