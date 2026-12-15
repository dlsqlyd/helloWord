using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace DH.Customer
{
    public static class CamelCaseConvertersSetting
    {
        public static readonly DefaultContractResolver ContractResolver = new()
        {
            NamingStrategy = new CamelCaseNamingStrategy()
        };

        public static readonly JsonSerializerSettings? Default = new()
        {
            ContractResolver = ContractResolver,
            Formatting = Formatting.None
        };
    }
}