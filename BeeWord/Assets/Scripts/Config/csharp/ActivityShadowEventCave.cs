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
	public class ActivityShadowEventCaveCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "dif")]
		public int Dif { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "caveDinoRandom")]
		public List<List<int>> CaveDinoRandom { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "weight")]
		public int Weight { get; private set; }

		public ActivityShadowEventCaveCfg()
		{
		}

		[SerializationConstructor]
		public ActivityShadowEventCaveCfg(int Id, int Dif, List<Reward> Reward, List<List<int>> CaveDinoRandom, int Weight)
		{
			this.Id = Id;
			this.Dif = Dif;
			this.Reward = Reward;
			this.CaveDinoRandom = CaveDinoRandom;
			this.Weight = Weight;
		}
	}
	public partial class ActivityShadowEventCaveCfgCollection : CfgCollectionBase<ActivityShadowEventCaveCfg>
	{
		private const string dataPath = "ActivityShadowEventCave";
		private Dictionary<int, ActivityShadowEventCaveCfg> idMapItems;
		private Dictionary<int, List<ActivityShadowEventCaveCfg>> difMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityShadowEventCaveCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventCaveCfg>();
			difMapItems = new Dictionary<int, List<ActivityShadowEventCaveCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(difMapItems, item.Dif, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<ActivityShadowEventCaveCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowEventCaveCfg>();
			difMapItems = new Dictionary<int, List<ActivityShadowEventCaveCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(difMapItems, item.Dif, item);
			}

			loaded = true;
		}

		public ActivityShadowEventCaveCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<ActivityShadowEventCaveCfg> GetDataByDif(int dif)
		{
			Load();

			if(!difMapItems.TryGetValue(dif, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}