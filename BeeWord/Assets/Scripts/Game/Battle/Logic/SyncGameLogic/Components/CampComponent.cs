using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class CampComponent : ComponentBase
    {
        public CAMP_TYPE CampType; //攻守阵营  
        public JInt CfgId; //配置表ID 不管是战车 英雄 子弹 或者是金币，都的有配置表id 用于获取表现的资源
        public PROFESSION_TYPE Profession;  //职业
        public OBJECT_TYPE ObjectType;      //类型 
        public FIGHT_TYPE FightType;        //战斗类型
        public JInt WeaponId; //武器id （英雄和子弹都需要  暂时放这里）
        public bool IsCopy = false; //是否是分身拷贝
        public override void Clear()
        {
            IsExecutable = true;
            CampType = CAMP_TYPE.Default;
            CfgId = 0;
            Profession = PROFESSION_TYPE.Default;
            ObjectType = OBJECT_TYPE.Default;
            FightType = FIGHT_TYPE.Normal;
            IsCopy = false;
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt32((int)CampType)
                .WriteInt32(CfgId)
                .WriteInt32((int)Profession)
                .WriteInt32((int)ObjectType)
                .WriteInt32((int)FightType)
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====CampComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.CampType = (CAMP_TYPE)buffer.ReadInt32();
                this.CfgId =  buffer.ReadInt32(); 
                this.Profession = (PROFESSION_TYPE)buffer.ReadInt32(); 
                this.ObjectType = (OBJECT_TYPE)buffer.ReadInt32();
                this.FightType = (FIGHT_TYPE)buffer.ReadInt32();
            }
        }
        #endregion
    } 
}