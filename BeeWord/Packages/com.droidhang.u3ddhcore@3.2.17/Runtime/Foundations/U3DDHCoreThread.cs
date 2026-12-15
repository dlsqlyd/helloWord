#if !UNITY_WEBGL
using System.Collections.Concurrent;
using System.Threading;
using UnityEngine;
using UnityEngine.Profiling;

public interface IThreadService
{
    bool UpdateService();
}

public class U3DDHCoreThread
{
    private readonly ConcurrentDictionary<string,IThreadService> services = new ConcurrentDictionary<string,IThreadService>();
    
    #region Instance
        
    public static U3DDHCoreThread Instance
    {
        get { return Nested.instance; }
    }

    private U3DDHCoreThread()
    {
        Start();
    }
        
    private class Nested
    {
        internal static readonly U3DDHCoreThread instance = new U3DDHCoreThread();
            
        static Nested()
        {
                
        }
    }
        
    #endregion
    
    private Thread coreThread;

    private bool quitFlag = false;
    /// <summary>
    /// 主线程同步
    /// </summary>
    private readonly AutoResetEvent mainThreadResetEvent = new AutoResetEvent(false);
    private readonly ManualResetEvent quitEvent = new ManualResetEvent(false);
    
    internal readonly ManualResetEvent eventSignal = new ManualResetEvent(true);
    
    public void Start()
    {
        coreThread = new Thread(new ThreadStart(CoreThreadLoop))
        {
            IsBackground = true, 
            Name = nameof(U3DDHCoreThread)
        };
            
        coreThread.Start();
    }

    public void RegisterService(string name, IThreadService service)
    {
        services.TryAdd(name,service);
        eventSignal.Set();
    }

    public void UnregisterService(string name)
    {
        services.TryRemove(name,out var service);
    }
    
    public void Shutdown()
    {
        quitEvent.Set();
        mainThreadResetEvent.WaitOne();
        quitFlag = true;
        quitEvent.Reset();

        services.Clear();
        quitEvent?.Dispose();

        Debug.Log(nameof(U3DDHCoreThread) + "exit");
    }
    
    private void CoreThreadLoop()
    {
        Profiler.BeginThreadProfiling("Custom",nameof(U3DDHCoreThread));
        while (!quitFlag)
        {
            Profiler.BeginSample(nameof(U3DDHCoreThread));
            // execute every 10s
            WaitHandle.WaitAny(new WaitHandle[] { quitEvent,eventSignal}, 100000);
            
            Thread.Sleep(2);

            bool result = false;
            foreach (var service in services)
            {
                result |= service.Value.UpdateService();
            }

            if (!result && !quitFlag)
            {
                eventSignal.Reset();
            }

            mainThreadResetEvent.Set();
            Profiler.EndSample();
        }
        Profiler.EndThreadProfiling();
        eventSignal.Dispose();
        Debug.LogWarning($"{nameof(U3DDHCoreThread)} thread quit !!!");
    }
}
#endif
