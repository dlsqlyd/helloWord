using System;
using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using DH.UIFramework.Contexts;
using DH.UIFramework.Converters;
using DH.UIFramework.Observables;
using DH.UIFramework.Proxy;
using UnityEngine;
using UnityEngine.UI;

namespace DH.UIFramework
{
    public class BaseView : MonoBehaviour,IConverter
    {
        public BindingContextLifecycle BindingContext
        {
            get
            {
                if (bindingContextLifecycle) return bindingContextLifecycle;

                bindingContextLifecycle = GetComponent<BindingContextLifecycle>();
                if (!bindingContextLifecycle)
                {
                    this.BindingContext();
                    bindingContextLifecycle = GetComponent<BindingContextLifecycle>();
                }

                return bindingContextLifecycle;
            }
        }
        
        private BindingContextLifecycle bindingContextLifecycle;
        
        private Dictionary<string, List<Sprite>> cacheSprite = new Dictionary<string, List<Sprite>>();
        private HashSet<long> loadingTasks = new HashSet<long>();

        public int ConfigKey { get; set; }
        public bool Active { set; get; }

        public virtual void Create()
        {
            
        }
        
        public virtual void ApplySortingOrder(int order)
        {
            
        }

        public virtual void Release()
        {
#if BEEWORD_DH_ONLINE
            foreach (var item in loadingTasks)
            {
                AssetsManager.CancelLoad(item);
            }

            foreach (var item in cacheSprite)
            {
                foreach (var sprite in item.Value)
                {
                    AssetsManager.Release(sprite);
                }
            }
#endif
            if (BindingContext != null)
            {
                BindingContext.BindingContext.Clear();
            }
        }

        public void ConvertDirectly(string path, Image image)
        {
#if BEEWORD_DH_ONLINE
            if (cacheSprite.TryGetValue(path,out var cache))
            {
                image.sprite = cache[0];
                return;
            }

            image.enabled = false;
            long id = 0;
            id = AssetsManager.LoadSpriteAsync(path, (sprite) =>
            {
                image.enabled = true;
                image.sprite = sprite;
                loadingTasks.Remove(id);
                // 有可能出现同时加载同一个名称的图片，此时为保证资源释放的对称性，需要把重复的Sprite对象也保存
                // 在释放资源时保持引用计数一致
                if (!cacheSprite.ContainsKey(path))
                {
                    cacheSprite.Add(path,new List<Sprite>(){sprite});
                }
                else
                {
                    cacheSprite[path].Add(sprite);
                }
                
            });
            loadingTasks.Add(id);
#endif
        }
        
        public void Convert(object value,IModifiable target)
        {
#if BEEWORD_DH_ONLINE
            if (value == null)
            {
                return;
            }
            
            var path = value.ToString();
            if (cacheSprite.TryGetValue(path,out var cache))
            {
                target.SetValue(cache[0]);
                return;
            }

            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            long id = 0;
            id = AssetsManager.LoadSpriteAsync(path, (sprite) =>
            {
                target.SetValue(sprite);
                loadingTasks.Remove(id);
                // 有可能出现同时加载同一个名称的图片，此时为保证资源释放的对称性，需要把重复的Sprite对象也保存
                // 在释放资源时保持引用计数一致
                if (!cacheSprite.ContainsKey(path))
                {
                    cacheSprite.Add(path,new List<Sprite>(){sprite});
                }
                else
                {
                    cacheSprite[path].Add(sprite);
                }
                
            });
            loadingTasks.Add(id);
#endif
        }

        public object ConvertBack(object value)
        {
            throw new NotImplementedException();
        }
    }
}