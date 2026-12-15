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
	public class MainWaveRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "chapter")]
		public int Chapter { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "level")]
		public int Level { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "repReward")]
		public List<Reward> RepReward { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "repReward1")]
		public List<Reward> RepReward1 { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "specialItem1")]
		public List<Reward> SpecialItem1 { get; private set; }

		public MainWaveRewardCfg()
		{
		}

		[SerializationConstructor]
		public MainWaveRewardCfg(int Id, int Chapter, int Level, List<Reward> RepReward, List<Reward> RepReward1, List<Reward> SpecialItem1)
		{
			this.Id = Id;
			this.Chapter = Chapter;
			this.Level = Level;
			this.RepReward = RepReward;
			this.RepReward1 = RepReward1;
			this.SpecialItem1 = SpecialItem1;
		}
	}
	public partial class MainWaveRewardCfgCollection : CfgCollectionBase<MainWaveRewardCfg>
	{
		private const string dataPath = "MainWaveReward";
		private Dictionary<int, MainWaveRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<MainWaveRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MainWaveRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<MainWaveRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MainWaveRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public MainWaveRewardCfg GetDataById(int id)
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