using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using Cysharp.Threading.Tasks;
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using DH.UIFramework.Observables;
using DHFramework;
using UnityEngine;

namespace DH.UIFramework
{
    public partial class UICircularScrollView
    {
        private IList items;
        private IDictionary itemsMap;
        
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
          
                ResetPreItems();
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

                ResetPreItems();
                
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
            Init();
            InitPrefab(prefab);
            this.OnItemsChanged();
#else
            return;
#endif
        }

        protected async UniTaskVoid LoadDynamicPrefab(string path)
        {
#if BEEWORD_DH_ONLINE
            prefab = await AssetsManager.LoadAssetAsync<GameObject>(path);
            m_DynamicPrefabDic[path] = prefab;
            InitPrefab(prefab);
#else
            return;
#endif
        }

        protected void OnItemRemoved(GameObject cell,int index)
        {
            var context = cell.GetComponent<BaseView>();
            context.SetDataContext(null);
        }

        protected void OnItemUpdated(GameObject cell, int index)
        {
            var itemVM = Items[index];
            if(itemVM is ICircularScrollItem circularItem)
            {
                if(m_AdaptingSize)
                {
                    circularItem.CircularItemIdx = index;
                    circularItem.OnItemSizeChangedCallback = OneCellSizeChanged;
                }
                
                circularItem.OnBindCallback(index);
            }
            
            var context = cell.GetComponent<BaseView>();
            context.SetDataContext(items[index]);
        }
        
        protected void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs eventArgs)
        {
            switch (eventArgs.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    this.AddItem(eventArgs.NewStartingIndex, eventArgs.NewItems.Count);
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
            
            if (InValidPrefab())
            {
                return;
            }
            
            ShowList(items.Count, true);
        }

        private void ResetPreItems()
        {
            if (Items != null)
            {
                foreach (var itemVM in Items)
                {
                    if(itemVM is ICircularScrollItem circularItem)
                    {
                        if(m_AdaptingSize)
                        {
                            circularItem.CircularItemIdx = -1;
                            circularItem.OnItemSizeChangedCallback = null;
                        }
                    }
                }
            }
        }
        
        protected virtual void OnItemsChanged()
        {
            if (items == null)
            {
                ResetItem();
                return;
            }
            
            if (InValidPrefab())
            {
                return;
            }
            
            ShowList(items.Count, true);
        }

        protected virtual void AddItem(int index, int addCount)
        {
            if (InValidPrefab())
            {
                return;
            }

            if (index == m_CellInfos.Count)
            {
                AddItems(addCount);
            }
            else
            {
                InsertItems(index, addCount);
            }
        }

        protected virtual void RemoveItem(int index, object item)
        {
            if (InValidPrefab())
            {
                return;
            }
            
            RemoveItem(index);
        }

        protected virtual void ReplaceItem(int index, object oldItem, object item)
        {
            if (InValidPrefab())
            {
                return;
            }
            
            var cellInfo = m_CellInfos[index];
            if (cellInfo.obj != null)
            {
                SetPoolsObj(cellInfo.obj);
                cellInfo.Clear();
            }
        }

        protected virtual void MoveItem(int oldIndex, int index, object item)
        {
            if (InValidPrefab())
            {
                return;
            }
            
            RemoveItem(oldIndex);
            InsertItems(index,1);
        }

        protected virtual void ResetItem()
        {
            if (InValidPrefab())
            {
                return;
            }
            
            ShowList(0,true);
        }
        
        protected virtual void RemoveItem(int index)
        {
            if (InValidPrefab())
            {
                return;
            }
            
            m_MaxCount--;
            bool bLastShowing = IsShowingLastItem();
            var cellInfo = m_CellInfos[index];
            m_CellInfos.RemoveAt(index);
            if (cellInfo.obj != null)
            {
                SetPoolsObj(cellInfo.obj);
                cellInfo.Clear();
            }
            ReferencePool.Release(cellInfo);
            
            UpdateContentSize();
            
            if (bLastShowing)
            {
                Jump2Start();
            }

            ClampScrollView();
            
            m_Dirty = true;
        }

        protected virtual bool InValidPrefab()
        {
            return !prefab && m_FuncGetPrefabTemplate == null;
        }

        private float GetItemAdaptingSize(int idx)
        {
            var item = Items[idx];
            float size = 0;

            if (item is ICircularScrollItem circularItem)
            {
                circularItem.CalculateItemSize();

                size = this.m_Direction == e_Direction.Horizontal ? circularItem.ItemWidth : circularItem.ItemHeight;
            }

            return size;
        }
    }
}
