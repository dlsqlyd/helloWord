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
	public class ActivitySuperRebateCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public ActivitySuperRebateCfg()
		{
		}

		[SerializationConstructor]
		public ActivitySuperRebateCfg(int Id, List<Reward> Reward)
		{
			this.Id = Id;
			this.Reward = Reward;
		}
	}
	public partial class ActivitySuperRebateCfgCollection : CfgCollectionBase<ActivitySuperRebateCfg>
	{
		private const string dataPath = "ActivitySuperRebate";
		private Dictionary<int, ActivitySuperRebateCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivitySuperRebateCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivitySuperRebateCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivitySuperRebateCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivitySuperRebateCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivitySuperRebateCfg GetDataById(int id)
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