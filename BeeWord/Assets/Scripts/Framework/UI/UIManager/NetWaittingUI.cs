using UnityEngine;
using SP.Base;

namespace SP.Framework
{
    public class NetWaittingUI : MonoBehaviour
    {
        public GameObject animationObj;

        private Canvas canvas;
        private int startSId;

        private void Awake()
        {
            canvas = GetComponent<Canvas>();
        }

        public void Show(bool showAnimation = true)
        {
            canvas.enabled = true;

            HideAnimation();
            ClearSId();
            if (!showAnimation)
            {
                return;
            }
            startSId = RETime.Instance.CreateSchedule(() =>
            {
                ShowAnimation();
            }, 1.5f);
        }

        private void ShowAnimation()
        {
            animationObj.SetActive(true);
        }

        private void HideAnimation()
        {
            if (animationObj)
            {
                animationObj.SetActive(false);
            }
        }

        public void Close()
        {
            Clear();

            HideAnimation();

            if (canvas)
            {
                canvas.enabled = false;
            }
        }

        public void Clear()
        {
            ClearSId();
        }

        private void ClearSId()
        {
            if (startSId > 0)
            {
                RETime.Instance.UnSchedule(startSId);
                startSId = 0;
            }
        }
    }
}