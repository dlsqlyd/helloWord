#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using SP.Framework;
using UnityEngine;
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif
#if BEEWORD_DH_ONLINE
using DH.HotService;
#endif
using Slot.Data;
using System.Threading;
using UnityEngine.SceneManagement;
using SceneManager = SP.Framework.SceneManager;

namespace Slot.Game
{
    public class GmBtnUI : MonoBehaviour
    {
        public UIDragEvent gmBtn;

        private RectTransform gmSc;
        private Vector2 oldVector2;
        private float downTime;
        private float interalTime = 0.1f;
        public void Start()
        {
            oldVector2 = new Vector2(0, 0);
            downTime = 0;
            gmSc = gmBtn.gameObject.GetComponent<RectTransform>();
            gmBtn.AddTouchEventListener(OnTouchGmBtn);
#if BEEWORD_DH_ONLINE
            if (StartupEntry.Instance.StartupConfig == null)
                gameObject.SetActive(true);
            else
            {
                bool publish = StartupEntry.Instance.StartupConfig.EnableRelease || HotUpdateUtils.IsReviewCluster() || DataCenter.GmData.SimulateEnvironment;
                gameObject.SetActive(!publish);
            }
#else
            gameObject.SetActive(false);
#endif
#if UNITY_WEBGL || WECHAT_MINI
#else
            if (GameObject.Find("Debug(Clone)") == null && gameObject.activeSelf)
            {
                ManagerCenter.ResMgr.InstantiateSync("prefabs/ui/debug/Debug.prefab");
            }
#endif
        }

        private void OnTouchGmBtn(UITouchEventType uiTouchEventType, float x, float y)
        {
            if (uiTouchEventType == UITouchEventType.Drag)
            {
                downTime += interalTime;
                if (oldVector2.x != x || oldVector2.y != y)
                {
                    oldVector2.x = x;
                    oldVector2.y = y;
                    var woldPosition = ManagerCenter.UiMgr.uiCamera.ScreenToWorldPoint(oldVector2);
                    var convertPosition = this.transform.InverseTransformPoint(woldPosition);
                    gmSc.anchoredPosition = convertPosition;
                }
            }
            else if (uiTouchEventType == UITouchEventType.DragCancelUp
            || uiTouchEventType == UITouchEventType.UpInside
            || uiTouchEventType == UITouchEventType.UpOutside
            || uiTouchEventType == UITouchEventType.DragCancelUp
            || uiTouchEventType == UITouchEventType.DragUp)
            {
                Scene currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                if (currentScene.name == "test_scene" || currentScene.name == "battle_scene")
                {
                    BaseUI baseUI = ManagerCenter.UiMgr.GetTopUI();
                    if(baseUI is BattleGmUI)
                        ManagerCenter.UiMgr.CloseUI(GmController.Instance.BattleGmUiPath);
                    else
                        GmController.Instance.OpenBattleGmUI();
                }

                else if (downTime <= interalTime)
                {
                    BaseUI baseUI = ManagerCenter.UiMgr.GetTopUI();
                    if(baseUI is GmUI)
                        ManagerCenter.UiMgr.CloseUI(GmController.Instance.GmUiPath);
                    else
                        GmController.Instance.OpenGmUI();
                    
                }
                downTime = 0;
            }
        }
    }
}
#endif  // [disabled]
