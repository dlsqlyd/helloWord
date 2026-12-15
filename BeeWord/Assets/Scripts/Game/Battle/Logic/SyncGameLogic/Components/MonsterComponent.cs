using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    //无任何逻辑 主要作用就是过滤英雄
    public class MonsterComponent : ComponentBase
    {  
        public JInt LevelId;     //当前组id
        public MONSTER_TYPE MonsterType;
        public JInt SkinId = -1; //皮肤

        public override void Clear()
        {
            IsExecutable = true; 
            LevelId = 0;
            SkinId = -1;
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt32(LevelId)
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====HeroComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
                    BattleLog.Log(log);
                    logstr += log + "\n";
                }
                return bytesStr;
            }
        } 
        
        public override void Deserialize(byte[] bytes)
        {
            using(ByteBuffer buffer = new ByteBuffer(bytes))
            { 
                this.IsExecutable = buffer.ReadBool();
                this.LevelId = buffer.ReadInt32();
            }
        }
        #endregion
    }
}