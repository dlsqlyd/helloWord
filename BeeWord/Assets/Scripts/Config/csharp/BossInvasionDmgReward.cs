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
	public class BossInvasionDmgRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "num")]
		public List<long> Num { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "chestNum")]
		public int ChestNum { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public BossInvasionDmgRewardCfg()
		{
		}

		[SerializationConstructor]
		public BossInvasionDmgRewardCfg(int Id, List<long> Num, int ChestNum, List<Reward> Reward)
		{
			this.Id = Id;
			this.Num = Num;
			this.ChestNum = ChestNum;
			this.Reward = Reward;
		}
	}
	public partial class BossInvasionDmgRewardCfgCollection : CfgCollectionBase<BossInvasionDmgRewardCfg>
	{
		private const string dataPath = "BossInvasionDmgReward";
		private Dictionary<int, BossInvasionDmgRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BossInvasionDmgRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BossInvasionDmgRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BossInvasionDmgRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BossInvasionDmgRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BossInvasionDmgRewardCfg GetDataById(int id)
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