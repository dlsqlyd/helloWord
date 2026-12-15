using System;
using System.Collections.Generic;
using SP.Base;

namespace SP.Framework
{
    public class ClassPool<T> : Singleton<ClassPool<T>>, ICleanable where T : class, ICleanable
    {
        private Queue<T> pool = new Queue<T>();

        public T Get()
        {
            if (pool.Count > 0)
            {
                var t = pool.Dequeue();
                return t;
            }
            return Activator.CreateInstance<T>();
        }

        public void Pool(T t)
        {
            if (ReferenceEquals(t, null))
            {
                throw new ArgumentNullException($"{typeof(T).ToString()} Try Pool Null Item");
            }
            else
            {
                t.Clear();
                pool.Enqueue(t);
            }
        }

        public void Clear()
        {
            pool.Clear();
        } 
    }
}
