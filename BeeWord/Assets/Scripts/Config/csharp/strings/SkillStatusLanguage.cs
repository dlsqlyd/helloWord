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
	public class SkillStatusLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "describe")]
		public string Describe { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		public SkillStatusLanguageCfg()
		{
		}

		[SerializationConstructor]
		public SkillStatusLanguageCfg(int Id, string Describe, string Name)
		{
			this.Id = Id;
			this.Describe = Describe;
			this.Name = Name;
		}
	}
	public partial class SkillStatusLanguageCfgCollection : LocalizeCollectionBase<SkillStatusLanguageCfg>
	{
		private const string dataPath = "strings/{0}/SkillStatusLanguage";
		private Dictionary<int, SkillStatusLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<SkillStatusLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillStatusLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<SkillStatusLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillStatusLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillStatusLanguageCfg GetDataById(int id)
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