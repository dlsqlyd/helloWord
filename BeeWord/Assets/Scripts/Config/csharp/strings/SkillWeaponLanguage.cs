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
	public class SkillWeaponLanguageCfg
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

		public SkillWeaponLanguageCfg()
		{
		}

		[SerializationConstructor]
		public SkillWeaponLanguageCfg(int Id, string SkillDescriptionTips, string SkillDescription)
		{
			this.Id = Id;
			this.SkillDescriptionTips = SkillDescriptionTips;
			this.SkillDescription = SkillDescription;
		}
	}
	public partial class SkillWeaponLanguageCfgCollection : LocalizeCollectionBase<SkillWeaponLanguageCfg>
	{
		private const string dataPath = "strings/{0}/SkillWeaponLanguage";
		private Dictionary<int, SkillWeaponLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<SkillWeaponLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillWeaponLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<SkillWeaponLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillWeaponLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillWeaponLanguageCfg GetDataById(int id)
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