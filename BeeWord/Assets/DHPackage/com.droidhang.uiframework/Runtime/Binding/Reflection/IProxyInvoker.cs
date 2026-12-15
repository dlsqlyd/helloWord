

namespace DH.UIFramework.Reflection
{
    public interface IProxyInvoker: IInvoker
    {
        IProxyMethodInfo ProxyMethodInfo { get; }
    }
}
