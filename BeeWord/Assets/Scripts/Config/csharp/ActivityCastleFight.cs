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
	public class ActivityCastleFightCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "numLimit")]
		public int NumLimit { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "pointIncome")]
		public int PointIncome { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "winReward")]
		public List<Reward> WinReward { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "loseReward")]
		public List<Reward> LoseReward { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "guardReward")]
		public List<Reward> GuardReward { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "guardLoseReward")]
		public List<Reward> GuardLoseReward { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "castleName")]
		public string CastleName { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "monsterId")]
		public List<int> MonsterId { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "bossName")]
		public string BossName { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "bossLevelShow")]
		public int BossLevelShow { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "bossShow")]
		public List<int> BossShow { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "bossBlood")]
		public int BossBlood { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "bossFlyShow")]
		public int BossFlyShow { get; private set; }

		public ActivityCastleFightCfg()
		{
		}

		[SerializationConstructor]
		public ActivityCastleFightCfg(int Id, int NumLimit, int PointIncome, List<Reward> WinReward, List<Reward> LoseReward, List<Reward> GuardReward, List<Reward> GuardLoseReward, string CastleName, List<int> MonsterId, string BossName, int BossLevelShow, List<int> BossShow, int BossBlood, int BossFlyShow)
		{
			this.Id = Id;
			this.NumLimit = NumLimit;
			this.PointIncome = PointIncome;
			this.WinReward = WinReward;
			this.LoseReward = LoseReward;
			this.GuardReward = GuardReward;
			this.GuardLoseReward = GuardLoseReward;
			this.CastleName = CastleName;
			this.MonsterId = MonsterId;
			this.BossName = BossName;
			this.BossLevelShow = BossLevelShow;
			this.BossShow = BossShow;
			this.BossBlood = BossBlood;
			this.BossFlyShow = BossFlyShow;
		}
	}
	public partial class ActivityCastleFightCfgCollection : CfgCollectionBase<ActivityCastleFightCfg>
	{
		private const string dataPath = "ActivityCastleFight";
		private Dictionary<int, ActivityCastleFightCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityCastleFightCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityCastleFightCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityCastleFightCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityCastleFightCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityCastleFightCfg GetDataById(int id)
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