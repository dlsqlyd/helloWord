using Cysharp.Threading.Tasks;
using UnityEngine;

namespace SP.Framework
{
    public interface ISceneObjectLoader
    {
        UniTask<T> UniTaskLoadSceneObjAsync<T>(string path, Transform parent) where T : BaseSceneObject;
    }
}