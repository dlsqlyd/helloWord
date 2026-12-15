using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BGame.Battle
{
    public abstract class ComponentBase
    {
        public string Name;
        private EntityBase entity;
        public int EntityId => entity.ID;

        public bool IsExecutable = true;
        public virtual bool IsClientComp => false; //是否是表现层的组件 （不序列化）

        public EntityBase Entity
        {
            get
            {
                if(entity == null)
                {

                }

                return entity;
            }

            set
            {
                entity = value;
            }
        }

        public WorldBase World
        {
            get
            {
                if(world==null && entity != null)
                {
                    world = entity.World;
                }
                return world;
            }

            set
            {
                world = value;
            }
        }

        private WorldBase world;
    

        public virtual void Init()
        {


        }

        public virtual int ToHash(bool isLog, ref string logStr)
        {
            byte[] newbyte = Serialize(isLog, ref logStr);
            if (newbyte == null)
                return 0;
            int hash = MD5Tool.GetHashMD5(newbyte);
            // BattleLog.LogError($"---------------ComponentBase to hash id : {this.GetType().FullName} / hash :{hash}" );
            return hash;
        }

        public virtual string ToHashString()
        {
            return Serializer.Serialize(this);
        }


        public virtual ComponentBase Clone()
        {
            return null;
        }

        public virtual void CopyFrom(ComponentBase component)
        {

        }

        public virtual byte[] Serialize(bool isLog, ref string logstr)
        {
            logstr += "";
            return new byte[1];
        }

        public virtual void Deserialize(byte[] bytes)
        {
        }
        /// <summary>
        /// 用于清空数据，缓存池会调用
        /// </summary>
        public virtual void Clear()
        {

        }
    }
}