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
	public class ActivityLuckyEggCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "weight")]
		public List<int> Weight { get; private set; }

		public ActivityLuckyEggCfg()
		{
		}

		[SerializationConstructor]
		public ActivityLuckyEggCfg(int Id, List<Reward> Reward, List<int> Weight)
		{
			this.Id = Id;
			this.Reward = Reward;
			this.Weight = Weight;
		}
	}
	public partial class ActivityLuckyEggCfgCollection : CfgCollectionBase<ActivityLuckyEggCfg>
	{
		private const string dataPath = "ActivityLuckyEgg";
		private Dictionary<int, ActivityLuckyEggCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityLuckyEggCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityLuckyEggCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityLuckyEggCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityLuckyEggCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityLuckyEggCfg GetDataById(int id)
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