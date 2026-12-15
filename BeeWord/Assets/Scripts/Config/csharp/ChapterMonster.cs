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
	public class ChapterMonsterCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "wave")]
		public int Wave { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "monsterId")]
		public List<int> MonsterId { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "equipReward")]
		public List<int> EquipReward { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "reward")]
		public List<List<Reward>> Reward { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "randReward")]
		public List<List<RandomRewardPer>> RandReward { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "taskReward")]
		public List<RandomRewardPer> TaskReward { get; private set; }

		public ChapterMonsterCfg()
		{
		}

		[SerializationConstructor]
		public ChapterMonsterCfg(int Id, int Wave, List<int> MonsterId, List<int> EquipReward, List<List<Reward>> Reward, List<List<RandomRewardPer>> RandReward, List<RandomRewardPer> TaskReward)
		{
			this.Id = Id;
			this.Wave = Wave;
			this.MonsterId = MonsterId;
			this.EquipReward = EquipReward;
			this.Reward = Reward;
			this.RandReward = RandReward;
			this.TaskReward = TaskReward;
		}
	}
	public partial class ChapterMonsterCfgCollection : CfgCollectionBase<ChapterMonsterCfg>
	{
		private const string dataPath = "ChapterMonster";
		private Dictionary<int, ChapterMonsterCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ChapterMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChapterMonsterCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ChapterMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChapterMonsterCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ChapterMonsterCfg GetDataById(int id)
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