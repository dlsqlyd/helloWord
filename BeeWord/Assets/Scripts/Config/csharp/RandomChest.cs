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
	public class RandomChestCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "dinoSoulReward")]
		public List<List<int>> DinoSoulReward { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "randomReward")]
		public List<RandomReward> RandomReward { get; private set; }

		public RandomChestCfg()
		{
		}

		[SerializationConstructor]
		public RandomChestCfg(int Id, int Type, List<Reward> Reward, List<List<int>> DinoSoulReward, List<RandomReward> RandomReward)
		{
			this.Id = Id;
			this.Type = Type;
			this.Reward = Reward;
			this.DinoSoulReward = DinoSoulReward;
			this.RandomReward = RandomReward;
		}
	}
	public partial class RandomChestCfgCollection : CfgCollectionBase<RandomChestCfg>
	{
		private const string dataPath = "RandomChest";
		private Dictionary<int, RandomChestCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<RandomChestCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, RandomChestCfg>();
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

			var config = await DataTableManager.LoadTableAsync<RandomChestCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, RandomChestCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public RandomChestCfg GetDataById(int id)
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