using System.Collections.Generic;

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
            curTask.StartTask();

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
                curTask.UpdateTask();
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