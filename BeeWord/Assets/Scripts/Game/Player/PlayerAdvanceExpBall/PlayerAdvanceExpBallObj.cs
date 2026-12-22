#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Slot.Game
{
    public class PlayerAdvanceExpBallObj : UIObject, IPointerEnterHandler
    {
        public Image ballImg;
        public UIClickEvent e_ballBtn; //root/e_ball_btn
        public TextMeshProUGUI e_numTxt; //root/e_num_txt
        public GameObject openEffectGo;
        public GameObject loopEffectGo;
        public GameObject getEffectGo;//魔核使用生成的特效
        public int AddCount { get; private set; }
        private bool isOpened = false;
        private bool isFlyed = false; //是否飞出了经验
        private Action<PlayerAdvanceExpBallObj> cb;
        private PlayerAdvanceExpBallObj openBall; 
        public long Num { get; private set; }
        public bool InUsing { get; private set; }
        // private Vector2 dragNormalized;
        [SerializeField] private int type; // 1:黑球 2:红球

        public void Init(Action<PlayerAdvanceExpBallObj> cb)
        {
            this.cb = cb;
            e_ballBtn.AddClickListener(OnBallBtn);
            InUsing = false;
        }

        public void OnReceiveUseMsg(int typ)
        {
            if (openBall != this) return;
            if (isFlyed) return;
            OpenExpBall();
        }
        /// <summary>
        /// 设置数据
        /// </summary>
        /// <param name="num">经验数字</param>
        /// <param name="cb">回调</param>
        public void SetData(long num)
        {
            InUsing = true;
            Num = num;
            isOpened = false;
            isFlyed = false;
            e_numTxt.text = GameUtils.Num2Str(num);
            gameObject.SetActive(true);
        }

        public void AddNum(long num)
        {
            Num += num;
            e_numTxt.text = GameUtils.Num2Str(Num);
            AddCount++;
        }

        protected void OnBallBtn()
        {
            if (isOpened) return;
            isOpened = true;
            openBall = this;
            PlayerAdvanceController.Instance.SendPlayerAdvanceUse(type, Num);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.dragging || Input.GetMouseButton(0))
            {
                if (isOpened) return;
                isOpened = true;
                openBall = this;
                PlayerAdvanceController.Instance.SendPlayerAdvanceUse(type, Num);
                // dragNormalized = eventData.delta.normalized;
            }
        }

        public void OpenExpBall()
        {
            // float angle = Mathf.Atan2(dragNormalized.y, dragNormalized.x) * Mathf.Rad2Deg;
            // daoEffectGo.transform.rotation = Quaternion.Euler(0f, 0f, angle-90f);
            
            openEffectGo.gameObject.SetActive(true);
            ballImg.enabled = false;
            e_numTxt.gameObject.SetActive(false);
            loopEffectGo.SetActive(false);
            cb?.Invoke(this);
            isFlyed = true;
            InUsing = false;
            RETime.Instance.CreateSchedule(() =>
            {
                // dragNormalized = Vector2.zero;
                openEffectGo.gameObject.SetActive(false);
                ballImg.enabled = true;
                e_numTxt.gameObject.SetActive(true);
                loopEffectGo.SetActive(true);
                ResetBall();
            }, 1f);
        }

        public void ResetBall()
        {
            AddCount = 0;
            Num = 0;
            InUsing = false;
            isOpened = false;
            openBall = null;
            gameObject.SetActive(false);
        }
    }
}
#endif  // [disabled]
