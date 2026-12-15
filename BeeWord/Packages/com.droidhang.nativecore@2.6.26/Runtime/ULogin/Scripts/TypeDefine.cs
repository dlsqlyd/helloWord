using System.Net.Mime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DH.NativeCore
{
    /// <summary>
    /// 游戏启动方式枚举
    /// </summary>
    public enum ActivityStartType
    {
        //正常从游戏icon启动
        Application = 0,
        //从通知启动
        Notice = 1,
    }
}
