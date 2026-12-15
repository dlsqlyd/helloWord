using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    //限制时间 -1为永久（主要是子弹 如果敌人死了没有碰到敌人 或者 无视碰撞的子弹 必须限制生命时长）
    public class LifeComponent : ComponentBase
    {
        public int CreateEntityId;//创造者id
        public JLong LifeTime;   //生命时间  限制子弹的最大生命时间
        public JLong LifeHP;     //剩余生命总量
        public JLong LifeMaxHP;     //剩余生命总量
        public JLong LifeShield; //护盾
        public JInt LastAttackId;//最后一次攻击者id
        public JLong LastRestoreHPTime;//上次恢复生命时间
        public override void Clear()
        {
            IsExecutable = true;
            LifeTime = 0;
            LifeHP = 0;
            LifeMaxHP = 0;
            LifeShield = 0;
            LastAttackId = 0;
            LastRestoreHPTime = 0;
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt64(LifeTime) 
                .WriteInt64(LifeHP) 
                .WriteInt64(LifeMaxHP) 
                .WriteInt64(LifeShield) 
                .WriteInt32(LastAttackId) 
                .WriteInt64(LastRestoreHPTime) 
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====LifeComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.LifeTime = buffer.ReadInt64();
                this.LifeHP = buffer.ReadInt64();
                this.LifeMaxHP = buffer.ReadInt64();
                this.LifeShield = buffer.ReadInt64();
                this.LastAttackId = buffer.ReadInt32();
                this.LastRestoreHPTime = buffer.ReadInt64();
            }
        }
        #endregion
    }
}