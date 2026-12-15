using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DH.NativeCore;
using DHFramework;
using UnityEngine;

#if !UNITY_WEBGL && !WECHAT_MINI
using DHFramework.Download;
#endif

namespace DH.Launch
{
    public partial class TaskManager
    {
        private Queue<TaskBase> tasks = new Queue<TaskBase>();
        private TaskBase curTask;
        private object userData;
        private bool init = false;
        private int lastProgress = 0;
        private bool progressFinished = true;

        private Action needUpdateCallback;
        private Action noNeedUpdateCallback;
        private Action hotUpdateCompleteCallback;
        
        /// <summary>
        /// 初始化
        /// </summary>
        public void Init()
        {
            if (init)
            {
                Reset();
                return;
            }

            init = true;
            Reset();
        }

        /// <summary>
        /// 把一个任务加到执行列表里
        /// </summary>
        /// <param name="task"></param>
        public void AddTask(TaskBase task)
        {
            tasks.Enqueue(task);
        }

        /// <summary>
        /// 开始执行任务
        /// </summary>
        public void RunTask()
        {
            progressFinished = true;
            StartNextTask();
        }

        public void SetCallbacks(Action needUpdate, Action updateComplete, Action noNeedUpdate)
        {
            this.needUpdateCallback = needUpdate;
            this.noNeedUpdateCallback = noNeedUpdate;
            this.hotUpdateCompleteCallback = updateComplete;
        }

        public void TipRestartGame()
        {
            OpenMessageBox(LanguageId.DialogTitle, LanguageId.RestartGameContent, 
                yesCallback:Application.Quit, 
                yesBtnText:LanguageId.Confirm).Forget();
        }
        
        #region 启动UI

#if !UNITY_WEBGL && !WECHAT_MINI
        /// <summary>
        /// 下载过程中的回调
        /// </summary>
        /// <param name="info"></param>
        public void OnDownloadProgress(DetailInfo info)
        {
            string baseTextKey = "";
            switch (info.state)
            {
                case 1:
                    baseTextKey = LanguageId.DownloadState1;
                    break;
                case 2:
                    baseTextKey = LanguageId.DownloadState2;
                    break;
                case 3:
                    baseTextKey = LanguageId.DownloadState3;
                    break;
                case 4:
                    baseTextKey = LanguageId.DownloadState4;
                    break;
                case 5:
                    baseTextKey = LanguageId.DownloadState5;
                    break;
                case 6:
                    baseTextKey = LanguageId.DownloadState6;
                    break;
                case 7:
                    baseTextKey = LanguageId.DownloadState7;
                    break;
                case 8:
                    baseTextKey = LanguageId.DownloadState8;
                    break;
                case 9:
                    baseTextKey = LanguageId.DownloadState9;
                    break;
                case 10:
                    baseTextKey = LanguageId.DownloadState10;
                    break;
                case 11:
                    baseTextKey = LanguageId.DownloadState11;
                    break;
                case 12:
                    baseTextKey = LanguageId.DownloadState12;
                    break;
                case 13:
                    baseTextKey = LanguageId.DownloadState13;
                    break;
                case 14:
                    baseTextKey = LanguageId.DownloadState14;
                    break;
                case 15:
                    baseTextKey = LanguageId.DownloadState15;
                    break;
                case 16:
                    baseTextKey = LanguageId.DownloadState16;
                    break;
                case 17:
                    baseTextKey = LanguageId.DownloadState17;
                    break;
                case 18:
                    baseTextKey = LanguageId.DownloadState18;
                    break;
            }

            bool showSpeed = info.state == 5 || info.state == 11 || info.state == 14 || info.state == 12;
            var curSizeText = UDownload.GetReadableSize(info.currentLength);
            var maxSizeText = UDownload.GetReadableSize(info.totalLength);
            var speedText = UDownload.GetReadableSpeed(info.speed);
            
            RefreshProgress(info.progress);

            var baseText = StartupEntry.Instance.LanguageConfig.GetDataById(baseTextKey);
            if (showSpeed)
            {
                RefreshText(DHUtility.Format("{0}[{1}/{2}] {3}", baseText, curSizeText, maxSizeText, speedText));                
            }
            else
            {
                RefreshText(baseText);
            }
        }
#endif


        /// <summary>
        /// 刷新登录界面进度条
        /// </summary>
        /// <param name="progress"></param>
        private void RefreshProgress(float progress, bool fromZero = false, Action completeCallback = null)
        {
            if (StartupMainDlg.Instance)
            {
                var maxProcess = StartupEntry.Instance.startGameDll.MaxStartupProcess;
                StartupMainDlg.Instance.RefreshProgress(progress * maxProcess, fromZero, completeCallback);
            }
            else
            {
                completeCallback?.Invoke();
            }
        }

        /// <summary>
        /// 刷新登录界面文本显示
        /// </summary>
        /// <param name="progress"></param>
        private void RefreshText(string descText)
        {
            if (StartupMainDlg.Instance)
            {
                StartupMainDlg.Instance.RefreshText(descText);
            }
        }

        /// <summary>
        /// 用于游戏项目组合并使用我们StartupMainDlg的进度条
        /// </summary>
        /// <param name="descText">进度条下方的提示文本</param>
        /// <param name="progress">进度条的进度取值范围[0, 1]</param>
        /// <param name="maxProcess">在整个进度上所占有的比例</param>
        /// <param name="fromZero">是否重置进度条</param>
        internal void GameAppRefreshStartupProcess(string descText, float progress, float maxProcess, bool fromZero = false, Action callback = null)
        {
            if (StartupMainDlg.Instance)
            {
                StartupMainDlg.Instance.RefreshProgress(progress * maxProcess, fromZero, callback);
                StartupMainDlg.Instance.RefreshText(descText);
            }
        }

        /// <summary>
        /// 刷新登录界面的状态显示
        /// </summary>
        /// <param name="progress"></param>
        private void RefreshStatus(int state)
        {
            string textKey = "";
            switch ((TaskAssembler.TaskDescCode)state)
            {
                case TaskAssembler.TaskDescCode.CheckNetwork:
                    textKey = LanguageId.CheckNetwork;
                    break;
                case TaskAssembler.TaskDescCode.PrepareConfig:
                    textKey = LanguageId.LoadingConfig;
                    break;
                case TaskAssembler.TaskDescCode.InitSdk:
                    textKey = LanguageId.InitSdk;
                    break;
                case TaskAssembler.TaskDescCode.CheckHotUpdate:
                    textKey = LanguageId.CheckHotUpdate;
                    break;
                case TaskAssembler.TaskDescCode.LoadingGame:
                    textKey = LanguageId.LoadingConfig;
                    break;
            }

            if (!string.IsNullOrEmpty(textKey))
            {
                RefreshText(StartupEntry.Instance.LanguageConfig.GetDataById(textKey));
            }
        }
        
        #endregion
        
        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (!init || curTask == null)
            {
                return;
            }

            if (progressFinished)
            {
                if (!curTask.IsDone)
                {
                    curTask.UpdateTask(elapseSeconds, realElapseSeconds).Forget();
                    return;
                }
                
                OnOneTaskEnd(curTask, OnProgressFinish);
            }
        }

        public void Shutdown()
        {
            Reset();
        }

        private void OnProgressFinish()
        {
            progressFinished = true;
            
            var result = curTask.GetResult();
            CheckCurTaskResult(result);

            if (tasks.Count == 0)
            {
                OnAllTaskEnd(result);
                return;
            }
            
            StartNextTask();
        }

        /// <summary>
        /// 当一个任务开始的事件
        /// </summary>
        /// <param name="task"></param>
        private void OnOneTaskStart(TaskBase task)
        {
            if (task != null && task.TargetProgress > 0)
            {
                RefreshStatus(task.State);
            }
        }

        /// <summary>
        /// 当一个任务结束的事件
        /// </summary>
        /// <param name="task"></param>
        private void OnOneTaskEnd(TaskBase task, Action completeCallback = null)
        {
            if (task is { TargetProgress: > 0 })
            {
                progressFinished = false;
                RefreshProgress(task.TargetProgress / 100f, lastProgress >= 100, completeCallback);
                lastProgress = task.TargetProgress;
            }
            else
            {
                OnProgressFinish();
            }
        }

        /// <summary>
        /// 当所有任务结束的事件
        /// </summary>
        /// <param name="result"></param>
        private void OnAllTaskEnd(object result)
        {
            curTask = null;

            if (result != null && result is HotUpdateResult updateResult)
            {
                if (updateResult.UpdateComplete)
                {
                    if (updateResult.NeedUpdate)
                    {
                        hotUpdateCompleteCallback?.Invoke();
                    }
                    else
                    {
                        noNeedUpdateCallback?.Invoke();
                    }
                }
                else
                {
                    if (updateResult.NeedUpdate)
                    {
                        needUpdateCallback?.Invoke();
                    }
                    else
                    {
                        noNeedUpdateCallback?.Invoke();
                    }
                }
            }
            
            needUpdateCallback = null;
            noNeedUpdateCallback = null;
            hotUpdateCompleteCallback = null;
        }

        private void StartNextTask()
        {
            curTask = tasks.Dequeue();
            curTask.Start(this, userData).Forget();
            userData = null;
            
            OnOneTaskStart(curTask);
        }

        private void CheckCurTaskResult(object result)
        {
            userData = result;
            if (userData is HotUpdateResult checkResult)
            {
#if !UNITY_WEBGL && !WECHAT_MINI
                if (checkResult.NeedUpdate && checkResult.AddApkDownloadTask)
                {
                    tasks.Clear();
                    
                    //添加apk download的task
                    var apkDownloadTask = new ApkDownloadTask();
                    apkDownloadTask.Init((int)TaskAssembler.TaskDescCode.CheckHotUpdate, 1);
                    tasks.Enqueue(apkDownloadTask);
                }
#endif
            }
        }
        
        private void Reset()
        {
            tasks.Clear();
            curTask = null;
            userData = null;
            needUpdateCallback = null;
            noNeedUpdateCallback = null;
            hotUpdateCompleteCallback = null;
            lastProgress = 0;
        }
    }
}
