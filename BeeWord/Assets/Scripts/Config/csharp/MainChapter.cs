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
	public class MainChapterCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "nextId")]
		public int NextId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "chapter")]
		public int Chapter { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "stage")]
		public int Stage { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "StagePower")]
		public int StagePower { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "matchStep")]
		public int MatchStep { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "lastLevel")]
		public int LastLevel { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "stageType")]
		public int StageType { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "time")]
		public int Time { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "waveType")]
		public List<int> WaveType { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "challengeConsume")]
		public int ChallengeConsume { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "monster")]
		public List<List<int>> Monster { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "monsterBornTime")]
		public List<List<int>> MonsterBornTime { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "achieveReward")]
		public List<Reward> AchieveReward { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "loseReward")]
		public List<Reward> LoseReward { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "dropShow")]
		public List<Reward> DropShow { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "chapterDescription")]
		public string ChapterDescription { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "map")]
		public string Map { get; private set; }

		[Key(19)]
		[JsonProperty(PropertyName = "monsterCoordinate")]
		public List<List<int>> MonsterCoordinate { get; private set; }

		[Key(20)]
		[JsonProperty(PropertyName = "drop1")]
		public List<Reward> Drop1 { get; private set; }

		[Key(21)]
		[JsonProperty(PropertyName = "dropEquip")]
		public List<Reward> DropEquip { get; private set; }

		[Key(22)]
		[JsonProperty(PropertyName = "chapterName")]
		public string ChapterName { get; private set; }

		[Key(23)]
		[JsonProperty(PropertyName = "dropItem")]
		public int DropItem { get; private set; }

		public MainChapterCfg()
		{
		}

		[SerializationConstructor]
		public MainChapterCfg(int Id, int NextId, int Chapter, int Stage, int StagePower, int MatchStep, int LastLevel, int StageType, int Time, List<int> WaveType, int ChallengeConsume, List<List<int>> Monster, List<List<int>> MonsterBornTime, List<Reward> AchieveReward, List<Reward> Reward, List<Reward> LoseReward, List<Reward> DropShow, string ChapterDescription, string Map, List<List<int>> MonsterCoordinate, List<Reward> Drop1, List<Reward> DropEquip, string ChapterName, int DropItem)
		{
			this.Id = Id;
			this.NextId = NextId;
			this.Chapter = Chapter;
			this.Stage = Stage;
			this.StagePower = StagePower;
			this.MatchStep = MatchStep;
			this.LastLevel = LastLevel;
			this.StageType = StageType;
			this.Time = Time;
			this.WaveType = WaveType;
			this.ChallengeConsume = ChallengeConsume;
			this.Monster = Monster;
			this.MonsterBornTime = MonsterBornTime;
			this.AchieveReward = AchieveReward;
			this.Reward = Reward;
			this.LoseReward = LoseReward;
			this.DropShow = DropShow;
			this.ChapterDescription = ChapterDescription;
			this.Map = Map;
			this.MonsterCoordinate = MonsterCoordinate;
			this.Drop1 = Drop1;
			this.DropEquip = DropEquip;
			this.ChapterName = ChapterName;
			this.DropItem = DropItem;
		}
	}
	public partial class MainChapterCfgCollection : CfgCollectionBase<MainChapterCfg>
	{
		private const string dataPath = "MainChapter";
		private Dictionary<int, MainChapterCfg> idMapItems;
		private Dictionary<int, List<MainChapterCfg>> nextIdMapItems;
		private Dictionary<int, List<MainChapterCfg>> chapterMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<MainChapterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MainChapterCfg>();
			nextIdMapItems = new Dictionary<int, List<MainChapterCfg>>();
			chapterMapItems = new Dictionary<int, List<MainChapterCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(nextIdMapItems, item.NextId, item);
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

			var config = await DataTableManager.LoadTableAsync<MainChapterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MainChapterCfg>();
			nextIdMapItems = new Dictionary<int, List<MainChapterCfg>>();
			chapterMapItems = new Dictionary<int, List<MainChapterCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(nextIdMapItems, item.NextId, item);
				AddItem(chapterMapItems, item.Chapter, item);
			}

			loaded = true;
		}

		public MainChapterCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<MainChapterCfg> GetDataByNextId(int nextId)
		{
			Load();

			if(!nextIdMapItems.TryGetValue(nextId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<MainChapterCfg> GetDataByChapter(int chapter)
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