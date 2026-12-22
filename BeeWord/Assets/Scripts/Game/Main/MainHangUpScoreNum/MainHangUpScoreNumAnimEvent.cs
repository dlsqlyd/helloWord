#if false  // [disabled] Config/Proto/Data 宸插垹闄わ紝妯℃澘鍔熻兘鏁翠綋娉ㄨВ
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainHangUpScoreNumAnimEvent : MonoBehaviour
{
    private Action upAnimFirstComplete;
    private Action upAnimSecondComplete;
    private Action upAnimThirdComplete;

    private Action downOneChangeTargetEvent;
    private Action downOneCompleteEvent;
    private Action downTwoChangeNextEvent;
    private Action downTwoChangeTargetEvent;
    private Action downTwoCompleteEvent;

    public void SetUpFirstAnimEvent(Action callback)
    {
        upAnimFirstComplete = callback;
    }

    public void SetUpSecondAnimEvent(Action callback)
    {
        upAnimSecondComplete = callback;
    }

    public void SetUpThirdAnimEvent(Action callback)
    {
        upAnimThirdComplete = callback;
    }




    public void SetDownOneChangeTargetEvent(Action callback)
    {
        downOneChangeTargetEvent = callback;
    }

    public void SetDownOneEndEvent(Action callback)
    {
        downOneCompleteEvent = callback;
    }

    public void SetDownTwoChangeNextEvent(Action callback)
    {
        downTwoChangeNextEvent = callback;
    }

    public void SetDownTwoChangeTargetEvent(Action callback)
    {
        downTwoChangeTargetEvent = callback;
    }

    public void SetDownTwoEndEvent(Action callback)
    {
        downTwoCompleteEvent = callback;
    }





    public void OnUpAnimFirstPlayEnd()
    {
        upAnimFirstComplete?.Invoke();
    }

    public void OnUpAnimSecondPlayEnd()
    {
        upAnimSecondComplete?.Invoke();
    }

    public void OnUpAnimThirdPlayEnd()
    {
        upAnimThirdComplete?.Invoke();
    }



    // 下半部分动画
    // 一个数字的时候，需要更换目标图标
    public void OnDownAnimOneNumberChangeTargetNum()
    {
        downOneChangeTargetEvent?.Invoke();
    }

    // 一个数字变化的时候动画播放完成
    public void OnDownAnimOneNumberEnd()
    {
        downOneCompleteEvent?.Invoke();
    }

    // 两个数字的时候，需要切换到下一个数字
    public void OnDownAnimTwoNumberChangeNextNum()
    {
        downTwoChangeNextEvent?.Invoke();
    }

    // 两个数字的时候，需要更换目标图标
    public void OnDownAnimTwoNumberChangeTargetNum()
    {
        downTwoChangeTargetEvent?.Invoke();
    }

    // 两个数字变化的时候动画播放完成
    public void OnDownAnimTwoNumberEnd()
    {
        downTwoCompleteEvent?.Invoke();
    }
}

#endif  // [disabled]
