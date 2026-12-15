using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DHFramework;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.ResourceManagement.Util;

namespace DH.Asset
{
    public class CustomCatalogSerializer
    {
        class CompactLocation : IResourceLocation
        {
            ResourceLocationMap m_Locator;
            string m_InternalId;
            string m_ProviderId;
            object m_Dependency;
            object m_Data;
            int m_HashCode;
            int m_DependencyHashCode;
            string m_PrimaryKey;
            Type m_Type;

            public string InternalId { get { return m_InternalId; } }
            public string ProviderId { get { return m_ProviderId; } }
            public IList<IResourceLocation> Dependencies
            {
                get
                {
                    if (m_Dependency == null)
                        return null;
                    IList<IResourceLocation> results;
                    m_Locator.Locate(m_Dependency, typeof(object), out results);
                    return results;
                }
            }
            public bool HasDependencies { get { return m_Dependency != null; } }

            public int DependencyHashCode { get { return m_DependencyHashCode; } }

            public object Data { get { return m_Data; } }

            public string PrimaryKey
            {
                get { return m_PrimaryKey; }
                set { m_PrimaryKey = value; }
            }

            public Type ResourceType { get { return m_Type; } }

            public override string ToString()
            {
                return m_InternalId;
            }

            public int Hash(Type t)
            {
                // 延迟初始化HashCode,使用时再计算
                if (m_HashCode == 0)
                {
                    m_HashCode = m_InternalId.GetHashCode() * 31 + m_ProviderId.GetHashCode();
                }
                
                return (m_HashCode * 31 + t.GetHashCode()) * 31 + DependencyHashCode;
            }
            
            public CompactLocation(ResourceLocationMap locator, string internalId, string providerId, object dependencyKey, object data, int depHash, string primaryKey, Type type)
            {
                m_Locator = locator;
                m_InternalId = internalId;
                m_ProviderId = providerId;
                m_Dependency = dependencyKey;
                m_Data = data;
                m_DependencyHashCode = depHash;
                m_PrimaryKey = primaryKey;
                m_Type = type == null ? typeof(object) : type;
            }
        }
        
        class KeyIndexer<T>
        {
            public List<T> values;
            public Dictionary<T, int> map;

            public KeyIndexer(IEnumerable<T> keyCollection, int capacity)
            {
                values = new List<T>(capacity);
                map = new Dictionary<T, int>(capacity);
                if (keyCollection != null)
                    Add(keyCollection);
            }

            public void Add(IEnumerable<T> keyCollection)
            {
                bool isNew = false;
                foreach (var key in keyCollection)
                    Add(key, ref isNew);
            }

            public void Add(T key, ref bool isNew)
            {
                int index;
                if (!map.TryGetValue(key, out index))
                {
                    isNew = true;
                    map.Add(key, values.Count);
                    values.Add(key);
                }
            }
            
            public void Add(T key, out int index)
            {
                if (!map.TryGetValue(key, out index))
                {
                    map.Add(key, values.Count);
                    values.Add(key);
                    index = values.Count - 1;
                }
            }
        }

        class KeyIndexer<TVal, TKey>
        {
            public List<TVal> values;
            public Dictionary<TKey, int> map;

            public KeyIndexer(IEnumerable<TKey> keyCollection, Func<TKey, TVal> func, int capacity)
            {
                values = new List<TVal>(capacity);
                map = new Dictionary<TKey, int>(capacity);
                if (keyCollection != null)
                    Add(keyCollection, func);
            }

            void Add(IEnumerable<TKey> keyCollection, Func<TKey, TVal> func)
            {
                foreach (var key in keyCollection)
                    Add(key, func(key));
            }

            public void Add(TKey key, TVal val)
            {
                int index;
                if (!map.TryGetValue(key, out index))
                {
                    map.Add(key, values.Count);
                    values.Add(val);
                }
            }

            public TVal this[TKey key]
            {
                get { return values[map[key]]; }
            }
        }

        public static void CustomSerializeToStream(IList<ContentCatalogDataEntry> data,
            BinaryWriter writer)
        {
            var providers = new KeyIndexer<string>(data.Select(s => s.Provider), 10);
            var types = new KeyIndexer<Type>(data.Select(s => s.ResourceType), 50);
            var keys = new KeyIndexer<object>(data.SelectMany(s => s.Keys), data.Count * 3);
            keys.Add(data.SelectMany(s => s.Dependencies));
            
            var keyIndexToEntries = new KeyIndexer<List<ContentCatalogDataEntry>, object>(keys.values, s => new List<ContentCatalogDataEntry>(), keys.values.Count);
            
            var entryIndex = new Dictionary<ContentCatalogDataEntry, int>(data.Count);
            var internalIds = new KeyIndexer<string>(data.Select(s => s.InternalId), data.Count);
            var internalIdsArray = internalIds.values.ToArray();
            var optimizedInternalId = new Dictionary<string, string>();
            var optimizedInternalIdIndex = new Dictionary<string, int>();
            var optimizedKeys = new Dictionary<string, string>();
            var optimizedKeysIndex = new Dictionary<string, int>();
            var internalIdPrefixes = new List<string>();
            var prefixIndices = new Dictionary<string, int>();
            
            //create buckets of key to data entry
            for (int i = 0; i < data.Count; i++)
            {
                var e = data[i];
                entryIndex.Add(e, i);
                foreach (var k in e.Keys)
                {
                    keyIndexToEntries[k].Add(e);
                }
            }
            
            //create extra entries for dependency sets
            Dictionary<int, object> hashSources = new Dictionary<int, object>();
            int originalEntryCount = data.Count;
            for (int i = 0; i < originalEntryCount; i++)
            {
                var entry = data[i];
                if (entry.Dependencies == null || entry.Dependencies.Count < 2)
                    continue;

                int hashCode = CalculateCollectedHash(entry.Dependencies, hashSources);

                bool isNew = false;
                keys.Add(hashCode, ref isNew);
                if (isNew)
                {
                    //if this combination of dependencies is new, add a new entry and add its key to all contained entries
                    var deps = entry.Dependencies.Select(d => keyIndexToEntries[d][0]).ToList();
                    keyIndexToEntries.Add(hashCode, deps);
                    keys.Add(hashCode,out int index);
                    foreach (var dep in deps)
                        dep.Keys.Add(hashCode);
                }

                //reset the dependency list to only contain the key of the new set
                entry.Dependencies.Clear();
                entry.Dependencies.Add(hashCode);
            }

            for (int i = 0; i < internalIdsArray.Length; i++)
            {
                var newId = ExtractCommonPrefixPath(internalIdPrefixes, prefixIndices,
                    internalIdsArray[i],out int index);
                if (newId == internalIdsArray[i])
                {
                    newId = ExtractCommonPrefix(internalIdPrefixes, prefixIndices,
                        internalIdsArray[i],out index);
                }
                    
                optimizedInternalId.Add(internalIdsArray[i],newId);
                optimizedInternalIdIndex.Add(internalIdsArray[i],index);
            }

            
            foreach (var item in keys.values)
            {
                if (item is string)
                {
                    var newId = ExtractCommonPrefix(internalIdPrefixes, prefixIndices,
                        item.ToString(),out int index);
                    if (newId == item.ToString())
                    {
                        newId = ExtractCommonPrefixPath(internalIdPrefixes, prefixIndices,
                            item.ToString(),out index);
                    }
                    optimizedKeys.Add(item.ToString(),newId);
                    optimizedKeysIndex.Add(item.ToString(),index);
                }
            }

            writer.WriteArray(internalIdPrefixes);
            writer.WriteArray(providers.values);
            writer.WriteArray(types.values);
            
            writer.Write(internalIds.values.Count);
            foreach (var item in internalIds.values)
            {
                if (optimizedInternalId.ContainsKey(item))
                {
                    writer.Write(optimizedInternalIdIndex[item]);
                    writer.Write(optimizedInternalId[item]);
                }
                else
                {
                    writer.Write(-1);
                    writer.Write(item);
                }
            }
  
            writer.Write(keys.values.Count);
            foreach (var item in keys.values)
            {
                if (item is string)
                {
                    writer.Write((byte)1);
                    var itemKey = item.ToString();
                    if (optimizedKeys.TryGetValue(itemKey, out var index))
                    {
                        writer.Write(optimizedKeysIndex[itemKey]);
                        writer.Write(optimizedKeys[itemKey]);
                    }
                    else
                    {
                        writer.Write(-1);
                        writer.Write(item.ToString());
                    }
                }
                else
                {
                    writer.Write((byte)0);
                    writer.WriteObjectToByteList(item);
                }
            }
            
            writer.Write(data.Count);
            for (int i = 0; i < data.Count; i++)
            {
                var item = data[i];
                writer.Write(internalIds.values.IndexOf(item.InternalId));
                writer.Write((ushort)providers.values.IndexOf(item.Provider));
                writer.Write((ushort)types.values.IndexOf(item.ResourceType));
                writer.Write(keys.map[item.Keys.First()]);
                if (item.Dependencies?.Count > 0)
                {
                    writer.Write((byte)1);
                    writer.Write(GetHashCodeForEnumerable(item.Dependencies));
                    writer.Write(keyIndexToEntries.map[item.Dependencies[0]]);
                }
                else
                {
                    writer.Write((byte)0);
                }
            }
            
            foreach (var item in keys.values)
            {
                var entries = keyIndexToEntries[item];
                writer.Write((ushort)entries.Count);
                foreach (var entry in entries)
                {
                    writer.Write(entryIndex[entry]);
                }
            }
        }

        public static ResourceLocationMap CustomDeserializeStream(BinaryReader reader)
        {
            string[] prefixes = reader.ReadArray();
            string[] providers = reader.ReadArray();
            Type[] types = reader.ReadTypeArray();
            string[] internalIds = reader.ReadArray(prefixes);

            int keyCount = reader.ReadInt32();
            object[] keys = new object[keyCount];
            for(int index=0;index < keyCount;index++)
            {
                if (reader.ReadByte() == 0)
                {
                    keys[index] = reader.ReadObjectFromByteArray();
                }
                else
                {
                    int prefixIndex = reader.ReadInt32();
                    keys[index] = reader.ReadString();
                    if (prefixIndex != -1)
                    {
                        keys[index] =
                            DHUtility.Format("{0}{1}", prefixes[prefixIndex], keys[index]);
                    }
                }
            }

            int entryCount = reader.ReadInt32();
            var locations = new CompactLocation[entryCount];
            var locator = new ResourceLocationMap(string.Empty,100);
            for(int index=0;index < entryCount;index++)
            {
                int internalIdIndex = reader.ReadInt32();
                ushort providerIndex = reader.ReadUInt16();
                ushort resourceTypeIndex = reader.ReadUInt16();
                int keyIndex = reader.ReadInt32();
                
                byte dependencyCount = reader.ReadByte();
                int dependencyKeyIndex = -1;
                int depHashCode = 0;
                if (dependencyCount > 0)
                {
                    depHashCode = reader.ReadInt32();
                    dependencyKeyIndex = reader.ReadInt32();
                }

                //locations[index] = new CompactLocation();
                locations[index] = new CompactLocation(locator, Addressables.ResolveInternalId(internalIds[internalIdIndex]),
                    providers[providerIndex],dependencyKeyIndex == -1 ? null : keys[dependencyKeyIndex], null,
                    depHashCode, keys[keyIndex].ToString(), types[resourceTypeIndex]);
            }
            
            for (int index = 0; index < keyCount; index++)
            {
                var key = keys[index];
                ushort itemCount = reader.ReadUInt16();
                var locs = new IResourceLocation[itemCount];
                for (int b = 0; b < itemCount; b++)
                {
                    locs[b] = locations[reader.ReadInt32()];
                }
                locator.Add(key, locs);
            }

            return locator;
        }

        internal static string ExtractCommonPrefix(List<string> internalIdPrefixes,
            Dictionary<string, int> prefixIndices, string v,out int index)
        {
            var s = v.IndexOf('_');
            index = -1;
            if (s <= 0)
                return v;
            var prefix = v.Substring(0, s);
            if (!prefixIndices.TryGetValue(prefix, out index))
            {
                prefixIndices.Add(prefix, index = internalIdPrefixes.Count);
                internalIdPrefixes.Add(prefix);
            }

            return v.Substring(s);
        }
        
        internal static string ExtractCommonPrefixPath(List<string> internalIdPrefixes,
            Dictionary<string, int> prefixIndices, string v,out int index)
        {
            var s = v.LastIndexOf('/');
            index = -1;
            if (s <= 0)
                return v;
            var prefix = v.Substring(0, s);
            if (!prefixIndices.TryGetValue(prefix, out index))
            {
                prefixIndices.Add(prefix, index = internalIdPrefixes.Count);
                internalIdPrefixes.Add(prefix);
            }

            return v.Substring(s);
        }

        internal static int CalculateCollectedHash(List<object> objects,
            Dictionary<int, object> hashSources)
        {
            var hashSource = new HashSet<object>(objects);
            var hashCode = GetHashCodeForEnumerable(hashSource);
            if (hashSources.TryGetValue(hashCode, out var previousHashSource))
            {
                if (!(previousHashSource is HashSet<object> b) || !hashSource.SetEquals(b))
                    throw new Exception(
                        $"INCORRECT HASH: the same hash ({hashCode}) for different dependency lists:\nsource 1: {previousHashSource}\nsource 2: {hashSource}");
            }
            else
                hashSources.Add(hashCode, hashSource);

            return hashCode;
        }

        internal static int GetHashCodeForEnumerable(IEnumerable<object> set)
        {
            int hash = 0;
            foreach (object o in set)
                hash = hash * 31 + o.GetHashCode();
            return hash;
        }
    }
}