using Qd.Proto;
using System;
using UnityEngine;

namespace SP.Framework
{
    public enum UIState
    {
        Show,
        Hide,
    }
    
    public class UIObject : MonoBehaviour
    {
        public UIObject []uiObjects;
        protected BaseUI baseUI;
        
        public UIState uIState;
        [HideInInspector]
        public int Param1 = 0;
        [HideInInspector]
        public int Param2 = 0;

        public void InitState()
        {
            uIState = UIState.Hide;
        }
        
        public void SetObjActive(bool state)
        {
            UIState eState = state ? UIState.Show : UIState.Hide;
            if (eState == uIState) return;

            uIState = eState;
            gameObject.SetActive(state);

            if (uIState == UIState.Show)
            {
                OnShow();
            }
            else
            {
                OnHide();
            }
        }
        
        public virtual void OnHide() { }
        public virtual void OnShow() { }
        
        public void SetBaseUI(BaseUI baseUI)
        {
            this.baseUI = baseUI;
            SetBaseUIChild(this.baseUI);
        }

        public void SetBaseUIChild(BaseUI baseUI)
        {
            if(uiObjects != null)
            {
                foreach(var obj in uiObjects)
                {
                    if(obj == null)
                    {
                        int c = 0;
                    }
                    obj.SetBaseUI(baseUI);
                    obj.SetBaseUIChild(baseUI);
                } 
            }
        }

        public virtual void Init() { } 
        public void InitChild()
        {
            if(uiObjects != null)
            {
                foreach(var obj in uiObjects)
                {
                    obj.Init();
                    obj.InitChild();
                }
            }
        }

        public virtual void Refresh() { }
        public virtual void RefreshContent() {}
        public void RefreshChild()
        {
            if(uiObjects != null)
            {
                foreach(var obj in uiObjects)
                {
                    obj.Refresh();
                    obj.RefreshChild();
                }
            }
        }
        //用于处理多语言改变
        public virtual void LanguageChange() { }
        public void LanguageChangeChild()
        {
            if(uiObjects != null)
            {
                foreach(var obj in uiObjects)
                { 
                    obj.LanguageChange();
                    obj.LanguageChangeChild();
                }
            }
        }
        public virtual void InitEventListener() { }
        public void InitEventListenerChild()
        {
            if(uiObjects != null)
            {
                foreach(var obj in uiObjects)
                {
                    obj.InitEventListener();
                    obj.InitEventListenerChild();
                }
            }
        }
        public virtual void RemoveEventListener() { }
        public void RemoveEventListenerChild()
        {
            if(uiObjects != null)
            {
                foreach(var obj in uiObjects)
                {
                    obj.RemoveEventListener();
                    obj.RemoveEventListenerChild();
                } 
            }
        }
        public virtual void OnClose() { }
        public void OnCloseChild()
        {
            if(uiObjects != null)
            {
                foreach(var obj in uiObjects)
                {
                    obj.OnClose();
                    obj.OnCloseChild();
                } 
            }
        } 

        public virtual void Clear(){
            ClearChild();
        }
        
        public void ClearChild()
        {
            if(uiObjects != null)
            {
                foreach(var obj in uiObjects)
                {
                    obj.Clear();
                    obj.ClearChild();
                } 
            }
        }
        internal void ReleaseRes()
        {
            if (!ReferenceEquals(null, uiObjects))
            {
                foreach (var uiObj2 in uiObjects)
                {
                    uiObj2.ReleaseRes();
#if BEEWORD_DH_ONLINE
                    DH.Asset.AssetsManager.ReleaseInstance(uiObj2.gameObject);
#else
                    UnityEngine.Object.Destroy(uiObj2.gameObject);
#endif
                }
            }
        }
    }
}