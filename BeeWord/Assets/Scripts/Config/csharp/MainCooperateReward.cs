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
	public class MainCooperateRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "waveReward")]
		public List<Reward> WaveReward { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "randomReward1")]
		public List<RandomReward> RandomReward1 { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "randomReward2")]
		public List<RandomReward> RandomReward2 { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "helpReward")]
		public List<Reward> HelpReward { get; private set; }

		public MainCooperateRewardCfg()
		{
		}

		[SerializationConstructor]
		public MainCooperateRewardCfg(int Id, List<Reward> WaveReward, List<RandomReward> RandomReward1, List<RandomReward> RandomReward2, List<Reward> HelpReward)
		{
			this.Id = Id;
			this.WaveReward = WaveReward;
			this.RandomReward1 = RandomReward1;
			this.RandomReward2 = RandomReward2;
			this.HelpReward = HelpReward;
		}
	}
	public partial class MainCooperateRewardCfgCollection : CfgCollectionBase<MainCooperateRewardCfg>
	{
		private const string dataPath = "MainCooperateReward";
		private Dictionary<int, MainCooperateRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<MainCooperateRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MainCooperateRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<MainCooperateRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MainCooperateRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public MainCooperateRewardCfg GetDataById(int id)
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