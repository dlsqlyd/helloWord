using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;


namespace BGame.Battle
{
    public class ListenerComponent : ComponentBase
    {
        public List<ListenerData> ListenerDatas = new List<ListenerData>();
        public override void Clear()
        {
            IsExecutable = true;
            BattleCache.PushListenerData(ListenerDatas);
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteList<ListenerData>(ListenerDatas,(listenerData)=> { listenerData.Serialize(buffer); }) 
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====ListenerComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.ListenerDatas = buffer.ReadList<ListenerData>(()=>{ return BattleCache.GetListenerData().Deserialize(buffer); });
            }
        }
        #endregion
    }

    
}