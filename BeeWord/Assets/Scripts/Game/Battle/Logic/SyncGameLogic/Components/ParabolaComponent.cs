using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

/*
https://www.jianshu.com/p/c327e495f89c
根据 x,y的公式，默认发射点在坐标原点，已知 v0 和 g，目标点 x1 y1，联合求得发射角度a和时间t
*/
namespace BGame.Battle
{
    public class ParabolaComponent : ComponentBase
    {
        public FP V0; //初始速度
        public FP Angle0; //初始化角度 
        public JInt FlyTime; //飞行时间
        public FP OriginPosX; //相对原点的偏移坐标 （发射点是按偏移到 原点带入公式计算计算）
        public FP OriginPosY; 
        public FP TotleTime; //提前计算好会用到多少时间 用于和实际的飞行时间作比对

        public override void Clear()
        {
            IsExecutable = true; 
            V0 = 0;
            Angle0 = 0;
            FlyTime = 0;
            OriginPosX = 0;
            OriginPosY = 0;
            TotleTime = 0;
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteFloat(V0.AsFloat()) 
                .WriteFloat(Angle0.AsFloat())
                .WriteInt32(FlyTime)
                .WriteFloat(OriginPosX.AsFloat())
                .WriteFloat(OriginPosY.AsFloat())
                .WriteFloat(TotleTime.AsFloat())
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====ParabolaComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.V0 = buffer.ReadFloat();
                this.Angle0 = buffer.ReadFloat();
                this.FlyTime = buffer.ReadInt32();
                this.OriginPosX = buffer.ReadFloat();
                this.OriginPosY = buffer.ReadFloat();
                this.TotleTime = buffer.ReadFloat();
            }
        }
        #endregion
    }

}