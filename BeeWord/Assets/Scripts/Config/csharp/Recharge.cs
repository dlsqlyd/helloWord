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
	public class RechargeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "payId")]
		public string PayId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "actType")]
		public int ActType { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "price")]
		public double Price { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "priceStr")]
		public string PriceStr { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "vouchersDollar")]
		public int VouchersDollar { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "point")]
		public int Point { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "priceCn")]
		public string PriceCn { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "priceCnStr")]
		public string PriceCnStr { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "diamonds")]
		public int Diamonds { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "value")]
		public string Value { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "dailyGems")]
		public List<Reward> DailyGems { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "days")]
		public int Days { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "eventName")]
		public string EventName { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "appsFlyerId")]
		public int AppsFlyerId { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "iOSReward")]
		public List<Reward> IOSReward { get; private set; }

		public RechargeCfg()
		{
		}

		[SerializationConstructor]
		public RechargeCfg(int Id, string PayId, string Name, int ActType, double Price, string PriceStr, int VouchersDollar, int Point, string PriceCn, string PriceCnStr, int Diamonds, string Value, string Icon, List<Reward> Reward, List<Reward> DailyGems, int Days, string EventName, int AppsFlyerId, List<Reward> IOSReward)
		{
			this.Id = Id;
			this.PayId = PayId;
			this.Name = Name;
			this.ActType = ActType;
			this.Price = Price;
			this.PriceStr = PriceStr;
			this.VouchersDollar = VouchersDollar;
			this.Point = Point;
			this.PriceCn = PriceCn;
			this.PriceCnStr = PriceCnStr;
			this.Diamonds = Diamonds;
			this.Value = Value;
			this.Icon = Icon;
			this.Reward = Reward;
			this.DailyGems = DailyGems;
			this.Days = Days;
			this.EventName = EventName;
			this.AppsFlyerId = AppsFlyerId;
			this.IOSReward = IOSReward;
		}
	}
	public partial class RechargeCfgCollection : CfgCollectionBase<RechargeCfg>
	{
		private const string dataPath = "Recharge";
		private Dictionary<int, RechargeCfg> idMapItems;
		private Dictionary<string, List<RechargeCfg>> payIdMapItems;
		private Dictionary<int, List<RechargeCfg>> actTypeMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<RechargeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, RechargeCfg>();
			payIdMapItems = new Dictionary<string, List<RechargeCfg>>();
			actTypeMapItems = new Dictionary<int, List<RechargeCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(payIdMapItems, item.PayId, item);
				AddItem(actTypeMapItems, item.ActType, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<RechargeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, RechargeCfg>();
			payIdMapItems = new Dictionary<string, List<RechargeCfg>>();
			actTypeMapItems = new Dictionary<int, List<RechargeCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(payIdMapItems, item.PayId, item);
				AddItem(actTypeMapItems, item.ActType, item);
			}

			loaded = true;
		}

		public RechargeCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<RechargeCfg> GetDataByPayId(string payId)
		{
			Load();

			if(!payIdMapItems.TryGetValue(payId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<RechargeCfg> GetDataByActType(int actType)
		{
			Load();

			if(!actTypeMapItems.TryGetValue(actType, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}