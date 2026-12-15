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
	public class EquipResourceCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "equipPart")]
		public int EquipPart { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "fashionType")]
		public int FashionType { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "equipIcon")]
		public string EquipIcon { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "equipQuaShow")]
		public int EquipQuaShow { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "equiRewards")]
		public int EquiRewards { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "fashionLv")]
		public int FashionLv { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "fashionBaseAtt")]
		public List<Attribute> FashionBaseAtt { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "fashionEffect")]
		public List<int> FashionEffect { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "sameEquip")]
		public int SameEquip { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "fashionAddAtt")]
		public List<Attribute> FashionAddAtt { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "fashionExteriorAtt")]
		public List<Attribute> FashionExteriorAtt { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "fashionQua")]
		public int FashionQua { get; private set; }

		public EquipResourceCfg()
		{
		}

		[SerializationConstructor]
		public EquipResourceCfg(int Id, int EquipPart, int FashionType, string EquipIcon, int EquipQuaShow, int EquiRewards, int FashionLv, List<Attribute> FashionBaseAtt, List<int> FashionEffect, int SameEquip, List<Attribute> FashionAddAtt, List<Attribute> FashionExteriorAtt, int FashionQua)
		{
			this.Id = Id;
			this.EquipPart = EquipPart;
			this.FashionType = FashionType;
			this.EquipIcon = EquipIcon;
			this.EquipQuaShow = EquipQuaShow;
			this.EquiRewards = EquiRewards;
			this.FashionLv = FashionLv;
			this.FashionBaseAtt = FashionBaseAtt;
			this.FashionEffect = FashionEffect;
			this.SameEquip = SameEquip;
			this.FashionAddAtt = FashionAddAtt;
			this.FashionExteriorAtt = FashionExteriorAtt;
			this.FashionQua = FashionQua;
		}
	}
	public partial class EquipResourceCfgCollection : CfgCollectionBase<EquipResourceCfg>
	{
		private const string dataPath = "EquipResource";
		private Dictionary<int, EquipResourceCfg> idMapItems;
		private Dictionary<int, List<EquipResourceCfg>> equipPartMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipResourceCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipResourceCfg>();
			equipPartMapItems = new Dictionary<int, List<EquipResourceCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(equipPartMapItems, item.EquipPart, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<EquipResourceCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipResourceCfg>();
			equipPartMapItems = new Dictionary<int, List<EquipResourceCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(equipPartMapItems, item.EquipPart, item);
			}

			loaded = true;
		}

		public EquipResourceCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<EquipResourceCfg> GetDataByEquipPart(int equipPart)
		{
			Load();

			if(!equipPartMapItems.TryGetValue(equipPart, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public EquipResourceCfg GetDataByEquipPartFashionType(int equipPart, int fashionType)
		{
			Load();

			Predicate<EquipResourceCfg> predicate = cfg => cfg.EquipPart == equipPart && cfg.FashionType == fashionType;
			return GetData(predicate);
		}
	}
}