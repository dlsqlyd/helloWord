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
	public class DungeonCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "chapter")]
		public int Chapter { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "stage")]
		public int Stage { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "mainTask")]
		public int MainTask { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "playerlevel")]
		public int Playerlevel { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "power")]
		public int Power { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "freeTimes")]
		public int FreeTimes { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "cost")]
		public int Cost { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "monster")]
		public List<List<int>> Monster { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "nameDungeonChapter")]
		public string NameDungeonChapter { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "battleMap")]
		public string BattleMap { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "Monsterbg")]
		public string Monsterbg { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "nameDungeonStage")]
		public string NameDungeonStage { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "picDungeonStage")]
		public string PicDungeonStage { get; private set; }

		public DungeonCfg()
		{
		}

		[SerializationConstructor]
		public DungeonCfg(int Id, int Chapter, int Stage, int MainTask, int Playerlevel, int Power, int FreeTimes, int Cost, List<List<int>> Monster, string NameDungeonChapter, string BattleMap, string Monsterbg, string NameDungeonStage, string PicDungeonStage)
		{
			this.Id = Id;
			this.Chapter = Chapter;
			this.Stage = Stage;
			this.MainTask = MainTask;
			this.Playerlevel = Playerlevel;
			this.Power = Power;
			this.FreeTimes = FreeTimes;
			this.Cost = Cost;
			this.Monster = Monster;
			this.NameDungeonChapter = NameDungeonChapter;
			this.BattleMap = BattleMap;
			this.Monsterbg = Monsterbg;
			this.NameDungeonStage = NameDungeonStage;
			this.PicDungeonStage = PicDungeonStage;
		}
	}
	public partial class DungeonCfgCollection : CfgCollectionBase<DungeonCfg>
	{
		private const string dataPath = "Dungeon";
		private Dictionary<int, DungeonCfg> idMapItems;
		private Dictionary<int, List<DungeonCfg>> chapterMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<DungeonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DungeonCfg>();
			chapterMapItems = new Dictionary<int, List<DungeonCfg>>();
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

			var config = await DataTableManager.LoadTableAsync<DungeonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DungeonCfg>();
			chapterMapItems = new Dictionary<int, List<DungeonCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(chapterMapItems, item.Chapter, item);
			}

			loaded = true;
		}

		public DungeonCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<DungeonCfg> GetDataByChapter(int chapter)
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