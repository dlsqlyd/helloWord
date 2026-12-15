using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace DH.Config
{
    public class LocalizeCollectionBase<T> : ILocalizeBase, ICfgCollectionBase where T : new()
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
        
        public LocalizeCollectionBase()
        {
            DataTableManager.AddLanguageChangedEvent(this);
        }

        public virtual void Load()
        {

        }

        public void LoadAsyncWithCallback(Action callback)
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

        public void OnLanguageChanged()
        {
            loaded = false;
        }
    }
}