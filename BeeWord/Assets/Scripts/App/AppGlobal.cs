using System.Collections;
using System.Collections.Generic;
using DHFramework;
using UnityEngine;
public class AppGlobal
{
    public MonoBehaviour GlobalMono;
    
    public ShaderVariantCollection ShaderVariantCollection;
    
    #if DH_DEBUG
    public Benchmark StartupTimer;
    #endif

    private static AppGlobal _instance;
    public static AppGlobal Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new AppGlobal();
            }
            return _instance;
        }
    }
    
#if DH_DEBUG
    public void BeginWatch()
    {
        StartupTimer = new Benchmark("[Startup] 前面启动时间监控");
    }
    
    public void EndWatch()
    {
        StartupTimer.Dispose();
        StartupTimer = null;
    }
#endif
}