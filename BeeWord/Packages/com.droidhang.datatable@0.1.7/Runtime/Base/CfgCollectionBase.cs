using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace DH.Config
{
    public class CfgCollectionBase<T> : ICfgCollectionBase where T : new()
    {
        protected List<T> dataItems;
        protected bool loaded = false;

        public IReadOnlyList<T> DataItems
        {
            get 
            {
                Load();
                return dataItems.AsReadOnly();
            }
        }
        
        /// <summary>
        /// 若数据档需要预先加载，则可以在创建对象后手动调用Load加载资源
        /// 默认情况下将使用Lazy模式，在使用到数据的地方才进行数据加载
        /// </summary>
        public virtual void Load()
        {
            
        }

        public virtual void LoadAsyncWithCallback(Action callback)
        {
            LoadWithCallback(callback).Forget();
        }

        public virtual async UniTask LoadAsync()
        {
            
        }

        protected async UniTaskVoid LoadWithCallback(Action callback)
        {
            await LoadAsync();
            callback?.Invoke();
        }

        /// <summary>
        /// 根据传入的条件获取到满足条件的第一个对象
        /// </summary>
        /// <param name="condition"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public T GetData(Predicate<T> condition)
        {
            if (condition == null)
            {
                throw new Exception("Condition is invalid.");
            }

            Load();

            foreach (var item in dataItems)
            {
                if (condition(item))
                {
                    return item;
                }
            }

            return default(T);
        }

        /// <summary>
        /// 根据传入的条件获取所有满足条件的数据
        /// </summary>
        /// <param name="condition">条件判断</param>
        /// <param name="result"></param>
        /// <param name="append">是否为想原始List增加数据的模式，若不是则必须保证result.Count == 0</param>
        /// <exception cref="Exception"></exception>
        public void GetDataItems(Predicate<T> condition, List<T> result,bool append = false)
        {
            if (condition == null)
            {
                throw new Exception("Condition is invalid.");
            }
            
            if (result == null)
            {
                throw new Exception("Invalid parameter result with null reference");
            }

            if (!append && result.Count > 0)
            {
                throw new Exception("List already contains data with non append mode");
            }

            Load();
            
            foreach (var item in dataItems)
            {
                if (!condition(item))
                {
                   continue;
                }
                
                result.Add(item);
            }
        }

        public int Count
        {
            get
            {
                Load();
                return dataItems.Count;
            }
        }

        protected void AddItem<TKey>(Dictionary<TKey, T> idMapItems, TKey key, T value)
        {
            idMapItems.Add(key, value);
        }

        protected void AddItem<TKey>(Dictionary<TKey, List<T>> idMapItems, TKey key, T value)
        {
            if (!idMapItems.TryGetValue(key, out var itemList))
            {
                itemList = new List<T>() {value};
                idMapItems.Add(key, itemList);
                return;
            }

            itemList.Add(value);
        }
    }
}
