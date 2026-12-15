using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class TestSyncThread : MonoBehaviour
{
    private struct CMD
    {
        public int cmd;
    }
    
    private Thread backgroundThread;
    private readonly AutoResetEvent mainThreadResetEvent = new AutoResetEvent(false);
    private readonly ConcurrentQueue<CMD> cmdQueue = new ConcurrentQueue<CMD>();
    private CMD currentCMD;

    // Start is called before the first frame update
    void Start()
    {
        currentCMD = new CMD(){ cmd = 1,};
        
        backgroundThread = new Thread(new ThreadStart(BackgroundLoop))
        {
            IsBackground = true, 
            Name = "BG"
        };
        
        backgroundThread.Start();
    }

    private void OnDestroy()
    {
        mainThreadResetEvent.Dispose();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Test1()
    {
        Debug.Log($"Click ... 1");

        currentCMD.cmd += 1;
        
        cmdQueue.Enqueue(new CMD(){ cmd = 1});
        
        mainThreadResetEvent.WaitOne(3000);
        
        Debug.Log($"{Thread.CurrentThread.Name} --- 1, {currentCMD.cmd}");
    }

    public void Test2()
    {
        Debug.Log($"Click ... 2");
        
        cmdQueue.Enqueue(new CMD(){ cmd = 2 });

        mainThreadResetEvent.WaitOne(3000);
        
        Debug.Log($"{Thread.CurrentThread.Name} --- 2");
    }
    
    private void BackgroundLoop()
    {
        while (true)
        {
            if (!cmdQueue.TryDequeue(out CMD result))
            {
                continue;
            }
            
            switch (result.cmd)
            {
                case 1:
                    Thread.Sleep(1000);
                    Debug.Log($"{Thread.CurrentThread.Name} --- {result.cmd}");
                    mainThreadResetEvent.Set();
                    break;
                
                case 2:
                    Debug.Log($"{Thread.CurrentThread.Name} --- {result.cmd}");
                    mainThreadResetEvent.Set();
                    break;
            
                default:
                    break;
            }   
        }
    }
    
}
