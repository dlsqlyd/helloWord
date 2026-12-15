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
	public class BossInvasionMonsterCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "monsterId")]
		public int MonsterId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "hpB")]
		public long HpB { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "adB")]
		public long AdB { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "drB")]
		public long DrB { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "spdBasic")]
		public int SpdBasic { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "comboBasic")]
		public int ComboBasic { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "counterattackBasic")]
		public int CounterattackBasic { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "vertigoBasic")]
		public int VertigoBasic { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "dodgeBasic")]
		public int DodgeBasic { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "adCritBasic")]
		public int AdCritBasic { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "lifeStealBasic")]
		public int LifeStealBasic { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "blockBasic")]
		public int BlockBasic { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "pierceBasic")]
		public int PierceBasic { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "critDmgBasic")]
		public int CritDmgBasic { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "brkLBasic")]
		public int BrkLBasic { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "brkLAntiBasic")]
		public int BrkLAntiBasic { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "lifeStealResBasic")]
		public int LifeStealResBasic { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "comboResBasic")]
		public int ComboResBasic { get; private set; }

		[Key(19)]
		[JsonProperty(PropertyName = "counterattackResBasic")]
		public int CounterattackResBasic { get; private set; }

		[Key(20)]
		[JsonProperty(PropertyName = "vertigoResBasic")]
		public int VertigoResBasic { get; private set; }

		[Key(21)]
		[JsonProperty(PropertyName = "dodgeResBasic")]
		public int DodgeResBasic { get; private set; }

		[Key(22)]
		[JsonProperty(PropertyName = "adCritResistBasic")]
		public int AdCritResistBasic { get; private set; }

		[Key(23)]
		[JsonProperty(PropertyName = "critDmgAntiBasic")]
		public int CritDmgAntiBasic { get; private set; }

		[Key(24)]
		[JsonProperty(PropertyName = "adDmgPerBasic")]
		public int AdDmgPerBasic { get; private set; }

		[Key(25)]
		[JsonProperty(PropertyName = "adDmgResistBasic")]
		public int AdDmgResistBasic { get; private set; }

		public BossInvasionMonsterCfg()
		{
		}

		[SerializationConstructor]
		public BossInvasionMonsterCfg(int Id, int MonsterId, long HpB, long AdB, long DrB, int SpdBasic, int ComboBasic, int CounterattackBasic, int VertigoBasic, int DodgeBasic, int AdCritBasic, int LifeStealBasic, int BlockBasic, int PierceBasic, int CritDmgBasic, int BrkLBasic, int BrkLAntiBasic, int LifeStealResBasic, int ComboResBasic, int CounterattackResBasic, int VertigoResBasic, int DodgeResBasic, int AdCritResistBasic, int CritDmgAntiBasic, int AdDmgPerBasic, int AdDmgResistBasic)
		{
			this.Id = Id;
			this.MonsterId = MonsterId;
			this.HpB = HpB;
			this.AdB = AdB;
			this.DrB = DrB;
			this.SpdBasic = SpdBasic;
			this.ComboBasic = ComboBasic;
			this.CounterattackBasic = CounterattackBasic;
			this.VertigoBasic = VertigoBasic;
			this.DodgeBasic = DodgeBasic;
			this.AdCritBasic = AdCritBasic;
			this.LifeStealBasic = LifeStealBasic;
			this.BlockBasic = BlockBasic;
			this.PierceBasic = PierceBasic;
			this.CritDmgBasic = CritDmgBasic;
			this.BrkLBasic = BrkLBasic;
			this.BrkLAntiBasic = BrkLAntiBasic;
			this.LifeStealResBasic = LifeStealResBasic;
			this.ComboResBasic = ComboResBasic;
			this.CounterattackResBasic = CounterattackResBasic;
			this.VertigoResBasic = VertigoResBasic;
			this.DodgeResBasic = DodgeResBasic;
			this.AdCritResistBasic = AdCritResistBasic;
			this.CritDmgAntiBasic = CritDmgAntiBasic;
			this.AdDmgPerBasic = AdDmgPerBasic;
			this.AdDmgResistBasic = AdDmgResistBasic;
		}
	}
	public partial class BossInvasionMonsterCfgCollection : CfgCollectionBase<BossInvasionMonsterCfg>
	{
		private const string dataPath = "BossInvasionMonster";
		private Dictionary<int, BossInvasionMonsterCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BossInvasionMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BossInvasionMonsterCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BossInvasionMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BossInvasionMonsterCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BossInvasionMonsterCfg GetDataById(int id)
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