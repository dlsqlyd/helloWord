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
	public class SkillGroupCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "job")]
		public int Job { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "skillUp")]
		public int SkillUp { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "skillWear")]
		public int SkillWear { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "skillStrengthen")]
		public List<int> SkillStrengthen { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "skillLv")]
		public int SkillLv { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "upSkillCost")]
		public List<Consume> UpSkillCost { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "puckPosition")]
		public int PuckPosition { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "skillType")]
		public int SkillType { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "elfDinoName")]
		public string ElfDinoName { get; private set; }

		public SkillGroupCfg()
		{
		}

		[SerializationConstructor]
		public SkillGroupCfg(int Id, int Job, int SkillUp, int SkillWear, List<int> SkillStrengthen, int SkillLv, List<Consume> UpSkillCost, int PuckPosition, int SkillType, string ElfDinoName)
		{
			this.Id = Id;
			this.Job = Job;
			this.SkillUp = SkillUp;
			this.SkillWear = SkillWear;
			this.SkillStrengthen = SkillStrengthen;
			this.SkillLv = SkillLv;
			this.UpSkillCost = UpSkillCost;
			this.PuckPosition = PuckPosition;
			this.SkillType = SkillType;
			this.ElfDinoName = ElfDinoName;
		}
	}
	public partial class SkillGroupCfgCollection : CfgCollectionBase<SkillGroupCfg>
	{
		private const string dataPath = "SkillGroup";
		private Dictionary<int, SkillGroupCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillGroupCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillGroupCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SkillGroupCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillGroupCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillGroupCfg GetDataById(int id)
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