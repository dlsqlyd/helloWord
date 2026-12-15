
namespace SP.Base
{
    public interface IFixedUpdateable
    {
        Cysharp.Threading.Tasks.UniTask FixedUpdate();
    }
}