using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using MessagePack;
using DH.Config;
using System;

using UnityEngine.Scripting;

namespace Slot.Config 
{
	[Preserve]
	[DHDataTableObject]
	[MessagePackObject]
	public class AttributesLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "attribDescribe")]
		public string AttribDescribe { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "attribName")]
		public string AttribName { get; private set; }

		public AttributesLanguageCfg()
		{
		}

		[SerializationConstructor]
		public AttributesLanguageCfg(int Id, string AttribDescribe, string AttribName)
		{
			this.Id = Id;
			this.AttribDescribe = AttribDescribe;
			this.AttribName = AttribName;
		}
	}
	public partial class AttributesLanguageCfgCollection : LocalizeCollectionBase<AttributesLanguageCfg>
	{
		private const string dataPath = "strings/{0}/AttributesLanguage";
		private Dictionary<int, AttributesLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<AttributesLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AttributesLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadLocalizeTableAsync<AttributesLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AttributesLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public AttributesLanguageCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

	}
}