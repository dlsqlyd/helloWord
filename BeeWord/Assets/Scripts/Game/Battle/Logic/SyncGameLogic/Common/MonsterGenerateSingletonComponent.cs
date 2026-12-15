using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    //圆形
    public class MonsterGenerateSingletonComponent : SingletonComponent
    { 
        public MonsterGenerateData DefGenerate;
        public bool IsInit = false;
        public JInt MonsterNum;  
        public JInt DataLevelId; //外部养成的关卡id： PVELineMain模式表示章节id，WorldBoss模式表示boss层级
        public JInt ExtraParam; //公会boss 皮肤等级
        public bool IsEndByNoMonster = false; //是否因为杀完所有怪 结束
        public override void Clear()
        {
            IsInit = false;
            MonsterNum = 0;
            DataLevelId = 0;
            ExtraParam = 0;
            IsEndByNoMonster = false;
            DefGenerate = null;
        }

        #region 序列化内容 
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsInit) 
                    .WriteBytes(DefGenerate.Serialize())
                    .WriteInt32(MonsterNum)
                    .WriteInt32(DataLevelId)
                    .WriteInt32(ExtraParam)
                    .WriteBool(IsEndByNoMonster)
                    .Getbuffer();  
                if (isLog)
                {
                    JInt hash = MD5Tool.GetHashMD5(bytesStr);
                    string log = string.Format("====MonsterGenerateSingletonComponent Serialize hash{0}, {1}",hash, ToHashString());
                    BattleLog.Log(log);
                    log = string.Format("====MonsterGenerateSingletonComponent Serialize hash{0},{1}", hash, MonsterNum);
                    logstr += log + "\n";
                }
                return bytesStr;
            }
        }

        public override void Deserialize(byte[] bytes)
        {
            using(ByteBuffer buffer = new ByteBuffer(bytes))
            {
                this.IsInit = buffer.ReadBool(); 
                if (this.DefGenerate == null)
                    this.DefGenerate = new MonsterGenerateData();
                this.DefGenerate.Deserialize(buffer.ReadBytes());
                this.MonsterNum = buffer.ReadInt32();
                this.DataLevelId = buffer.ReadInt32();
                this.ExtraParam = buffer.ReadInt32();
                this.IsEndByNoMonster = buffer.ReadBool();
            }
        }
        #endregion
    } 
}
