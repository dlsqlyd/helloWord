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
	public class MainCooperateCfg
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

		[Key(9)]
		[JsonProperty(PropertyName = "overTime")]
		public int OverTime { get; private set; }

		public MainCooperateCfg()
		{
		}

		[SerializationConstructor]
		public MainCooperateCfg(int Id, int Wave, int IsBoss, int WaveTime, List<int> Coordinate, int ReLocation, int BattleGift, int IntervalTime, List<int> MonsterId, int OverTime)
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
			this.OverTime = OverTime;
		}
	}
	public partial class MainCooperateCfgCollection : CfgCollectionBase<MainCooperateCfg>
	{
		private const string dataPath = "MainCooperate";
		private Dictionary<int, MainCooperateCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<MainCooperateCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MainCooperateCfg>();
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

			var config = await DataTableManager.LoadTableAsync<MainCooperateCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MainCooperateCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public MainCooperateCfg GetDataById(int id)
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