using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace BGame.Battle
{
    public abstract class GameWorldBase : WorldBase
    {
        public override Type[] GetSystemTypes(bool isClient)
        {
            Type[] clientSystem = ClientSystem();
            Type[] gameSystems  = GameSystems();
            int num = clientSystem.Length;
            if (!isClient)
                num = 0;
            Type[] types = new Type[num + gameSystems.Length];

            int index = 0;

            for (int i = 0; i < gameSystems.Length; i++)
            {
                types[index++] = gameSystems[i];
            }
            if (isClient)
            {
                for (int i = 0; i < clientSystem.Length; i++)
                {
                    types[index++] = clientSystem[i];
                }
            }
            return types;
        }

        //游戏逻辑
        public abstract Type[] GameSystems();

        public abstract Type[] ClientSystem();
    }
}