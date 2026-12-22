#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using Slot.Config;
using Slot.Data;
using UnityEngine;
using System;
namespace Slot.Game
{
    public class CommonRewardCountSettingInfo
    {
        /// <summary> 当前数量 </summary>
        public long CurNum;
        /// <summary> 最大数量 </summary>
        public long MaxNum;
        /// <summary> 最大数量 </summary>
        public long MinNum;
        public long StepNum;
        public string Title;
        public string Tips;
        public RewardData RewardData;

        /// <summary> 确认按钮回调 </summary>
        public Action<long> OnConfirmCallback;
        /// <summary> 取消按钮回调 </summary>
        public Action OnCancleCallback;
        public void SetData(long curNum, long maxNum, long minNum, long stepNum, RewardData reward)
        {
            CurNum = curNum;
            MaxNum = maxNum;
            MinNum = minNum;
            StepNum = stepNum;
            RewardData = reward;
        }

        public void SetUIData(string title, string tip, Action<long> confireCall, Action cancleCall)
        {
            Title = title;
            Tips = tip;
            OnConfirmCallback = confireCall;
            OnCancleCallback = cancleCall;
        }
    }

}
#endif  // [disabled]
