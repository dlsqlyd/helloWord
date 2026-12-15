using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class MoveComponent : ComponentBase
    {
        //坐标
        public FP PosX; 
        public FP PosY; 

        //方向+速度
        public FP DirX; 
        public FP DirY; 
        public LOOK_DIR LookDir = LOOK_DIR.LookLeft;
        public FP OffSetX; 
        public FP OffSetY; 
        public bool IsInSliding; //滑步

        //攻击时 停止移动
        public bool IsStopMove;
        public override void Clear()
        {
            IsExecutable = true; 
            PosX = 0;
            PosY = 0;
            DirX = 0;
            DirY = 0; 
            IsStopMove = false;
            IsInSliding = false;
            LookDir = LOOK_DIR.LookLeft;
            OffSetX = 0;
            OffSetY = 0;
        }
        #region 序列化内容
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteFloat(PosX.AsFloat())
                    .WriteFloat(PosY.AsFloat())
                    .WriteFloat(DirX.AsFloat())
                    .WriteFloat(DirY.AsFloat()) 
                    .WriteBool(IsStopMove)
                    .Getbuffer();
                    
                if (isLog)
                {
                    string log = string.Format("====MoveComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.PosX = buffer.ReadFloat();
                this.PosY = buffer.ReadFloat();
                this.DirX = buffer.ReadFloat();
                this.DirY = buffer.ReadFloat(); 
                this.IsStopMove = buffer.ReadBool();
            }
        }
        #endregion
    }
}