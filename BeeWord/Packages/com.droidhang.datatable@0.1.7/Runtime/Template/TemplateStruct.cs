using System.Collections.Generic;
using MessagePack;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace DH.Config.Template
{ 
    [Preserve]
    [DHDataTableObject]
    [MessagePackObject]
    public class TestReward 
    {
        [Key(0)]
        [JsonProperty(PropertyName = "id")]
        public long Id { get; private set; }
            
        [Key(1)]
        [JsonProperty(PropertyName = "count")]
        public long Count { get; private set; }
        
        [Key(2)]
        [JsonProperty(PropertyName = "p1")]
        public List<long> P1 { get; private set; }

        public TestReward()
        {
        }

        [SerializationConstructor]
        public TestReward(long id, long count,List<long> p1)
        {
            this.Id = id;
            this.Count = count;
            this.P1 = p1;
        }
    }
}