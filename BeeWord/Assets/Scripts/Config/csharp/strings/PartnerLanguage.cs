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
	public class PartnerLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		public PartnerLanguageCfg()
		{
		}

		[SerializationConstructor]
		public PartnerLanguageCfg(int Id, string Name)
		{
			this.Id = Id;
			this.Name = Name;
		}
	}
	public partial class PartnerLanguageCfgCollection : LocalizeCollectionBase<PartnerLanguageCfg>
	{
		private const string dataPath = "strings/{0}/PartnerLanguage";
		private Dictionary<int, PartnerLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<PartnerLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<PartnerLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PartnerLanguageCfg GetDataById(int id)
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