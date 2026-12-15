using System;
using System.Collections;
using System.Collections.Generic;

namespace BGame.Battle
{
    public class LevelComponent : ComponentBase
    {
        public JInt Lv; //等级  
        public override void Clear()
        {
            IsExecutable = true; 
            Lv = 0;  
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt32(Lv)  
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====LevelComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.Lv = buffer.ReadInt32();   
            }
        }
        #endregion
    } 
}