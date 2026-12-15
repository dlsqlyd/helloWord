using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;


/// <summary>
/// 日志文件模块，使用多线程来进行写日志文件
/// </summary>
namespace BGame.Battle.Log
{
    public class LogFileModule
    {
        private static LogFileModule sLogFileModule;
    
        /// <summary>
        /// 开启写日志
        /// </summary>
        public static void Open()
        {
#if UNITY_EDITOR
            if (sLogFileModule == null)
            {
                sLogFileModule = new LogFileModule();
            }
#endif          
        }
    
        public static void Close()
        {
#if UNITY_EDITOR
            if (sLogFileModule != null)
            {
                sLogFileModule.Dispose();
                sLogFileModule = null;
            }
#endif   
        }
    
        public static void WriteToFile(string logString)
        {
            if (sLogFileModule == null)
                return;
            sLogFileModule.m_ConcurrentQueue.Enqueue(new LogData() { log = logString, trace = "", level = LogType.Log });
            sLogFileModule.m_ManualResetEvent.Set();
        }

//         public static void WriteToFile(TestUnit data, string fileName)
//         {
// #if !UNITY_EDITOR
//     return;
// #endif   
//             var json = JsonConvert.SerializeObject(data);
//             string path = Path.Combine(Application.streamingAssetsPath + $"/../../Logs/orgin/{fileName}.txt");
//             string directory = Application.streamingAssetsPath + "/../../Logs/orgin/";
//             if (!Directory.Exists(directory))
//             {
//                 Directory.CreateDirectory(directory);
//             }
//             File.WriteAllText(path, json);
//         }

        public static LocalTempMsgData ReadLocalMsgFile(string fileName)
        {
            string path = Path.Combine(Application.streamingAssetsPath + $"/../../TestUnit/{fileName}.txt");
            var alltext = File.ReadAllText(path);
            LocalTempMsgData data = JsonConvert.DeserializeObject<LocalTempMsgData>(alltext);
            return data;
        }

        #region 私有
    
        private class LogData
        {
            public string log { get; set; }
            public string trace { get; set; }
            public LogType level { get; set; }
        }
    
        private StreamWriter m_StreamWriter;
        private readonly ManualResetEvent m_ManualResetEvent;
        private readonly ConcurrentQueue<LogData> m_ConcurrentQueue; // 安全队列
        private bool m_ThreadRunning;
    
        private LogFileModule()
        {
            var logFileName = string.Format("zysy-logmsg-{0}.log", DateTime.Now.ToString("yyyyMMddHHmmss"));
            var logFilePath = Path.Combine(Application.streamingAssetsPath + "/../../Logs/", logFileName);
            m_StreamWriter = new StreamWriter(logFilePath);
    
            m_ManualResetEvent = new ManualResetEvent(false);
            m_ConcurrentQueue = new ConcurrentQueue<LogData>();
            m_ThreadRunning = true;
    
            Application.logMessageReceivedThreaded += OnLogMessageReceivedThreaded;
            var fileThread = new Thread(FileLogThread);
            fileThread.Start();
        }
    
        private void Dispose()
        {
            Application.logMessageReceivedThreaded -= OnLogMessageReceivedThreaded;
    
            m_ThreadRunning = false;
            m_ManualResetEvent.Set();
            m_StreamWriter.Close();
            m_StreamWriter = null;
        }
    
        private void OnLogMessageReceivedThreaded(string logString, string stackTrace, LogType type)
        {
            m_ConcurrentQueue.Enqueue(new LogData() { log = logString, trace = stackTrace, level = type });
            m_ManualResetEvent.Set();
        }
    
        private void FileLogThread()
        {
            while (m_ThreadRunning)
            {
                m_ManualResetEvent.WaitOne();
    
                if (m_StreamWriter == null)
                {
                    break;
                }
    
                LogData msg;
                while (m_ConcurrentQueue.Count > 0 && m_ConcurrentQueue.TryDequeue(out msg))
                {
                    if (msg.level == LogType.Log)
                    {
                        m_StreamWriter.Write("LogStart1----");
                        m_StreamWriter.Write(msg.log);
                    }
                    else if (msg.level == LogType.Warning)
                    {
                        m_StreamWriter.Write("LogStart2----");
                        m_StreamWriter.Write(msg.log);
                    }
                    else
                    {
                        m_StreamWriter.Write("LogStart3----");
                        m_StreamWriter.Write(msg.log);
                        m_StreamWriter.Write('\n');
                        m_StreamWriter.Write(msg.trace);
                    }
    
                    m_StreamWriter.Write("\r\n");
                }
                m_StreamWriter.Flush();
    
                m_ManualResetEvent.Reset();
                Thread.Sleep(1);
            }
        }
    
        #endregion
    }
}