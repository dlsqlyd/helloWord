using UnityEngine;
using System.Collections.Generic;
using System;

namespace BGame.Battle
{
    //public class DelaySchedule
    //{
    //    public Action Callback;
    //    public int RunFramework;

    //    public void Clear()
    //    {            
    //        RunFramework = 0;
    //        Callback = null;

    //    }
    //}

    //public class Schedule
    //{
    //    static Schedule ins;
    //    public static Schedule Instance
    //    {
    //        get
    //        {
    //            if (ins == null) 
    //            {   
    //                ins = new Schedule();
    //            }
    //            return ins;
    //        }
    //    } 

    //    private readonly List<DelaySchedule> delayFrameList = new List<DelaySchedule>(16);

    //    private int CurFrame;

    //    public void Update(int curFrame)
    //    {
    //        CurFrame = curFrame;
    //        UpdateDelayFrame();
    //    }

    //    /// 不能使用会有问题）
    //    private void UpdateDelayFrame()
    //    {
    //        // int count = delayFrameList.Count;
    //        // for (int i = 0; i < count; i++)
    //        // {
    //        //     DelaySchedule data = delayFrameList[i];
    //        //     if (data.RunFramework <= CurFrame)
    //        //     {
    //        //         data.Callback?.Invoke();
    //        //         data.RunFramework = -1;
    //        //     }
    //        // }
    //        // for (int i = count - 1; i >= 0; i--)
    //        // {
    //        //      DelaySchedule data = delayFrameList[i];
    //        //     if (data.RunFramework <= 0)
    //        //     {
    //        //         delayFrameList.Remove(data);
    //        //     }
    //        // }
    //    }

    //    /// <summary>
    //    /// 下一帧执行（不能使用会有问题）
    //    /// </summary>
    //    /// <param name="callback">下一帧回调</param>
    //    // public void AddDelayCallback(Action callback, int delayFrame)
    //    // {
    //    //     DelaySchedule data = new DelaySchedule();
    //    //     data.Callback = callback;
    //    //     data.RunFramework = CurFrame + delayFrame + 1;
    //    //     delayFrameList.Add(data);
    //    // }

    //    public void UnScheduleAll()
    //    {
    //        delayFrameList.Clear();
    //    }
    //}
}