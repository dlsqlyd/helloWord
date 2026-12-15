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
	public class TowerFloorCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "chapter")]
		public int Chapter { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "floor")]
		public int Floor { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "lastFloor")]
		public int LastFloor { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "lastFloorFinal")]
		public int LastFloorFinal { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "stageType")]
		public int StageType { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "team")]
		public List<List<int>> Team { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "type")]
		public List<int> Type { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "cd")]
		public List<int> Cd { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "time")]
		public int Time { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "bossBlood")]
		public int BossBlood { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "skillChoose")]
		public int SkillChoose { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "skillReward")]
		public List<List<int>> SkillReward { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "skillRefreshTimes")]
		public int SkillRefreshTimes { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "rewardSweep")]
		public List<Reward> RewardSweep { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "rewardFirst")]
		public List<Reward> RewardFirst { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "map")]
		public string Map { get; private set; }

		public TowerFloorCfg()
		{
		}

		[SerializationConstructor]
		public TowerFloorCfg(int Id, int Chapter, int Floor, int LastFloor, int LastFloorFinal, int StageType, List<List<int>> Team, List<int> Type, List<int> Cd, int Time, int BossBlood, int SkillChoose, List<List<int>> SkillReward, int SkillRefreshTimes, List<Reward> Reward, List<Reward> RewardSweep, List<Reward> RewardFirst, string Map)
		{
			this.Id = Id;
			this.Chapter = Chapter;
			this.Floor = Floor;
			this.LastFloor = LastFloor;
			this.LastFloorFinal = LastFloorFinal;
			this.StageType = StageType;
			this.Team = Team;
			this.Type = Type;
			this.Cd = Cd;
			this.Time = Time;
			this.BossBlood = BossBlood;
			this.SkillChoose = SkillChoose;
			this.SkillReward = SkillReward;
			this.SkillRefreshTimes = SkillRefreshTimes;
			this.Reward = Reward;
			this.RewardSweep = RewardSweep;
			this.RewardFirst = RewardFirst;
			this.Map = Map;
		}
	}
	public partial class TowerFloorCfgCollection : CfgCollectionBase<TowerFloorCfg>
	{
		private const string dataPath = "TowerFloor";
		private Dictionary<int, TowerFloorCfg> idMapItems;
		private Dictionary<int, List<TowerFloorCfg>> chapterMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TowerFloorCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TowerFloorCfg>();
			chapterMapItems = new Dictionary<int, List<TowerFloorCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(chapterMapItems, item.Chapter, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<TowerFloorCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TowerFloorCfg>();
			chapterMapItems = new Dictionary<int, List<TowerFloorCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(chapterMapItems, item.Chapter, item);
			}

			loaded = true;
		}

		public TowerFloorCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<TowerFloorCfg> GetDataByChapter(int chapter)
		{
			Load();

			if(!chapterMapItems.TryGetValue(chapter, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}