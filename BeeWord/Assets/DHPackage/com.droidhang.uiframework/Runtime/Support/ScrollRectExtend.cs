using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Cryptography;
using Cysharp.Threading.Tasks;
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using DH.UIFramework.Observables;
using DHFramework;
using UnityEngine;
using UnityEngine.UI;

namespace DH.UIFramework
{
    /// <summary>
    /// 普通列表组件
    /// 复用UGUI原有ScrollRect功能，增加对数据绑定的支持
    /// </summary>
    public class ScrollRectExtend : ScrollRect
    {
        private IList items;
        private IDictionary itemsMap;
        private ScrollRect scrollRect;
        
        private string prefabPath;
        private GameObject prefab;

        public IList Items
        {
            get { return this.items; }
            set
            {
                if (this.items == value)
                    return;

                var collection = this.items as INotifyCollectionChanged;
                if (collection != null)
                    collection.CollectionChanged -= OnCollectionChanged;
          
                this.items = value;
                this.OnItemsChanged();

                collection = this.items as INotifyCollectionChanged;
                if (collection != null)
                    collection.CollectionChanged += OnCollectionChanged;
            }
        }
        
        public IDictionary ItemsMap
        {
            get { return this.itemsMap; }
            set
            {
                if (this.itemsMap == value)
                    return;

                var collection = this.itemsMap as INotifyCollectionChanged;
                if (collection != null)
                    collection.CollectionChanged -= OnDictionaryCollectionChanged;
          
                this.itemsMap = value;
                this.OnItemsMapChanged();

                collection = this.itemsMap as INotifyCollectionChanged;
                if (collection != null)
                    collection.CollectionChanged += OnDictionaryCollectionChanged;
            }
        }

        public string PrefabPath
        {
            get => prefabPath;
            set
            {
                if (prefabPath == value)
                {
                    return;
                }

                prefabPath = value;
                if (string.IsNullOrEmpty(prefabPath) && prefab != null)
                {
#if BEEWORD_DH_ONLINE
                    AssetsManager.Release(prefab);
#endif
                    prefab = null;
                }
                else
                {
                    LoadPrefab().Forget();
                }
            }
        }
        
        protected async UniTaskVoid LoadPrefab()
        {
#if BEEWORD_DH_ONLINE
            prefab = await AssetsManager.LoadAssetAsync<GameObject>(prefabPath);
            this.OnItemsChanged();
#else
            return;
#endif
        }

        protected void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs eventArgs)
        {
            switch (eventArgs.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    var idx = 0;
                    foreach (var item in eventArgs.NewItems)
                    {
                        this.AddItem(eventArgs.NewStartingIndex + idx++, item);
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    this.RemoveItem(eventArgs.OldStartingIndex, eventArgs.OldItems[0]);
                    break;
                case NotifyCollectionChangedAction.Replace:
                    this.ReplaceItem(eventArgs.OldStartingIndex, eventArgs.OldItems[0], eventArgs.NewItems[0]);
                    break;
                case NotifyCollectionChangedAction.Reset:
                    this.ResetItem();
                    break;
                case NotifyCollectionChangedAction.Move:
                    this.MoveItem(eventArgs.OldStartingIndex, eventArgs.NewStartingIndex, eventArgs.NewItems[0]);
                    break;
            }
        }
        
        protected void OnDictionaryCollectionChanged(object sender, NotifyCollectionChangedEventArgs eventArgs)
        {
            var newItems = (eventArgs.NewItems as IDictionary)?.Values;
            var oldItems = (eventArgs.OldItems as IDictionary)?.Values;
            switch (eventArgs.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    foreach (var  item in newItems)
                    {
                        this.items.Add(item);
                    }
                    break;
                case NotifyCollectionChangedAction.Remove:
                    foreach (var  item in oldItems)
                    {
                        this.items.Remove(item);
                    }
                    break;
                case NotifyCollectionChangedAction.Replace:
                    foreach (var  item in oldItems)
                    {
                        this.items.Remove(item);
                    }
                    foreach (var  item in newItems)
                    {
                        this.items.Add(item);
                    }
                    break;
                case NotifyCollectionChangedAction.Reset:
                    this.items.Clear();
                    ResetItem();
                    break;
                
            }
        }

        protected virtual void OnItemsMapChanged()
        {
            if (itemsMap == null)
            {
                return;
            }


            if (this.items == null)
            {
                this.items = new List<ObservableObject>();
            }

            foreach (var item in itemsMap.Values)
            {
                this.items.Add(item);
            }
            
            if (!prefab)
            {
                return;
            }
            
            RefreshView();
        }
        
        protected virtual void OnItemsChanged()
        {
            if (items == null)
            {
                return;
            }
            
            if (!prefab)
            {
                return;
            }
            
            RefreshView();
        }

        private void RefreshView()
        {
            if (content)
            {
                foreach (Transform child in content)
                {
                    Destroy(child.gameObject);
                }

                foreach (var item in items)
                {
                    CreateItem(item);
                }
            }
        }

        private void CreateItem(object data, int index = -1)
        {
            var item = Instantiate<GameObject>(prefab, content, false);
            var context = item.GetComponent<BaseView>();
            context.SetDataContext(data);
            if (index != -1)
            {
                item.transform.SetSiblingIndex(index);
            }
        }

        protected virtual void AddItem(int index, object item)
        {
            if (!prefab)
            {
                return;
            }

            CreateItem(item, index);
        }

        protected virtual void RemoveItem(int index, object item)
        {
            if (!prefab)
            {
                return;
            }
            
            RemoveItem(index);
        }

        protected virtual void ReplaceItem(int index, object oldItem, object item)
        {
            if (!prefab)
            {
                return;
            }
            
            var child = content.GetChild(index);
            if (!child)
            {
                return;
            }
            
            var context = child.GetComponent<BaseView>();
            context.SetDataContext(item);
        }

        protected virtual void MoveItem(int oldIndex, int index, object item)
        {
            if (!prefab)
            {
                return;
            }

            var oldItem = content.GetChild(oldIndex);
            var targetItem = content.GetChild(index);
            if (oldItem)
            {
                oldItem.SetSiblingIndex(index);
            }

            if (targetItem)
            {
                targetItem.SetSiblingIndex(oldIndex);
            }
        }

        protected virtual void ResetItem()
        {
            if (!prefab)
            {
                return;
            }
            
            RefreshView();
        }
        
        protected virtual void RemoveItem(int index)
        {
            if (!prefab)
            {
                return;
            }
            
            var item = content.GetChild(index);
            if (!item)
            {
                return;
            }
            Destroy(item.gameObject);
        }
        
        protected override void OnDestroy()
        {
            Items = null;
            ItemsMap = null;
            PrefabPath = null;
            
            base.OnDestroy();
        }
    }
}