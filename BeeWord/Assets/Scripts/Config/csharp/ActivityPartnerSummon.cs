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
	public class ActivityPartnerSummonCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "times")]
		public int Times { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rewards")]
		public List<Reward> Rewards { get; private set; }

		public ActivityPartnerSummonCfg()
		{
		}

		[SerializationConstructor]
		public ActivityPartnerSummonCfg(int Id, int Times, List<Reward> Rewards)
		{
			this.Id = Id;
			this.Times = Times;
			this.Rewards = Rewards;
		}
	}
	public partial class ActivityPartnerSummonCfgCollection : CfgCollectionBase<ActivityPartnerSummonCfg>
	{
		private const string dataPath = "ActivityPartnerSummon";
		private Dictionary<int, ActivityPartnerSummonCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityPartnerSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityPartnerSummonCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityPartnerSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityPartnerSummonCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityPartnerSummonCfg GetDataById(int id)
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