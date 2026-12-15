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
	public class HuntStatueLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "desc")]
		public string Desc { get; private set; }

		public HuntStatueLanguageCfg()
		{
		}

		[SerializationConstructor]
		public HuntStatueLanguageCfg(int Id, string Name, string Desc)
		{
			this.Id = Id;
			this.Name = Name;
			this.Desc = Desc;
		}
	}
	public partial class HuntStatueLanguageCfgCollection : LocalizeCollectionBase<HuntStatueLanguageCfg>
	{
		private const string dataPath = "strings/{0}/HuntStatueLanguage";
		private Dictionary<int, HuntStatueLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<HuntStatueLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntStatueLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<HuntStatueLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntStatueLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HuntStatueLanguageCfg GetDataById(int id)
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