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
	public class WeaponCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "hero")]
		public int Hero { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "quality")]
		public int Quality { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "tire")]
		public int Tire { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "weaponSlot")]
		public int WeaponSlot { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "maxLv")]
		public int MaxLv { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "model")]
		public int Model { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "upgradeCostAll")]
		public List<int> UpgradeCostAll { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "weaponAttribute")]
		public List<List<Attribute>> WeaponAttribute { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "weaponEffect")]
		public List<int> WeaponEffect { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "EffectDescription")]
		public List<int> EffectDescription { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "compose")]
		public int Compose { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "composeNum")]
		public int ComposeNum { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "weaponPic")]
		public string WeaponPic { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "weaponSpine")]
		public string WeaponSpine { get; private set; }

		public WeaponCfg()
		{
		}

		[SerializationConstructor]
		public WeaponCfg(int Id, int Hero, int Quality, int Tire, int WeaponSlot, int MaxLv, int Model, List<int> UpgradeCostAll, List<List<Attribute>> WeaponAttribute, List<int> WeaponEffect, List<int> EffectDescription, int Compose, int ComposeNum, string WeaponPic, string WeaponSpine)
		{
			this.Id = Id;
			this.Hero = Hero;
			this.Quality = Quality;
			this.Tire = Tire;
			this.WeaponSlot = WeaponSlot;
			this.MaxLv = MaxLv;
			this.Model = Model;
			this.UpgradeCostAll = UpgradeCostAll;
			this.WeaponAttribute = WeaponAttribute;
			this.WeaponEffect = WeaponEffect;
			this.EffectDescription = EffectDescription;
			this.Compose = Compose;
			this.ComposeNum = ComposeNum;
			this.WeaponPic = WeaponPic;
			this.WeaponSpine = WeaponSpine;
		}
	}
	public partial class WeaponCfgCollection : CfgCollectionBase<WeaponCfg>
	{
		private const string dataPath = "Weapon";
		private Dictionary<int, WeaponCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<WeaponCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WeaponCfg>();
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

			var config = await DataTableManager.LoadTableAsync<WeaponCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WeaponCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public WeaponCfg GetDataById(int id)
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