using Qd.Proto; 

namespace Slot.Game
{
    public interface IBattleSceneController
    {
        public string GetSceneBgPath();

        public void OnReceiveWaveResult(RspBattleWaveResult waveResult);

        public void OnReceiveBattleResult(RspBattleResult battleResult, bool isWatch = false);

        public void ClearSid();
    }
}