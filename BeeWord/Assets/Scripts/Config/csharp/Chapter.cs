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
	public class ChapterCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "chapter")]
		public int Chapter { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "chapterNext")]
		public int ChapterNext { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "lastLevel")]
		public int LastLevel { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "nameChapter")]
		public string NameChapter { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "level")]
		public int Level { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "team")]
		public List<List<int>> Team { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "teamtype")]
		public List<int> Teamtype { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "bossReward")]
		public List<Reward> BossReward { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "bossBlood")]
		public int BossBlood { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "battleMap")]
		public string BattleMap { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "Monsterbg")]
		public string Monsterbg { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "monsterRewardLimit")]
		public List<List<int>> MonsterRewardLimit { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "RewardUnlock")]
		public List<int> RewardUnlock { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "exp")]
		public int Exp { get; private set; }

		public ChapterCfg()
		{
		}

		[SerializationConstructor]
		public ChapterCfg(int Id, int Chapter, int ChapterNext, int LastLevel, string NameChapter, int Level, List<List<int>> Team, List<int> Teamtype, List<Reward> BossReward, int BossBlood, string BattleMap, string Monsterbg, List<List<int>> MonsterRewardLimit, List<int> RewardUnlock, int Exp)
		{
			this.Id = Id;
			this.Chapter = Chapter;
			this.ChapterNext = ChapterNext;
			this.LastLevel = LastLevel;
			this.NameChapter = NameChapter;
			this.Level = Level;
			this.Team = Team;
			this.Teamtype = Teamtype;
			this.BossReward = BossReward;
			this.BossBlood = BossBlood;
			this.BattleMap = BattleMap;
			this.Monsterbg = Monsterbg;
			this.MonsterRewardLimit = MonsterRewardLimit;
			this.RewardUnlock = RewardUnlock;
			this.Exp = Exp;
		}
	}
	public partial class ChapterCfgCollection : CfgCollectionBase<ChapterCfg>
	{
		private const string dataPath = "Chapter";
		private Dictionary<int, ChapterCfg> idMapItems;
		private Dictionary<int, List<ChapterCfg>> chapterMapItems;
		private Dictionary<int, List<ChapterCfg>> chapterNextMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ChapterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChapterCfg>();
			chapterMapItems = new Dictionary<int, List<ChapterCfg>>();
			chapterNextMapItems = new Dictionary<int, List<ChapterCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(chapterMapItems, item.Chapter, item);
				AddItem(chapterNextMapItems, item.ChapterNext, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<ChapterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChapterCfg>();
			chapterMapItems = new Dictionary<int, List<ChapterCfg>>();
			chapterNextMapItems = new Dictionary<int, List<ChapterCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(chapterMapItems, item.Chapter, item);
				AddItem(chapterNextMapItems, item.ChapterNext, item);
			}

			loaded = true;
		}

		public ChapterCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<ChapterCfg> GetDataByChapter(int chapter)
		{
			Load();

			if(!chapterMapItems.TryGetValue(chapter, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<ChapterCfg> GetDataByChapterNext(int chapterNext)
		{
			Load();

			if(!chapterNextMapItems.TryGetValue(chapterNext, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}