using Cysharp.Threading.Tasks;

namespace DH.Config
{
    public interface ILoadConfigAdapter
    {
        byte[] LoadConfigBytes(string configPath);
        string LoadConfigText(string configPath);
        
        UniTask<byte[]> LoadConfigBytesAsync(string configPath);
        UniTask<string> LoadConfigTextAsync(string configPath);
        
    }
}