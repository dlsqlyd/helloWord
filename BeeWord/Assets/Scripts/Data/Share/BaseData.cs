using SP.Base;
using Qd.Proto;

namespace Slot.Data
{
    public abstract class BaseData : IInitedable, ICleanable
    {
        public void Init()
        {
            InitData();
            InitEventListener();
        }

        public void Clear()
        {
            ClearData();
            RemoveEventListener();
        }

        protected virtual void InitData() { }

        protected virtual void ClearData() { }

        protected virtual void InitEventListener() { }

        protected virtual void RemoveEventListener() { }

        public virtual void HandleSync(RspSync syncData) { }

        public virtual void AfterSync() { }
    }
}