using System.Collections;
using System.Collections.Generic;
using DH.Foundations.Event;
using UnityEngine;

/// <summary>
/// 防沉迷接口
/// </summary>
public interface IPayAntiAddiction
{
    /// <summary>
    /// 支付前防沉迷检测
    /// </summary>
    /// <returns></returns>
    void PayBeforeCheck(decimal price);
}
