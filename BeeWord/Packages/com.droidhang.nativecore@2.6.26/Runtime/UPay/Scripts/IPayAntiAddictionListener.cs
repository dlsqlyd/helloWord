using System.Collections;
using System.Collections.Generic;
using DH.Foundations.Event;
using UnityEngine;

/// <summary>
/// 防沉迷接口
/// </summary>
public interface IPayAntiAddictionListener
{
    /// <summary>
    /// 防沉迷检测失败回调
    /// </summary>
    /// <param name="errorMsg">原生层返回的错误信息</param>
    void OnPayBeforeCheckFailed(string errorMsg);
        
    /// <summary>
    /// 防沉迷检测成功的回调，项目接受后，开始把结果透传回项目组
    /// </summary>
    /// <param name="json">原生层的回调结果Json</param>
    void OnPayBeforeCheckSuccess(string json);
}
