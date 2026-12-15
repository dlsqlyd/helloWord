using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

/*
由于被攻击单位在移动 需要不断矫正子弹方向, 只有直线子弹有这个组件
*/
namespace BGame.Battle
{
    public class AdjustMVComponent : ComponentBase
    {
        public JInt TargetEntityId; //目标id
        public override void Clear()
        {
            IsExecutable = true;
            TargetEntityId = 0;
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt32(TargetEntityId)
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====buffcomponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.TargetEntityId = buffer.ReadInt32(); 
            }
        }
        #endregion
    } 
}