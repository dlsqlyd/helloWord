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
	public class SkillContractCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skill")]
		public List<int> Skill { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "schedule")]
		public List<int> Schedule { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "consumeNum")]
		public List<List<Consume>> ConsumeNum { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "AttributeId")]
		public List<int> AttributeId { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "AttributeValue")]
		public List<List<int>> AttributeValue { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "skillValue")]
		public List<int> SkillValue { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "language")]
		public string Language { get; private set; }

		public SkillContractCfg()
		{
		}

		[SerializationConstructor]
		public SkillContractCfg(int Id, List<int> Skill, List<int> Schedule, List<List<Consume>> ConsumeNum, List<int> AttributeId, List<List<int>> AttributeValue, List<int> SkillValue, string Language)
		{
			this.Id = Id;
			this.Skill = Skill;
			this.Schedule = Schedule;
			this.ConsumeNum = ConsumeNum;
			this.AttributeId = AttributeId;
			this.AttributeValue = AttributeValue;
			this.SkillValue = SkillValue;
			this.Language = Language;
		}
	}
	public partial class SkillContractCfgCollection : CfgCollectionBase<SkillContractCfg>
	{
		private const string dataPath = "SkillContract";
		private Dictionary<int, SkillContractCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillContractCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillContractCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SkillContractCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillContractCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillContractCfg GetDataById(int id)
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