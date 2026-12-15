using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MessagePack;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace DH.Config.Template
{
    [Preserve]
    [DHDataTableObject]
    [MessagePackObject]
    public class MultiLanguageCfg
    {
        [Key(0)]
        [JsonProperty(PropertyName = "id")]
        public string Id { get; private set; }
		
        [Key(1)]
        [JsonProperty(PropertyName = "name")]
        public string Name { get; private set; }

        public MultiLanguageCfg()
        {
			
        }

        [SerializationConstructor]
        public MultiLanguageCfg(string id, string name)
        {
            this.Id = id;
            this.Name = name;
        }
		
    }
	
    public partial class MultiLanguageCfgCollection : LocalizeCollectionBase<MultiLanguageCfg>
    {
        private const string dataPath = "string/{0}/global"; //路径不需要后缀
        private Dictionary<string, MultiLanguageCfg> idMapItems; //主key使用的dictionary

        public override void Load()
        {
            if (loaded)
            {
                return;
            }
			
            var config = DataTableManager.LoadLocalizeTable<MultiLanguageCfg>(dataPath);
            dataItems = config.Data;

            #region 填充对应key使用的dictionary

            idMapItems = new Dictionary<string, MultiLanguageCfg>();
			
            foreach(var item in dataItems) 
            {
                AddItem(idMapItems, item.Id, item);
            }

            #endregion
			
            loaded = true;
        }

        public override async UniTask LoadAsync()
        {
            if (loaded)
            {
                return;
            }
			
            var config = await DataTableManager.LoadLocalizeTableAsync<MultiLanguageCfg>(dataPath);
            dataItems = config.Data;

            #region 填充对应key使用的dictionary

            idMapItems = new Dictionary<string, MultiLanguageCfg>();
			
            foreach(var item in dataItems) 
            {
                AddItem(idMapItems, item.Id, item);
            }

            #endregion
			
            loaded = true;
        }


        #region 使用对应key返回对象的接口
		
        public MultiLanguageCfg GetDataById(string id)
        {
            Load();
			
            if(!idMapItems.TryGetValue(id, out var item))
            {
                return null;
            }
            return item;
        }

        #endregion
    }
}