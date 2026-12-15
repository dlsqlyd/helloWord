using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    //推土机子弹
    public class BulldozerComponent : ComponentBase
    {
        public JInt UseEntityId;//子弹释放者
        public JInt SkillId;    //子弹技能，用于特效的播放
        public JInt SkillEffectId; //技能效果id（用于匹配目标筛选条件）
        public List<int> CollEntityIds = new List<int>(); //碰撞记录 保证生命周期内只碰撞一次 （目前只有推土机子弹 需要）
        public Dictionary<int, int> CollEntityMap = new Dictionary<int, int>(); //碰撞记录 保证生命周期内只碰撞一次 （目前只有推土机子弹 需要）
        public override void Clear()
        {
            IsExecutable = true;
            UseEntityId = 0;
            SkillId = 0;
            SkillEffectId = 0;
            CollEntityIds.Clear();
            CollEntityMap.Clear();
        }

        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt32(SkillEffectId) 
                .WriteInt32(UseEntityId)
                .WriteInt32(SkillId)
                .WriteList<int>(CollEntityIds, (id)=>
                {
                    buffer.WriteInt32(id); 
                }) 
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====BulldozerComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.SkillEffectId = buffer.ReadInt32();
                this.UseEntityId = buffer.ReadInt32();
                this.SkillId = buffer.ReadInt32();
                this.CollEntityIds = buffer.ReadList<int>(()=>
                {
                    JInt id = buffer.ReadInt32();
                    CollEntityMap.Add(id, 1);
                    return id;
                }); 
            }
        }
        #endregion
    }
}