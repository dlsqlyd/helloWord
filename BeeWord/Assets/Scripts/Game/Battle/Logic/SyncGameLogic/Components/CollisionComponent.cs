using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    //圆形
    public class CollisionComponent : ComponentBase
    {
        public FP OffsetX;  //碰撞的偏移X
        public FP OffsetY;  //碰撞的偏移Y
        public FP Radius; //圆形半径 
        public FP Width; //矩形宽
        public FP Height; //矩形高
        public CollisionType CollType = CollisionType.Circle;
        public List<int> CollEntityIds = new List<int>(); //碰撞记录 保证生命周期内只碰撞一次 （目前只有推土机子弹 需要）
        public Dictionary<int, int> CollEntityMap = new Dictionary<int, int>(); //碰撞记录 保证生命周期内只碰撞一次 （目前只有分裂子弹 需要）
        public JInt RemainingHitCount; //分裂子弹剩余可命中次数；0 表示走普通碰撞逻辑
        public JInt BulletScalePerMille = 1000; //子弹表现缩放，千分比
        public override void Clear()
        {
            IsExecutable = true;
            Radius = 0;
            Width = 0;
            Height = 0;
            OffsetX = 0;
            OffsetY = 0;
            CollType = CollisionType.Circle;
            CollEntityIds.Clear();
            CollEntityMap.Clear();
            RemainingHitCount = 0;
            BulletScalePerMille = 1000;
        }

        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteFloat(OffsetX.AsFloat())
                .WriteFloat(OffsetY.AsFloat())
                .WriteFloat(Radius.AsFloat()) 
                .WriteFloat(Width.AsFloat()) 
                .WriteFloat(Height.AsFloat()) 
                .WriteInt32((int)CollType) 
                .WriteList<int>(CollEntityIds,(id)=>{ buffer.WriteInt32(id);})
                .WriteInt32(RemainingHitCount)
                .WriteInt32(BulletScalePerMille)
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====CollisionComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.OffsetX = buffer.ReadFloat();
                this.OffsetY = buffer.ReadFloat();
                this.Radius = buffer.ReadFloat();
                this.Width = buffer.ReadFloat();
                this.Height = buffer.ReadFloat();
                this.CollType = (CollisionType)buffer.ReadInt32();
                this.CollEntityIds = buffer.ReadList<int>(()=>
                {
                    JInt id = buffer.ReadInt32();
                    CollEntityMap.Add(id, 1);
                    return id;
                });
                this.RemainingHitCount = buffer.ReadInt32();
                this.BulletScalePerMille = buffer.ReadInt32();
            }
        }
        #endregion
    }
}
