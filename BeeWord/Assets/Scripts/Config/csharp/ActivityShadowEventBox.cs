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
	public class ActivityShadowEventBoxCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "item")]
		public int Item { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public ActivityShadowEventBoxCfg()
		{
		}

		[SerializationConstructor]
		public ActivityShadowEventBoxCfg(int Id, int Item, List<Reward> Reward)
		{
			this.Id = Id;
			this.Item = Item;
			this.Reward = Reward;
		}
	}
	public partial class ActivityShadowEventBoxCfgCollection : CfgCollectionBase<ActivityShadowEventBoxCfg>
	{
		private const string dataPath = "ActivityShadowEventBox";
		private Dictionary<int, ActivityShadowEventBoxCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityShadowEventBoxCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventBoxCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityShadowEventBoxCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventBoxCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityShadowEventBoxCfg GetDataById(int id)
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