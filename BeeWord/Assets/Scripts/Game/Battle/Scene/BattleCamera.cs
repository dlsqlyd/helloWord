using UnityEngine;
using DG.Tweening;
#if !UNITY_WEBGL && !WECHAT_MINI
using UnityEngine.Rendering.Universal;
#endif
using BGame.Battle;

namespace Slot.Game
{
    public class BattleCamera : MonoBehaviour
    {
        public Camera battleTopCamera;
        public Camera battleMainCamera;
        private bool shaking;
        private Vector3 originPos;

        private void Awake()
        {
            originPos = transform.position;

            Adapte();
        }

        private void Adapte()
        {
            // float scaleBg = 0.92f; //在设计分辨  （1080X1920）的时候 并且相机窗口为8的情况下， 缩放0.67刚好展示所有背景图

            // float width = Screen.width;
            // float height = Screen.height;
            // float scaleWidth = width / height;

            // float size = (1080f / 1920) / scaleWidth * 11f;
            // battleTopCamera.orthographicSize = size;
            // battleMainCamera.orthographicSize = size;
            // scaleBg = scaleBg * (1080f / 1920) / scaleWidth;
            // if (scaleWidth > (1080f / 1920)) //设计分辨率
            // {
            //     float imageScale = 1440f / 2400f; //背景图宽高比
            //     float scale = scaleWidth / imageScale;
            //     scaleBg = scaleBg * scale;
            //     bg.localScale = new Vector3(scaleBg, scaleBg, 1);
            // }
            // else    
            //     bg.localScale = new Vector3(scaleBg, scaleBg, 1);

            float cameraSize = 9.6f;
            float realScale = 1f;
            if (Screen.width / (Screen.height * 1f) < 1080f / 1920f)
            {
                realScale = Screen.width / 1080f;
                cameraSize = cameraSize * Screen.height / 1920f / realScale; //1920 设计分辨率
                battleTopCamera.orthographicSize = cameraSize;
                battleMainCamera.orthographicSize = cameraSize;
            }
            //如果是防守方 要旋转180
            // if (BattleDataManager.Instance.CampSelf != CAMP_TYPE.CampAttack)
            // {
            //     battleMainCamera.transform.localEulerAngles = new Vector3(0, 0, 180);
            //     battleMainCamera.transform.localPosition = new Vector3(0, 1.16f / realScale, -8);
            // }
            // else
            // {
            //     battleMainCamera.transform.localPosition = new Vector3(0, -1.16f / realScale, -8);
            // }
        }

        public void Shake(float time = 0.8f, float strength = 0.3f, int vibrato = 20)
        {
            if (shaking)
            {
                return;
            }
            shaking = true;
            transform.DOShakePosition(time, new Vector3(0, strength, 0), vibrato).OnComplete(() =>
            {
                shaking = false;
                transform.position = originPos;
            });
        }

        public void AddCameraStack(Camera camera)
        {
#if !UNITY_WEBGL && !WECHAT_MINI
            var data = battleMainCamera.GetUniversalAdditionalCameraData();
            data.cameraStack.Add(camera);
#endif
        }
    }
}