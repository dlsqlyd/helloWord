using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BGame.Battle.Client;

namespace BGame.Battle
{
    public partial class EntityBase
    {
        private WorldBase world;

        private int id = 0;

        public string name;
        private int createFrame = 0;
        private int destroyFrame = 0;

        public int ID
        {
            get
            {
                return id;
            }
            set
            {
                id = value;
            }
        }

        public WorldBase World
        {
            get
            {
                return world;
            }

            set
            {
                world = value;
            }
        }

        public int CreateFrame
        {
            get
            {
                return createFrame;
            }

            set
            {
                createFrame = value;
            }
        }

        public int DestroyFrame
        {
            get
            {
                return destroyFrame;
            }

            set
            {
                destroyFrame = value;
            }
        }

        public EntityBase(WorldBase world)
        {
            World = world;
            comps = new ComponentBase[world.componentType.Count()];
        }

        public event EntityComponentChangedCallBack OnComponentAdded;
        public event EntityComponentChangedCallBack OnComponentRemoved;
        public event EntityComponentReplaceCallBack OnComponentReplaced;

        #region 组件相关

        public ComponentBase[] comps = null;
        public Dictionary<string, ComponentBase> compMap = new Dictionary<string, ComponentBase>();

        // public bool GetExistComp<T>()where T : ComponentBase, new()
        // {
        //    return GetExistComp(typeof(T).Name);
        // }

        public bool GetExistComp(string compName)
        {
        return  compMap.ContainsKey(compName);
        //  return m_compDict.ContainsKey(compName);
        }

        public bool GetExistComp(int compIndex)
        {
            return comps[compIndex] != null;
        }

        public T AddComp<T>() where T:ComponentBase,new()
        {
            T comp = new T();
            comp.Init();
            AddComp(comp);
            return comp;
        }

        public EntityBase AddComp<T>(T comp) where T : ComponentBase, new()
        {
            string key = typeof(T).Name;
            this.GetType().GetField(key).SetValue(this, comp);;
            AddComp(key, comp);
            return this;
        }

        public EntityBase AddComp(string compName, ComponentBase comp)
        {
            comp.Entity = this;
            comp.Name = compName;
            AddComp(comp);
            int index = world.componentType.GetComponentIndex(compName);
            compMap.Add(compName, comp);
            AddComp(index, comp);
            return this;
        }

        public EntityBase AddComp(int index, ComponentBase comp)
        {
            comp.Entity = this;

            // BattleLog.LogError("AddComp index = " + index + " / comps.count= " + comps.Length);

            if (comps[index] != null)
            {
                throw new System.Exception("AddComp exist comp !" + index);
            }
            else
            {
                comps[index] = comp;
                // m_compDict.Add(key, comp);
                if (OnComponentAdded != null)
                {
                    OnComponentAdded(this, index, comp);
                }
            }

            return this;
        }

        public void RemoveComp<T>() where T : ComponentBase, new()
        {
            RemoveComp(typeof(T).Name);
        }

        public void RemoveComp(string compName)
        {
            int index = world.componentType.GetComponentIndex(compName);
            RemoveComp(index);
            compMap.Remove(compName);
        }

        public void RemoveComp(int index)
        {
            if (comps[index] == null)
            {
                // throw new System.Exception("RemoveComp not exist comp !" + index);
            }
            else
            {
                   
                ComponentBase comp = comps[index];
                RemoveComp(comp);
                comps[index] = null;
                if (OnComponentRemoved != null)
                {
                    OnComponentRemoved(this, index, comp);
                } 
                comp.Entity = null;
                comp.World = null;
                //重新入缓存池
                world.componentPool.PutObject(index,comp);
            }
        }

        /// <summary>
        /// 移除多余的组件
        /// </summary> 
        public void RemoveAllComp()
        {
            if(comps == null)
                return;
            for(int i=0;i<comps.Length;i++)
                RemoveComp(i); 
            compMap.Clear();
        }

        // public T GetComp<T>() where T : ComponentBase, new()
        // {
        //     return (T)GetComp(typeof(T).Name);
        // }
        // public T GetComp<T>(int index) where T : ComponentBase, new()
        // {
        //     T co = comps[index] as T;
        //     // if (co == null)
        //     //     BattleLog.LogError("EntityID " + ID + " GetComp not exist comp !" + typeof(T).Name);
        //     return co;
        // }

        public ComponentBase GetComp(string compName)
        {
            // int index = world.componentType.GetComponentIndex(compName);
            // ComponentBase co = comps[index];
            // if (co == null)
            // {
            //     BattleLog.LogError("EntityID " + ID + " GetComp not exist comp !" + compName);
            // }
            if (!compMap.TryGetValue(compName,  out var item))
                return null;
            return item;
        }

        public ComponentBase GetComp(int index)
        {
            ComponentBase co = comps[index];
            // if (co == null)
            //     BattleLog.LogError("EntityID " + ID + " GetComp not exist comp !" + index.ToString());
            return co;
        }

        public void ChangeComp(string compName,ComponentBase comp)
        {
            int index = world.componentType.GetComponentIndex(compName);
            ChangeCompIndex(index, comp);
            compMap[compName] = comp;
        }

        public void ChangeComp<T>(int index, T comp) where T : ComponentBase, new()
        {
            ChangeCompIndex(index, comp);
        }

        public void ChangeCompIndex(int index, ComponentBase comp)
        {
            //int index = world.componentType.GetComponentIndex(compName);
            ComponentBase oldComp = comps[index];
            if (oldComp == null)
                throw new System.Exception("EntityID " + ID + " GetComp not exist comp !" + comp.GetType().Name);
            else
            {
                oldComp.Entity = null;

                comps[index] = comp;
                comp.Entity = this;
                comp.World = world;

                if (OnComponentReplaced != null)
                {
                    OnComponentReplaced(this, index, oldComp, comp);
                }

                world.componentPool.PutObject(index, oldComp);
            }
        }

        // public void ChangeComp<T>(T comp) where T:ComponentBase
        // {
        //     string key = typeof(T).Name;
        //     ChangeComp(key, comp);
        // }

        #endregion

        #region 事件派发


        #endregion

        #region Hash
        
        //最详细
        public virtual string ToHashString()
        {
            string hash = $"|{id}:";
            int count = comps.Length;
            for (int i = 0; i < count; i++)
            {
                var item = comps[i];
                if (item != null && !item.IsClientComp)
                    hash += item.ToHashString();
            }

            return hash;
        }

        //相对详细
        public virtual string ToHashDetailString()
        {
            string hash = $"|{id}:";
            int count = comps.Length;
            for (int i = 0; i < count; i++)
            {
                var item = comps[i];
                string log = "";
                if (item != null && !item.IsClientComp)
                    hash += item.ToHash(false, ref log);
            }

            return hash;
        }

       

        //最简单
        public virtual int ToHash(bool isLog, ref string logStr)
        {
            int hash = id;
            int count = comps.Length;
            if (isLog)
                logStr += string.Format($"\n====entity to hash id : {id} :   ");
            for (int i = 0; i < count; i++)
            {
                var item = comps[i];
                if (item != null && !item.IsClientComp)
                {
                    int itemHash = item.ToHash(isLog, ref logStr);
                    if (isLog)
                        BattleLog.Log($"====entity to id {id}  hash : {hash} / itemHash :{itemHash} / index : {i}" );
                    hash += itemHash;
                }
            }
            if (isLog)
                BattleLog.Log($"====entity to hash id : {id} / hash :{hash}" );
            return hash;
        }
    #endregion
    }

    public delegate void EntityComponentChangedCallBack(EntityBase entity, int index, ComponentBase component);
    public delegate void EntityComponentReplaceCallBack(EntityBase entity, int index, ComponentBase previousComponent, ComponentBase newComponent);
}