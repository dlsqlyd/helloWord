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
	public class MountsLevelLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "desc")]
		public string Desc { get; private set; }

		public MountsLevelLanguageCfg()
		{
		}

		[SerializationConstructor]
		public MountsLevelLanguageCfg(int Id, string Desc)
		{
			this.Id = Id;
			this.Desc = Desc;
		}
	}
	public partial class MountsLevelLanguageCfgCollection : LocalizeCollectionBase<MountsLevelLanguageCfg>
	{
		private const string dataPath = "strings/{0}/MountsLevelLanguage";
		private Dictionary<int, MountsLevelLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<MountsLevelLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MountsLevelLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<MountsLevelLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MountsLevelLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public MountsLevelLanguageCfg GetDataById(int id)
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