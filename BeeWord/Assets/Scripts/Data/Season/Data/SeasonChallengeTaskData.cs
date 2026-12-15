using Slot.Config;

public enum ChallengeTaskState
{
    //领取奖励
    ReceiveAward,
    //未开始
    NoStart,
    //进行中
    InProgress,
    //完成（等待领取奖励）
    Completed,
}

public enum ChallengeTaskType
{
    //英雄对战
    HeroFight = 1,
    //英雄等级
    HeroLevel = 2,
    //登录天数
    Login = 3,
    //奖杯数量
    Trophy = 4,
    //积分数
    Score = 5
}

public class SeasonChallengeTaskData
{
    //任务id
    public int Id { get; private set; }
    //当前进度
    public long CurProgress { get; private set; }
    //最大进度
    public long MaxProgress { get; private set; }
    //状态
    public ChallengeTaskState State { get; private set; }

    public SeasonChallengeTaskData(int id, int maxProgress)
    {
        Id = id;
        MaxProgress = maxProgress;
        State = ChallengeTaskState.NoStart;
        CurProgress = 0;
    }

    public void SetCurProgress(long value)
    {
        if (value >= MaxProgress)
        {
            value = MaxProgress;
            //如果没有领取过奖励，才设置为完成状态
            if (State != ChallengeTaskState.ReceiveAward)
            {
                SetStatusToCompleted();
            }
        }
        CurProgress = value;
    }

    public void SetStatusToInProgress()
    {
        State = ChallengeTaskState.InProgress;
    }

    public void SetStatusToCompleted()
    {
        State = ChallengeTaskState.Completed;
    }

    public void SetStatusToReceiveAward()
    {
        State = ChallengeTaskState.ReceiveAward;
    }
}
