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
	public class RuinBossCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "sequence")]
		public int Sequence { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "nextBoss")]
		public int NextBoss { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "playerlevel")]
		public int Playerlevel { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "cost")]
		public int Cost { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "monster")]
		public List<List<int>> Monster { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "ProbabilityReward")]
		public List<List<int>> ProbabilityReward { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "ProbabilityRewardLimit")]
		public int ProbabilityRewardLimit { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "helpReward")]
		public List<Reward> HelpReward { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "nameRuinBossChapter")]
		public string NameRuinBossChapter { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "battleMap")]
		public string BattleMap { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "Monsterbg")]
		public string Monsterbg { get; private set; }

		public RuinBossCfg()
		{
		}

		[SerializationConstructor]
		public RuinBossCfg(int Id, int Type, int Sequence, int NextBoss, int Playerlevel, int Cost, List<List<int>> Monster, List<Reward> Reward, List<List<int>> ProbabilityReward, int ProbabilityRewardLimit, List<Reward> HelpReward, string NameRuinBossChapter, string BattleMap, string Monsterbg)
		{
			this.Id = Id;
			this.Type = Type;
			this.Sequence = Sequence;
			this.NextBoss = NextBoss;
			this.Playerlevel = Playerlevel;
			this.Cost = Cost;
			this.Monster = Monster;
			this.Reward = Reward;
			this.ProbabilityReward = ProbabilityReward;
			this.ProbabilityRewardLimit = ProbabilityRewardLimit;
			this.HelpReward = HelpReward;
			this.NameRuinBossChapter = NameRuinBossChapter;
			this.BattleMap = BattleMap;
			this.Monsterbg = Monsterbg;
		}
	}
	public partial class RuinBossCfgCollection : CfgCollectionBase<RuinBossCfg>
	{
		private const string dataPath = "RuinBoss";
		private Dictionary<int, RuinBossCfg> idMapItems;
		private Dictionary<int, List<RuinBossCfg>> typeMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<RuinBossCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, RuinBossCfg>();
			typeMapItems = new Dictionary<int, List<RuinBossCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<RuinBossCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, RuinBossCfg>();
			typeMapItems = new Dictionary<int, List<RuinBossCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
			}

			loaded = true;
		}

		public RuinBossCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<RuinBossCfg> GetDataByType(int type)
		{
			Load();

			if(!typeMapItems.TryGetValue(type, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}