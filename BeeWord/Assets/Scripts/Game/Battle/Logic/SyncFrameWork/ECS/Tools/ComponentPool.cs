using System.Collections.Generic;
using FastCollections;
using SP.Framework;
using UnityEngine;

namespace BGame.Battle
{
    public class ComponentPool
    {
        private Stack<ComponentBase>[] poolList;
        private WorldBase world;
        private int componentCount;
        public ComponentPool(WorldBase world)
        {
            componentCount =  world.componentType.Count();
            poolList = new Stack<ComponentBase>[componentCount];
            this.world = world;
        }

        public  T GetObject<T>() where T: ComponentBase,new()
        { 
            string compName = typeof(T).Name;
            int index = world.componentType.GetComponentIndex(compName);
            T obj = null;
            Stack<ComponentBase> stack = poolList[index];
            if(stack == null)
            {
                stack = new Stack<ComponentBase>();
                poolList[index] = stack;
            }
            if (stack.Count > 0)
            {
                obj = (T)stack.Pop(); 
            }
            else
            {
                obj = new T();
            }  
            return obj;
        }
        
        /// <summary>
        /// 入池
        /// </summary> 
        public  void PutObject(int index, ComponentBase obj)
        {  
            if (obj != null)
            {
               obj.Clear();
            }
            Stack<ComponentBase> stack = poolList[index];
            if (stack == null)
            {
               stack = new Stack<ComponentBase>();
               poolList[index] = stack;
            }
            stack.Push(obj);
        }

        /// <summary>
        /// 数据池清空
        /// </summary>
        public void Clear()
        {
            for(int i=0;i<componentCount;i++)
            {
                Stack<ComponentBase> stacks = poolList[i];
                if(stacks != null)
                {
                    stacks.Clear();
                    poolList[i] = null;
                }
            }
        }
    } 
}
