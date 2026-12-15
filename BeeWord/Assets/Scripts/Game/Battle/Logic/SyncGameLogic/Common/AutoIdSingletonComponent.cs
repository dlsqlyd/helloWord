using System;
using System.Collections;
using System.Collections.Generic;
using BattleData;
using BGame.Battle.TrueSync;
using Slot.Config;

namespace BGame.Battle
{
    //单列组件
    public class AutoIdSingletonComponent : SingletonComponent
    {
        public JInt BufGenerateId; //buf自增id  
        public override void Init()
        {  
        }

        public override void Clear()
        {
            BufGenerateId = 0;  
        }

        #region 序列化内容
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteInt32(BufGenerateId) 
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====AutoIdSingletonComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.BufGenerateId = buffer.ReadInt32();  
            }
        }
        #endregion
    }
}