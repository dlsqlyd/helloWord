using System;
using System.Collections;
using System.Collections.Specialized;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DH.Customer
{
    public interface IDropdownItem
    {
        string Name { get; }
    }
    
    /// <summary>
    /// 简化版本Dropdown绑定
    /// </summary>
    [RequireComponent(typeof(TMP_Dropdown))]
    public class DropdownBinder : MonoBehaviour
    {
        [Serializable]
        /// <summary>
        /// UnityEvent callback for when a dropdown current option is changed.
        /// </summary>
        public class DropdownEvent : UnityEvent<string>
        {
            
        }
        
        private IList items;
        private TMP_Dropdown owner;
        private string valueText;
        public DropdownEvent onValueChanged;
        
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
                RefreshView();

                collection = this.items as INotifyCollectionChanged;
                if (collection != null)
                    collection.CollectionChanged += OnCollectionChanged;
            }
        }

        public string ValueText
        {
            get => valueText;
            set => valueText = value;
        }

        private void Start()
        {
            owner = GetComponent<TMP_Dropdown>();
            owner.onValueChanged.AddListener(OnValueChanged);
            RefreshView();
        }

        private void OnValueChanged(int value)
        {
            valueText = (items[value] as IDropdownItem)?.Name;
            onValueChanged.Invoke(valueText);
        }

        private void RefreshView()
        {
            if (!owner)
            {
                return;
            }

            if (items == null)
            {
                return;
            }
            
            owner.options.Clear();
            foreach (var item in items)
            {
                var dropdownItem = item as IDropdownItem;
                if (dropdownItem == null)
                {
                    throw new Exception("Only support object implement IDropdownItem");
                }
                
                owner.options.Add(new TMP_Dropdown.OptionData()
                {
                    text = dropdownItem.Name
                });
            }

            if (items.Count > 0)
            {
                owner.captionText.text = (items[0] as IDropdownItem)?.Name;
                valueText = owner.captionText.text;
                onValueChanged.Invoke(valueText);
            }
        }
        
        protected void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs eventArgs)
        {
            RefreshView();
        }
    }
}