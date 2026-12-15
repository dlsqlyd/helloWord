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
	public class SubmarineEquipAttributeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "sell")]
		public List<List<Reward>> Sell { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "attrNum")]
		public List<List<Attribute>> AttrNum { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "quality")]
		public List<int> Quality { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "randomAttributes")]
		public List<List<Attribute>> RandomAttributes { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "attrNumRandom")]
		public List<int> AttrNumRandom { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "specialNumRandom")]
		public List<int> SpecialNumRandom { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "randomEquipId")]
		public List<RandomEquipment> RandomEquipId { get; private set; }

		public SubmarineEquipAttributeCfg()
		{
		}

		[SerializationConstructor]
		public SubmarineEquipAttributeCfg(int Id, List<List<Reward>> Sell, List<List<Attribute>> AttrNum, List<int> Quality, List<List<Attribute>> RandomAttributes, List<int> AttrNumRandom, List<int> SpecialNumRandom, List<RandomEquipment> RandomEquipId)
		{
			this.Id = Id;
			this.Sell = Sell;
			this.AttrNum = AttrNum;
			this.Quality = Quality;
			this.RandomAttributes = RandomAttributes;
			this.AttrNumRandom = AttrNumRandom;
			this.SpecialNumRandom = SpecialNumRandom;
			this.RandomEquipId = RandomEquipId;
		}
	}
	public partial class SubmarineEquipAttributeCfgCollection : CfgCollectionBase<SubmarineEquipAttributeCfg>
	{
		private const string dataPath = "SubmarineEquipAttribute";
		private Dictionary<int, SubmarineEquipAttributeCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SubmarineEquipAttributeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SubmarineEquipAttributeCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SubmarineEquipAttributeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SubmarineEquipAttributeCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SubmarineEquipAttributeCfg GetDataById(int id)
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