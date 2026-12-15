
namespace SP.Framework
{
    public class TaskBase
    {
        public bool IsDone { get; protected set; }

        public virtual void StartTask()
        {

        }

        public virtual void UpdateTask()
        {

        }
    }
}