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
	public class TalentCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "jobId")]
		public int JobId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "talentType")]
		public int TalentType { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "talentNum")]
		public int TalentNum { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "talentSumCost")]
		public int TalentSumCost { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "skillLv")]
		public int SkillLv { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "talentCost")]
		public List<int> TalentCost { get; private set; }

		public TalentCfg()
		{
		}

		[SerializationConstructor]
		public TalentCfg(int Id, int JobId, int TalentType, int TalentNum, int TalentSumCost, int SkillLv, List<int> TalentCost)
		{
			this.Id = Id;
			this.JobId = JobId;
			this.TalentType = TalentType;
			this.TalentNum = TalentNum;
			this.TalentSumCost = TalentSumCost;
			this.SkillLv = SkillLv;
			this.TalentCost = TalentCost;
		}
	}
	public partial class TalentCfgCollection : CfgCollectionBase<TalentCfg>
	{
		private const string dataPath = "Talent";
		private Dictionary<int, TalentCfg> idMapItems;
		private Dictionary<int, List<TalentCfg>> talentTypeMapItems;
		private Dictionary<int, List<TalentCfg>> talentNumMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TalentCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TalentCfg>();
			talentTypeMapItems = new Dictionary<int, List<TalentCfg>>();
			talentNumMapItems = new Dictionary<int, List<TalentCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(talentTypeMapItems, item.TalentType, item);
				AddItem(talentNumMapItems, item.TalentNum, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<TalentCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TalentCfg>();
			talentTypeMapItems = new Dictionary<int, List<TalentCfg>>();
			talentNumMapItems = new Dictionary<int, List<TalentCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(talentTypeMapItems, item.TalentType, item);
				AddItem(talentNumMapItems, item.TalentNum, item);
			}

			loaded = true;
		}

		public TalentCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<TalentCfg> GetDataByTalentType(int talentType)
		{
			Load();

			if(!talentTypeMapItems.TryGetValue(talentType, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<TalentCfg> GetDataByTalentNum(int talentNum)
		{
			Load();

			if(!talentNumMapItems.TryGetValue(talentNum, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}