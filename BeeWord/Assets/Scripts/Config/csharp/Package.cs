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
	public class PackageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "payName")]
		public string PayName { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rule")]
		public int Rule { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "ruleLevel")]
		public int RuleLevel { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "trigger")]
		public int Trigger { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "triggerValue")]
		public List<int> TriggerValue { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "popDaily")]
		public int PopDaily { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "condition")]
		public List<int> Condition { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "show")]
		public List<int> Show { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "optionalReward")]
		public List<List<Reward>> OptionalReward { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "rechargeId")]
		public int RechargeId { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "diamondCost")]
		public int DiamondCost { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "value")]
		public string Value { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "picture")]
		public int Picture { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "num")]
		public int Num { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "buyLimitType")]
		public int BuyLimitType { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "buyLimit")]
		public int BuyLimit { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "adRefresh")]
		public int AdRefresh { get; private set; }

		[Key(19)]
		[JsonProperty(PropertyName = "duration")]
		public int Duration { get; private set; }

		[Key(20)]
		[JsonProperty(PropertyName = "activityId")]
		public int ActivityId { get; private set; }

		public PackageCfg()
		{
		}

		[SerializationConstructor]
		public PackageCfg(int Id, string PayName, int Rule, int RuleLevel, int Trigger, List<int> TriggerValue, int PopDaily, List<int> Condition, List<int> Show, List<Reward> Reward, List<List<Reward>> OptionalReward, int RechargeId, int DiamondCost, string Value, int Picture, int Num, int BuyLimitType, int BuyLimit, int AdRefresh, int Duration, int ActivityId)
		{
			this.Id = Id;
			this.PayName = PayName;
			this.Rule = Rule;
			this.RuleLevel = RuleLevel;
			this.Trigger = Trigger;
			this.TriggerValue = TriggerValue;
			this.PopDaily = PopDaily;
			this.Condition = Condition;
			this.Show = Show;
			this.Reward = Reward;
			this.OptionalReward = OptionalReward;
			this.RechargeId = RechargeId;
			this.DiamondCost = DiamondCost;
			this.Value = Value;
			this.Picture = Picture;
			this.Num = Num;
			this.BuyLimitType = BuyLimitType;
			this.BuyLimit = BuyLimit;
			this.AdRefresh = AdRefresh;
			this.Duration = Duration;
			this.ActivityId = ActivityId;
		}
	}
	public partial class PackageCfgCollection : CfgCollectionBase<PackageCfg>
	{
		private const string dataPath = "Package";
		private Dictionary<int, PackageCfg> idMapItems;
		private Dictionary<int, List<PackageCfg>> ruleMapItems;
		private Dictionary<int, List<PackageCfg>> rechargeIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PackageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PackageCfg>();
			ruleMapItems = new Dictionary<int, List<PackageCfg>>();
			rechargeIdMapItems = new Dictionary<int, List<PackageCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(ruleMapItems, item.Rule, item);
				AddItem(rechargeIdMapItems, item.RechargeId, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<PackageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PackageCfg>();
			ruleMapItems = new Dictionary<int, List<PackageCfg>>();
			rechargeIdMapItems = new Dictionary<int, List<PackageCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(ruleMapItems, item.Rule, item);
				AddItem(rechargeIdMapItems, item.RechargeId, item);
			}

			loaded = true;
		}

		public PackageCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<PackageCfg> GetDataByRule(int rule)
		{
			Load();

			if(!ruleMapItems.TryGetValue(rule, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<PackageCfg> GetDataByRechargeId(int rechargeId)
		{
			Load();

			if(!rechargeIdMapItems.TryGetValue(rechargeId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}