using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BGame.Battle
{
    public class ECSGroup  {
        private string key;

        public string Key
        {
            get
            {
                return key;
            }
        }

        public string[] Components
        {
            get
            {
                return components;
            }
        }

        public int[] ComponentHashs
        {
            get
            {
                return componentHashs;
            }
        }

        private string[] components;
        private int[] componentHashs;

        public ECSGroup(string key, string[] components,WorldBase world)
        {
            this.key = key;
            this.components = components;
            componentHashs = new int[components.Length];
            for (int i = 0; i < componentHashs.Length; i++)
            {
                componentHashs[i] = world.componentType.GetComponentIndex(components[i]);
            }
        }
    }
}