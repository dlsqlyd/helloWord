using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace DH.Config
{
    public interface ICfgCollectionBase
    {
        void Load();

        void LoadAsyncWithCallback(Action callback);
        
        UniTask LoadAsync();
    }
}
