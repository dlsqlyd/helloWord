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
	public class SoulGearSkillLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skillDescriptionTips")]
		public string SkillDescriptionTips { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "skillDescription")]
		public string SkillDescription { get; private set; }

		public SoulGearSkillLanguageCfg()
		{
		}

		[SerializationConstructor]
		public SoulGearSkillLanguageCfg(int Id, string SkillDescriptionTips, string SkillDescription)
		{
			this.Id = Id;
			this.SkillDescriptionTips = SkillDescriptionTips;
			this.SkillDescription = SkillDescription;
		}
	}
	public partial class SoulGearSkillLanguageCfgCollection : LocalizeCollectionBase<SoulGearSkillLanguageCfg>
	{
		private const string dataPath = "strings/{0}/SoulGearSkillLanguage";
		private Dictionary<int, SoulGearSkillLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<SoulGearSkillLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SoulGearSkillLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<SoulGearSkillLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SoulGearSkillLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SoulGearSkillLanguageCfg GetDataById(int id)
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