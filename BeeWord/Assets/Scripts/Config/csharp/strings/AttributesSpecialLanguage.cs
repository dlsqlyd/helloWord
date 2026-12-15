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
	public class AttributesSpecialLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		public AttributesSpecialLanguageCfg()
		{
		}

		[SerializationConstructor]
		public AttributesSpecialLanguageCfg(int Id, string Name)
		{
			this.Id = Id;
			this.Name = Name;
		}
	}
	public partial class AttributesSpecialLanguageCfgCollection : LocalizeCollectionBase<AttributesSpecialLanguageCfg>
	{
		private const string dataPath = "strings/{0}/AttributesSpecialLanguage";
		private Dictionary<int, AttributesSpecialLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<AttributesSpecialLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AttributesSpecialLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<AttributesSpecialLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AttributesSpecialLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public AttributesSpecialLanguageCfg GetDataById(int id)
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