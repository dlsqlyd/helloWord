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
	public class SkillLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skillDescriptionTips")]
		public string SkillDescriptionTips { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "skillName")]
		public string SkillName { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "skillDescription")]
		public string SkillDescription { get; private set; }

		public SkillLanguageCfg()
		{
		}

		[SerializationConstructor]
		public SkillLanguageCfg(int Id, string SkillDescriptionTips, string SkillName, string SkillDescription)
		{
			this.Id = Id;
			this.SkillDescriptionTips = SkillDescriptionTips;
			this.SkillName = SkillName;
			this.SkillDescription = SkillDescription;
		}
	}
	public partial class SkillLanguageCfgCollection : LocalizeCollectionBase<SkillLanguageCfg>
	{
		private const string dataPath = "strings/{0}/SkillLanguage";
		private Dictionary<int, SkillLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<SkillLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<SkillLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillLanguageCfg GetDataById(int id)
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