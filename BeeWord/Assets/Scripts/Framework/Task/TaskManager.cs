using SP.Base;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace SP.Framework
{
    public class TaskManager : IManager, IUpdateable, ICleanable
    {
        private List<TaskContainer> taskContainers = new List<TaskContainer>();

        public async UniTask Update()
        {
            int count = taskContainers.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                taskContainers[i].UpdateTask();
            }
        }

        public void AddContainer(TaskContainer container)
        {
            taskContainers.Add(container);
        }

        public void RemoveContainer(TaskContainer container)
        {
            taskContainers.Remove(container);
        }

        public void Clear()
        {
            taskContainers.Clear();
        }
    }
}