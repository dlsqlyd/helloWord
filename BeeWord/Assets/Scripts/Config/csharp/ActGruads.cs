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
	public class ActGruadsCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "monsterId")]
		public List<int> MonsterId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "bossName")]
		public string BossName { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "bossLevelShow")]
		public int BossLevelShow { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "bossShow")]
		public List<int> BossShow { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "atkReward")]
		public List<Reward> AtkReward { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "vipReward")]
		public List<Reward> VipReward { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "processReward")]
		public List<Reward> ProcessReward { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "playerLevel")]
		public int PlayerLevel { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "bossBlood")]
		public int BossBlood { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "bossFlyShow")]
		public int BossFlyShow { get; private set; }

		public ActGruadsCfg()
		{
		}

		[SerializationConstructor]
		public ActGruadsCfg(int Id, List<int> MonsterId, string BossName, int BossLevelShow, List<int> BossShow, List<Reward> AtkReward, List<Reward> VipReward, List<Reward> ProcessReward, int PlayerLevel, int BossBlood, int BossFlyShow)
		{
			this.Id = Id;
			this.MonsterId = MonsterId;
			this.BossName = BossName;
			this.BossLevelShow = BossLevelShow;
			this.BossShow = BossShow;
			this.AtkReward = AtkReward;
			this.VipReward = VipReward;
			this.ProcessReward = ProcessReward;
			this.PlayerLevel = PlayerLevel;
			this.BossBlood = BossBlood;
			this.BossFlyShow = BossFlyShow;
		}
	}
	public partial class ActGruadsCfgCollection : CfgCollectionBase<ActGruadsCfg>
	{
		private const string dataPath = "ActGruads";
		private Dictionary<int, ActGruadsCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActGruadsCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActGruadsCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActGruadsCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActGruadsCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActGruadsCfg GetDataById(int id)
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