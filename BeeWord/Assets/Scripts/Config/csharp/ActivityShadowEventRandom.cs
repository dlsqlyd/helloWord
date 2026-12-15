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
	public class ActivityShadowEventRandomCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "eventPool")]
		public List<List<int>> EventPool { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "perRandom")]
		public List<List<int>> PerRandom { get; private set; }

		public ActivityShadowEventRandomCfg()
		{
		}

		[SerializationConstructor]
		public ActivityShadowEventRandomCfg(int Id, List<List<int>> EventPool, List<List<int>> PerRandom)
		{
			this.Id = Id;
			this.EventPool = EventPool;
			this.PerRandom = PerRandom;
		}
	}
	public partial class ActivityShadowEventRandomCfgCollection : CfgCollectionBase<ActivityShadowEventRandomCfg>
	{
		private const string dataPath = "ActivityShadowEventRandom";
		private Dictionary<int, ActivityShadowEventRandomCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityShadowEventRandomCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventRandomCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityShadowEventRandomCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventRandomCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityShadowEventRandomCfg GetDataById(int id)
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