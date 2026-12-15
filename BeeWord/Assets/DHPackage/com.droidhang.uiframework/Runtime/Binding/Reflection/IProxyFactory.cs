

using System;

namespace DH.UIFramework.Reflection
{
    public interface IProxyFactory
    {
        IProxyType Create(Type type);
    }
}
