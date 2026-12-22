#if false  // [disabled] Config/Proto/Data 已删除，老工具脚本注解
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BGame.Battle.Client;

namespace BGame.Battle
{
    public partial class EntityBaseTemp
    {
   
        int flag1;
        
        public void RefreshComp(ComponentBase[] compList)
        {
            for (int i = 0; i < compList.Length; i++)
            {
                ComponentBase baseComp = compList[i];
                if (baseComp == null)
                    continue;
                if (false)
                {}
                int flag2;
            }
        }
    }
}
#endif  // [disabled]
