using SP.Base;
using UnityEngine;

namespace SP.Framework
{
    public abstract class REMonoSingleton<T> : MonoBehaviour where T : Component
    {
        protected static T instance;
        public static T Instance
        {
            get
            {
                if (!instance)
                {
                    instance = FindObjectOfType(typeof(T)) as T;
                    if (instance == null)
                    {
                        var obj = new GameObject();
                        obj.hideFlags = HideFlags.DontSave;
                        instance = (T)obj.AddComponent(typeof(T));
                        var t = (instance as REMonoSingleton<T>);
                        string name = t.GetName();
                        if (string.IsNullOrEmpty(name))
                        {
                            name = typeof(T).ToString();
                        }
                        obj.name = name;
                        t.OnCreate();
                    }
                }
                return instance;
            }
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            if (!instance)
            {
                gameObject.hideFlags = HideFlags.DontSave;
                string name = GetName();
                if (string.IsNullOrEmpty(name))
                {
                    name = typeof(T).ToString();
                }
                gameObject.name = name;
                OnCreate();
                instance = this as T;
            }
        }

        protected virtual string GetName()
        {
            return string.Empty;
        }

        protected virtual void OnCreate()
        {

        }

        protected virtual void OnDestroy()
        {
            instance = null;
        }
    }
}