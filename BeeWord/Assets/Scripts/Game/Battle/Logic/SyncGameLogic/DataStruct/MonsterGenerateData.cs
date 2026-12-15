using System.Collections.Generic;

namespace BGame.Battle
{
    public class MonsterGenerateData 
    {
        public JInt ChapterId;     //章节id
        public JInt LevelId;        //关卡Id
        public JInt Wave;        //当前波次，
        public JLong WaveEndTime;        //波次结束时间，
        public JLong LevelEndTime;        //关卡结束时间，
        public JInt WaveKillNum;        //波次累计杀怪数量，
        public JInt LevelKillNum;        //关卡累计杀怪数量，
        public JInt WaveTotalNum;        //波次总杀怪数量目标，
        public JInt LevelTotalNum;        //关卡总杀怪数量目标，
        public bool IsBossWave;     //是否boss关卡
        public bool IsBossKilled;  //boss是否被击杀  
        public bool IsDelayCreate;
        public int DelayTime; 
        public JInt TotallKillNum;
        public JLong LevelStartTime; //关卡刷怪计时起点，单位毫秒
        public JInt WaveMonsterIndex; //当前波次下一个待出生怪物索引

        public void Clear()
        {
            ChapterId = 0;
            LevelId = 0;
            Wave = 0; 
            LevelEndTime = 0;
            WaveEndTime = 0;
            WaveKillNum = 0;
            LevelKillNum = 0;
            WaveTotalNum = 0;
            LevelTotalNum = 0;
            IsBossWave = false;
            IsBossKilled = false;
            IsDelayCreate = false;
            DelayTime = 0;
            TotallKillNum = 0;
            LevelStartTime = 0;
            WaveMonsterIndex = 0;
        }

        public byte[] Serialize()
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                return buffer.WriteInt32(ChapterId)
                    .WriteInt32(LevelId)
                    .WriteInt32(Wave)
                    .WriteInt64(LevelEndTime)
                    .WriteInt64(WaveEndTime)
                    .WriteInt32(WaveKillNum)
                    .WriteInt32(LevelKillNum)
                    .WriteInt32(WaveTotalNum)
                    .WriteInt32(LevelTotalNum)
                    .WriteBool(IsBossWave)
                    .WriteBool(IsBossKilled)
                    .WriteBool(IsDelayCreate)
                    .WriteInt32(DelayTime)
                    .WriteInt32(TotallKillNum)
                    .WriteInt64(LevelStartTime)
                    .WriteInt32(WaveMonsterIndex)
                    .Getbuffer();
            }
        }

        public void Deserialize(byte[] bytes)
        {  
            using(ByteBuffer buffer = new ByteBuffer(bytes))
            {
                this.ChapterId = buffer.ReadInt32();
                this.LevelId = buffer.ReadInt32();
                this.Wave = buffer.ReadInt32();
                this.LevelEndTime = buffer.ReadInt64();
                this.WaveEndTime = buffer.ReadInt64();
                this.WaveKillNum = buffer.ReadInt32();
                this.LevelKillNum = buffer.ReadInt32();
                this.WaveTotalNum = buffer.ReadInt32();
                this.LevelTotalNum = buffer.ReadInt32();
                this.IsBossWave = buffer.ReadBool();
                this.IsBossKilled = buffer.ReadBool();
                this.IsDelayCreate = buffer.ReadBool();
                this.DelayTime = buffer.ReadInt32();
                this.TotallKillNum = buffer.ReadInt32();
                this.LevelStartTime = buffer.ReadInt64();
                this.WaveMonsterIndex = buffer.ReadInt32();
            }
        }
    } 
}
