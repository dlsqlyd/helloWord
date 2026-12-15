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
	public class ActivityCastleFightRankCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "num")]
		public List<int> Num { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public ActivityCastleFightRankCfg()
		{
		}

		[SerializationConstructor]
		public ActivityCastleFightRankCfg(int Id, List<int> Num, List<Reward> Reward)
		{
			this.Id = Id;
			this.Num = Num;
			this.Reward = Reward;
		}
	}
	public partial class ActivityCastleFightRankCfgCollection : CfgCollectionBase<ActivityCastleFightRankCfg>
	{
		private const string dataPath = "ActivityCastleFightRank";
		private Dictionary<int, ActivityCastleFightRankCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityCastleFightRankCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityCastleFightRankCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityCastleFightRankCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityCastleFightRankCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityCastleFightRankCfg GetDataById(int id)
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