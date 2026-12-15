namespace BGame.Battle
{
    /// <summary>
    /// 根据内存或者本地文件回滚关键帧信息
    /// </summary>
    public class RollbackWorldBehaviour : ISimulativeBehaviour
    {
        public Simulation Sim { set; get; }

        public RollbackWorldBehaviour() 
        {
           
        }
        BackupWorldBehaviour backupBehaviour;
        MsgCommandBehaviour msgCommandBehaviour;

        public void Start()
        {
            backupBehaviour = Sim.GetBehaviour<BackupWorldBehaviour>();
            msgCommandBehaviour = Sim.GetBehaviour<MsgCommandBehaviour>();
        }

        public void Update()
        {
            if (Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue() || Sim.IsPlaybacklMode || Sim.RollBackFrameId <= 0)
                return;
            _UpdateByTest();
        }

        //绕过了限制  外部只能被BattleResultUI代码调用
        public void _UpdateByTest()
        { 
            byte[] newData = backupBehaviour.GetEntityWorldFrameByFrameIdx(Sim.RollBackFrameId, out JInt frameIdx);
            BattleLog.LogWarning("---Rollback World target frameid = " + Sim.RollBackFrameId + " really frameidx = " + frameIdx);
            backupBehaviour.ClearWorldFrameByFrameIdx(frameIdx);
            Sim.RollBackFrameId = frameIdx;
            if (newData == null)
            {
                BattleLog.LogError("Rollback World backdata is null and RollBackFrameId = " + Sim.RollBackFrameId);
                return;
            }
            byte[] uiData = backupBehaviour.GetUIFrameByFrameIdx(Sim.RollBackFrameId);
            if (uiData == null)
            {
                BattleLog.LogError("---Rollback World uiData is null and RollBackFrameId = " + Sim.RollBackFrameId);
                return;
            } 

            EntityWorld world = Sim.GetEntityWorld();
            BattleUtils.CoverWorldByBytes(world, newData);
            //重构lineup数据
            //处理消息指令
            // msgCommandBehaviour.AddRollbackMsgCommand(backupBehaviour.GetRollbackMsgCommand(Sim.RollBackFrameId));
            Sim.RollBackFrameId = 0;
            BattleUtils.ChaseLogicWorld(Sim, Sim.ChaseFrameId);
            Sim.ChaseFrameId = 0; 
        }

        public  void Quit()
        { 
        }
    }
}
