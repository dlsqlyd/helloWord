using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace BGame.Battle
{
    //这是一个List和字典的结合，这样可以让字典的Key也有顺序。
    public class MapList<K,V>
    {
        private Dictionary<K,V> dictionary = null;
        private List<K> list = null;
        public MapList()
        {
            dictionary = new Dictionary<K, V>(); 
            list = new List<K>();
        }
        public MapList(int count)
        {
            dictionary = new Dictionary<K, V>(count); 
            list = new List<K>(count);
        } 
        public Dictionary<K,V> GetMap()
        { 
            return dictionary;
        }

        public V GetValue(K key)
        {
            return dictionary[key];
        } 

        public void Add(K key,V value)
        {
            dictionary.Add(key,value);
            list.Add(key);
        }

        public void Remove(K key)
        {
            dictionary.Remove(key);
            list.Remove(key);
        }

        public bool ContainsKey(K key)
        {
            return dictionary.ContainsKey(key);
        }

        public bool TryGetValue(K key,out V value)
        { 
            return dictionary.TryGetValue(key,out value);
        }

        public void Clear()
        {
            dictionary.Clear(); 
            list.Clear(); 
        }
    
        public JInt Count { get => list.Count; }
        public List<K> Keys { get => list; }
        //重载
        public V this[K key]
        {
            get { return dictionary[key]; }
            set { dictionary[key] = value; }
        }
    }
}
