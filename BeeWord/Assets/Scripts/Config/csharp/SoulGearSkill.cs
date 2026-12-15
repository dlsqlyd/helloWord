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
	public class SoulGearSkillCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skillId")]
		public int SkillId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "buffId")]
		public List<int> BuffId { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "buffHarm")]
		public List<int> BuffHarm { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "buffRegeneration")]
		public List<int> BuffRegeneration { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "buffShield")]
		public List<int> BuffShield { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "buffDuration")]
		public List<int> BuffDuration { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "buffNum")]
		public int BuffNum { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "buffWeight")]
		public int BuffWeight { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "effectId")]
		public List<int> EffectId { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "skillEnergy")]
		public int SkillEnergy { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "skillCd")]
		public int SkillCd { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "passiveSkills")]
		public List<int> PassiveSkills { get; private set; }

		public SoulGearSkillCfg()
		{
		}

		[SerializationConstructor]
		public SoulGearSkillCfg(int Id, int SkillId, List<int> BuffId, List<int> BuffHarm, List<int> BuffRegeneration, List<int> BuffShield, List<int> BuffDuration, int BuffNum, int BuffWeight, List<int> EffectId, int SkillEnergy, int SkillCd, List<int> PassiveSkills)
		{
			this.Id = Id;
			this.SkillId = SkillId;
			this.BuffId = BuffId;
			this.BuffHarm = BuffHarm;
			this.BuffRegeneration = BuffRegeneration;
			this.BuffShield = BuffShield;
			this.BuffDuration = BuffDuration;
			this.BuffNum = BuffNum;
			this.BuffWeight = BuffWeight;
			this.EffectId = EffectId;
			this.SkillEnergy = SkillEnergy;
			this.SkillCd = SkillCd;
			this.PassiveSkills = PassiveSkills;
		}
	}
	public partial class SoulGearSkillCfgCollection : CfgCollectionBase<SoulGearSkillCfg>
	{
		private const string dataPath = "SoulGearSkill";
		private Dictionary<int, SoulGearSkillCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SoulGearSkillCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SoulGearSkillCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SoulGearSkillCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SoulGearSkillCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SoulGearSkillCfg GetDataById(int id)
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