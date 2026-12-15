using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace DH.Customer
{
    public static class SnakeCaseConverterSetting
    {
        public static readonly DefaultContractResolver ContractResolver = new()
        {
            NamingStrategy = new SnakeCaseNamingStrategy()
        };

        public static readonly JsonSerializerSettings? Default = new()
        {
            ContractResolver = ContractResolver,
            Formatting = Formatting.None
        };
    }
}