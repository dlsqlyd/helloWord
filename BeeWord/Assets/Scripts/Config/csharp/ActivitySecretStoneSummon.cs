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
	public class ActivitySecretStoneSummonCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "FdRewards")]
		public List<List<Reward>> FdRewards { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "OlRewards")]
		public List<List<Reward>> OlRewards { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "RewardWg")]
		public List<int> RewardWg { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "GuaranteedNum")]
		public int GuaranteedNum { get; private set; }

		public ActivitySecretStoneSummonCfg()
		{
		}

		[SerializationConstructor]
		public ActivitySecretStoneSummonCfg(int Id, List<List<Reward>> FdRewards, List<List<Reward>> OlRewards, List<int> RewardWg, int GuaranteedNum)
		{
			this.Id = Id;
			this.FdRewards = FdRewards;
			this.OlRewards = OlRewards;
			this.RewardWg = RewardWg;
			this.GuaranteedNum = GuaranteedNum;
		}
	}
	public partial class ActivitySecretStoneSummonCfgCollection : CfgCollectionBase<ActivitySecretStoneSummonCfg>
	{
		private const string dataPath = "ActivitySecretStoneSummon";
		private Dictionary<int, ActivitySecretStoneSummonCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivitySecretStoneSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivitySecretStoneSummonCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivitySecretStoneSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivitySecretStoneSummonCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivitySecretStoneSummonCfg GetDataById(int id)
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