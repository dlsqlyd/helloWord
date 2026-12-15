
namespace SP.Base
{
    public interface ILateUpdateable
    {
        Cysharp.Threading.Tasks.UniTask LateUpdate();
    }
}