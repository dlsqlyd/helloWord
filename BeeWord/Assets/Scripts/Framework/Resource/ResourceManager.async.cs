using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using DHFramework;
using SP.Base;
using UObject = UnityEngine.Object;

namespace SP.Framework
{
    public partial class ResourceManager
    {

        /// <summary>
        /// 异步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="parent"></param>
        /// <param name="worldStay"></param>
        /// <param name="complete"></param>
        public async UniTask<GameObject> UniTaskInstantiateAsync(string path, Transform parent, bool worldStay)
        {
#if BEEWORD_DH_ONLINE
            return await AssetsManager.InstantiateWithParentAsync(path, parent, worldStay);
#else
            return null;
#endif
        }

    }
}

#if UNITY_WEBGL && WECHAT_MINI
#else
#endif