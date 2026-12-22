using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Framework
{
    public class TaskContainer
    {
        private Queue<TaskBase> tasks = new Queue<TaskBase>();
        private TaskBase curTask;

        public void AddTask(TaskBase task)
        {
            tasks.Enqueue(task);
        }

        public void ClearTask()
        {
            tasks.Clear();
        }

        public void RunTask()
        {
            StartNextTask();
        }

        private void StartNextTask()
        {
            if (tasks.Count == 0)
            {
                OnAllTaskEnd();
                return;
            }

            curTask = tasks.Dequeue();
            try
            {
                curTask.StartTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"[TaskContainer] {curTask.GetType().Name}.StartTask 异常，已跳过: {e}");
                curTask.Complete();
            }

            if (curTask.IsDone)
            {
                StartNextTask();
            }
        }

        public void UpdateTask()
        {
            if (ReferenceEquals(null, curTask))
            {
                return;
            }

            if (!curTask.IsDone)
            {
                try
                {
                    curTask.UpdateTask();
                }
                catch (Exception e)
                {
                    Debug.LogError($"[TaskContainer] {curTask.GetType().Name}.UpdateTask 异常，已跳过: {e}");
                    curTask.Complete();
                }
                return;
            }

            if (tasks.Count == 0)
            {
                OnAllTaskEnd();
                return;
            }

            StartNextTask();
        }

        private void OnAllTaskEnd()
        {
            ManagerCenter.TaskMgr.RemoveContainer(this);
        }
    }
}