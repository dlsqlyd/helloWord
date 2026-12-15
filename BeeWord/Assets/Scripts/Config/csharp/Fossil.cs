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
	public class FossilCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "itemId")]
		public int ItemId { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "itemIdCost")]
		public List<int> ItemIdCost { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "levelUpCost")]
		public List<int> LevelUpCost { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "baseAtt1")]
		public List<Attribute> BaseAtt1 { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "baseAtt2")]
		public List<Attribute> BaseAtt2 { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "passiveAtt")]
		public int PassiveAtt { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "passiveAttTask")]
		public int PassiveAttTask { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "passiveAttTaskLimit")]
		public int PassiveAttTaskLimit { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "passiveAttTaskAdd")]
		public int PassiveAttTaskAdd { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "passiveAttlevelUpEnlarge")]
		public List<int> PassiveAttlevelUpEnlarge { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "passiveAttRisingStarEnlarge")]
		public List<int> PassiveAttRisingStarEnlarge { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "png")]
		public string Png { get; private set; }

		public FossilCfg()
		{
		}

		[SerializationConstructor]
		public FossilCfg(int Id, int Qlt, int ItemId, List<int> ItemIdCost, List<int> LevelUpCost, List<Attribute> BaseAtt1, List<Attribute> BaseAtt2, int PassiveAtt, int PassiveAttTask, int PassiveAttTaskLimit, int PassiveAttTaskAdd, List<int> PassiveAttlevelUpEnlarge, List<int> PassiveAttRisingStarEnlarge, string Png)
		{
			this.Id = Id;
			this.Qlt = Qlt;
			this.ItemId = ItemId;
			this.ItemIdCost = ItemIdCost;
			this.LevelUpCost = LevelUpCost;
			this.BaseAtt1 = BaseAtt1;
			this.BaseAtt2 = BaseAtt2;
			this.PassiveAtt = PassiveAtt;
			this.PassiveAttTask = PassiveAttTask;
			this.PassiveAttTaskLimit = PassiveAttTaskLimit;
			this.PassiveAttTaskAdd = PassiveAttTaskAdd;
			this.PassiveAttlevelUpEnlarge = PassiveAttlevelUpEnlarge;
			this.PassiveAttRisingStarEnlarge = PassiveAttRisingStarEnlarge;
			this.Png = Png;
		}
	}
	public partial class FossilCfgCollection : CfgCollectionBase<FossilCfg>
	{
		private const string dataPath = "Fossil";
		private Dictionary<int, FossilCfg> idMapItems;
		private Dictionary<int, List<FossilCfg>> passiveAttTaskMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<FossilCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, FossilCfg>();
			passiveAttTaskMapItems = new Dictionary<int, List<FossilCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(passiveAttTaskMapItems, item.PassiveAttTask, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<FossilCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, FossilCfg>();
			passiveAttTaskMapItems = new Dictionary<int, List<FossilCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(passiveAttTaskMapItems, item.PassiveAttTask, item);
			}

			loaded = true;
		}

		public FossilCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<FossilCfg> GetDataByPassiveAttTask(int passiveAttTask)
		{
			Load();

			if(!passiveAttTaskMapItems.TryGetValue(passiveAttTask, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}