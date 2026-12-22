
namespace SP.Framework
{
    public class TaskBase
    {
        public bool IsDone { get; protected set; }

        /// <summary>异常兜底：强制标记当前任务完成，避免任务链卡死</summary>
        public void Complete() { IsDone = true; }

        public virtual void StartTask()
        {

        }

        public virtual void UpdateTask()
        {

        }
    }
}