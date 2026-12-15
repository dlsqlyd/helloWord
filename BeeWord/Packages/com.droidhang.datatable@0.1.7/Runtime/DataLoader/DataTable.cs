using System.Collections.Generic;
using MessagePack;
using Newtonsoft.Json;

namespace DH.Config
{
    [MessagePackObject]
    public class DataTable<T> where T : new()
    {
        [Key(0)]
        [JsonProperty(PropertyName = "data")]
        public List<T> Data;

        public DataTable()
        {
            
        }

        [SerializationConstructor]
        public DataTable(List<T> data)
        {
            this.Data = data;
        }
    }
}