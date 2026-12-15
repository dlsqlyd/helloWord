using System;

namespace BGame.Battle
{
    public class Schedule
    {
        public Action Callback;
        public int sId;
        public float tick;
        public float inter;
        public bool repeat;
        public bool needRemove;
        public bool waitRemove;

        public void Clear()
        {            
            sId = 0;
            tick = 0;
            inter = 0;
            repeat = false;
            needRemove = false;
            waitRemove = false;

            ClearCallback();
        }

        private void ClearCallback()
        {
            var delegates = Callback?.GetInvocationList();
            for (int i = 0; i < delegates?.Length; i++)
            {
                Callback -= delegates[i] as Action;
            }

            Callback = null;
        }
    }
}