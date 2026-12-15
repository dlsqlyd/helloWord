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
	public class CellBattleMonsterCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "wave")]
		public int Wave { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "isBoss")]
		public int IsBoss { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "waveTime")]
		public int WaveTime { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "coordinate")]
		public List<int> Coordinate { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "reLocation")]
		public int ReLocation { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "battleGift")]
		public int BattleGift { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "intervalTime")]
		public int IntervalTime { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "monsterId")]
		public List<int> MonsterId { get; private set; }

		public CellBattleMonsterCfg()
		{
		}

		[SerializationConstructor]
		public CellBattleMonsterCfg(int Id, int Wave, int IsBoss, int WaveTime, List<int> Coordinate, int ReLocation, int BattleGift, int IntervalTime, List<int> MonsterId)
		{
			this.Id = Id;
			this.Wave = Wave;
			this.IsBoss = IsBoss;
			this.WaveTime = WaveTime;
			this.Coordinate = Coordinate;
			this.ReLocation = ReLocation;
			this.BattleGift = BattleGift;
			this.IntervalTime = IntervalTime;
			this.MonsterId = MonsterId;
		}
	}
	public partial class CellBattleMonsterCfgCollection : CfgCollectionBase<CellBattleMonsterCfg>
	{
		private const string dataPath = "CellBattleMonster";
		private Dictionary<int, CellBattleMonsterCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<CellBattleMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, CellBattleMonsterCfg>();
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

			var config = await DataTableManager.LoadTableAsync<CellBattleMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, CellBattleMonsterCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public CellBattleMonsterCfg GetDataById(int id)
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