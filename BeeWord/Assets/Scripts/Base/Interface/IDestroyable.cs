using Cysharp.Threading.Tasks;

namespace SP.Base
{
    public interface IDestroyable
    {
        UniTask Destroy();
    }
}
