using SP.Base;

namespace SP.Framework
{
    public abstract class BaseController<T> : Singleton<T>, ICleanable, IInitedable where T : class
    {
        protected override void OnCreate()
        {
            ManagerCenter.ControllerMgr.RegisterController<T>(this);
            Init();
        }

        protected override void OnDestroy()
        {
            ManagerCenter.ControllerMgr.UnRegisterController<T>(this);
            Clear();
        }

        public void Init()
        {
            InitController();
            InitEventListener();
        }

        public void Clear()
        {
            ClearController();
            RemoveEventListener();
        }

        public virtual void InitController() { }

        public virtual void ClearController() { }

        public virtual void InitEventListener() { }

        public virtual void RemoveEventListener() { }
    }
}