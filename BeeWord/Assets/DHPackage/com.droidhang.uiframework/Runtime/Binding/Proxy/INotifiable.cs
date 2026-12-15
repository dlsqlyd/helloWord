

using System;

namespace DH.UIFramework.Proxy
{

    public interface INotifiable
    {
        event EventHandler ValueChanged;
    }
}
