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

namespace Slot.Game
{
    public class PointObj : MonoBehaviour
    {
        protected RedPointType redPointType;

        public UIClickEvent uiClickEvent; //点击后会判断是否移除红点 如果没有可以不绑定，

        public RPListenerId rpListenerId;
        public Vector3 offset = Vector3.zero;

        public RPLiftType liftType;

        protected string pointRes = "prefabs/ui/common/Point/redPoint.prefab";

        private bool isRegisterListener = false;

        public void OnEnable()
        {
            if (rpListenerId > 0)
            {
                uiClickEvent?.AddBackClickListener(OnRedPointClick);
                if (!isRegisterListener)
                {
                    isRegisterListener = true;
                    DataEvent.RedPointContainer.AddListener<RedPointData>(rpListenerId, OnRedPointListener);
                }
                //必须先监听事件 再调用AddListenerId
                DataCenter.RedPointData.AddListenerId(rpListenerId, liftType);
            }
        }

        /// <summary>
        /// 和ClearData成对掉用
        /// </summary>
        public void InitPointData(RPListenerId listenerId, RPLiftType lift, UIClickEvent clickEvent)
        {
            if (rpListenerId == listenerId)
                return;
            rpListenerId = listenerId;
            liftType = lift;
            uiClickEvent = clickEvent;

            uiClickEvent?.AddBackClickListener(OnRedPointClick);
            isRegisterListener = true;
            DataEvent.RedPointContainer.AddListener<RedPointData>(rpListenerId, OnRedPointListener);
            //必须先监听事件 再调用AddListenerId
            DataCenter.RedPointData.AddListenerId(rpListenerId, liftType);
        }

        /// <summary>
        /// 和InitPointData成对掉用
        /// </summary>
        public void ClearData()
        {
            string name = "red_point" + (int)rpListenerId;
            var redUI = this.transform.Find(name);
            if (redUI)
                GameObject.DestroyImmediate(redUI.gameObject);
            uiClickEvent?.RemoveBackClickListener();
            isRegisterListener = false;
            DataEvent.RedPointContainer.RemoveListener<RedPointData>(rpListenerId, OnRedPointListener);
            rpListenerId = 0;
        }

        public void OnDisable()
        {
            uiClickEvent?.RemoveBackClickListener();
            isRegisterListener = false;
            DataEvent.RedPointContainer.RemoveListener<RedPointData>(rpListenerId, OnRedPointListener);
        }

        private void OnRedPointClick()
        {
            DataCenter.RedPointData.ClickRedPoint(rpListenerId);
        }

        private void OnRedPointListener(RedPointData redPointData)
        {
            if (redPointData.TotalNum > 0)
            {
                string name = "red_point" + (int)rpListenerId;
                var redUI = this.transform.Find(name);
                if (redUI == null)
                {
                    ManagerCenter.ResMgr.InstantiateAsync(pointRes, this.transform, false, (gameObject) =>
                    {
                        if (GameUtils.IsNull(this))
                            return;
                        if (this.transform && this.transform.Find(name))
                        {
                            ManagerCenter.ResMgr.ReleaseInstance(gameObject);
                            return;
                        }
                        if (redPointData.TotalNum <= 0)
                        {
                            ManagerCenter.ResMgr.ReleaseInstance(gameObject);
                            return;
                        }


                        gameObject.name = name;
                        gameObject.SetActive(true);
                        RectTransform rtf = gameObject.GetComponent<RectTransform>();
                        rtf.anchorMin = Vector2.one;
                        rtf.anchorMax = Vector2.one;
                        rtf.anchoredPosition = Vector3.one * -15;
                        rtf.localPosition =  rtf.localPosition + offset;

                    });
                }
            }
            else
            {
                string name = "red_point" + (int)rpListenerId;
                var redUI = this.transform.Find(name);
                if (redUI)
                    GameObject.DestroyImmediate(redUI.gameObject);
            }
            OnPointRefresh(redPointData);
        }

        protected virtual void OnPointRefresh(RedPointData redPointData)
        {

        }
    }
}
#endif  // [disabled]
