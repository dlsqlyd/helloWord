#if DH_CONFIG_EXAMPLE
using System.Collections.Generic;
using DHFramework;
using UnityEngine;

namespace DH.Config.Editor.UnitTest
{
    public class EnumCompareTest : MonoBehaviour
    {
        internal enum DayOfWeek
        {
            A,
            B,
            C,
            D,
            E,
            F,
            G,
            H,
            I,
            J,
            K,
            L,
            M,
            N,
            O,
            P,
            Q,
            R,
            S,
            T,
            U,
            V,
            W,X,Y,Z
        }
        
        const int MaxDayOfWeek = (int)DayOfWeek.Z;
        const int Interations = 10000000;
        
        [ContextMenu("AddTest")]
        private void AddTest()
        {
            Dictionary<DayOfWeek, int> item = new Dictionary<DayOfWeek, int>();
            Dictionary<int, int> intItem = new Dictionary<int, int>();
            Dictionary<int, int> intCompareItem = new Dictionary<int, int>(IntComparer.Default);
            Dictionary<DayOfWeek, int> itemCompare = new Dictionary<DayOfWeek, int>(EnumComparer<DayOfWeek>.Default);
            Dictionary<long, int> longItem = new Dictionary<long, int>();
            Dictionary<long, int> longCompareItem = new Dictionary<long, int>(LongComparer.Default);
            Dictionary<string, int> stringItem = new Dictionary<string, int>();
            Dictionary<string, int> stringCompareItem = new Dictionary<string, int>(StringComparer.Default);

            using (new Benchmark("No Compare"))
            {
                PopulateDictionary(item, Interations);
            }
            using (new Benchmark("Enum Compare"))
            {
                PopulateDictionary(itemCompare, Interations);
            }
            using (new Benchmark("Int No Compare"))
            {
                PopulateDictionary(intItem, Interations);
            }
            using (new Benchmark("Int Compare"))
            {
                PopulateDictionary(intCompareItem, Interations);
            }
            using (new Benchmark("Long No Compare"))
            {
                PopulateDictionary(longItem, Interations);
            }
            using (new Benchmark("Long Compare"))
            {
                PopulateDictionary(longCompareItem, Interations);
            }
            using (new Benchmark("String No Compare"))
            {
                PopulateDictionary(stringItem, Interations);
            }
            using (new Benchmark("String Compare"))
            {
                PopulateDictionary(stringCompareItem, Interations);
            }
        }
        
        void PopulateDictionary(Dictionary<DayOfWeek, int> map, int iters)
        {
            for (var i = 0; i < iters; i++)
            {
                var key = (DayOfWeek)(i % MaxDayOfWeek);
                map[key] = i;
            }
        }
        
        void PopulateDictionary(Dictionary<int, int> map, int iters)
        {
            for (var i = 0; i < iters; i++)
            {
                var key = (i % MaxDayOfWeek);
                map[key] = i;
            }
        }
        
        void PopulateDictionary(Dictionary<long, int> map, int iters)
        {
            for (var i = 0; i < iters; i++)
            {
                var key = (i);
                map[key] = i;
            }
        }
        
        void PopulateDictionary(Dictionary<string, int> map, int iters)
        {
            for (var i = 0; i < iters; i++)
            {
                var key = i;
                map[key.ToString()] = i;
            }
        }
    }
}
#endif