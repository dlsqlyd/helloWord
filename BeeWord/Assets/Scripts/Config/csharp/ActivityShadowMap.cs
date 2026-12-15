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
	public class ActivityShadowMapCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "goTask")]
		public List<int> GoTask { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "exploreCost")]
		public int ExploreCost { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "DinoSoulLevel")]
		public int DinoSoulLevel { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "box1Reward")]
		public List<Reward> Box1Reward { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "box2Reward")]
		public List<Reward> Box2Reward { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "eventPreview")]
		public List<int> EventPreview { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "rewardPreview")]
		public List<List<Reward>> RewardPreview { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "rewardTips")]
		public List<Reward> RewardTips { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "map1")]
		public string Map1 { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "map2")]
		public string Map2 { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "map3")]
		public string Map3 { get; private set; }

		public ActivityShadowMapCfg()
		{
		}

		[SerializationConstructor]
		public ActivityShadowMapCfg(int Id, List<int> GoTask, int ExploreCost, int DinoSoulLevel, List<Reward> Box1Reward, List<Reward> Box2Reward, List<int> EventPreview, List<List<Reward>> RewardPreview, List<Reward> RewardTips, string Map1, string Map2, string Map3)
		{
			this.Id = Id;
			this.GoTask = GoTask;
			this.ExploreCost = ExploreCost;
			this.DinoSoulLevel = DinoSoulLevel;
			this.Box1Reward = Box1Reward;
			this.Box2Reward = Box2Reward;
			this.EventPreview = EventPreview;
			this.RewardPreview = RewardPreview;
			this.RewardTips = RewardTips;
			this.Map1 = Map1;
			this.Map2 = Map2;
			this.Map3 = Map3;
		}
	}
	public partial class ActivityShadowMapCfgCollection : CfgCollectionBase<ActivityShadowMapCfg>
	{
		private const string dataPath = "ActivityShadowMap";
		private Dictionary<int, ActivityShadowMapCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityShadowMapCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowMapCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityShadowMapCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityShadowMapCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityShadowMapCfg GetDataById(int id)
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