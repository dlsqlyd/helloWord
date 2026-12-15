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
	public class WeaponLevelCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "hero")]
		public int Hero { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "weaponLvAll")]
		public int WeaponLvAll { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "weaponAttribute")]
		public List<Attribute> WeaponAttribute { get; private set; }

		public WeaponLevelCfg()
		{
		}

		[SerializationConstructor]
		public WeaponLevelCfg(int Id, int Hero, int WeaponLvAll, List<Attribute> WeaponAttribute)
		{
			this.Id = Id;
			this.Hero = Hero;
			this.WeaponLvAll = WeaponLvAll;
			this.WeaponAttribute = WeaponAttribute;
		}
	}
	public partial class WeaponLevelCfgCollection : CfgCollectionBase<WeaponLevelCfg>
	{
		private const string dataPath = "WeaponLevel";
		private Dictionary<int, WeaponLevelCfg> idMapItems;
		private Dictionary<int, List<WeaponLevelCfg>> heroMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<WeaponLevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WeaponLevelCfg>();
			heroMapItems = new Dictionary<int, List<WeaponLevelCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(heroMapItems, item.Hero, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<WeaponLevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WeaponLevelCfg>();
			heroMapItems = new Dictionary<int, List<WeaponLevelCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(heroMapItems, item.Hero, item);
			}

			loaded = true;
		}

		public WeaponLevelCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<WeaponLevelCfg> GetDataByHero(int hero)
		{
			Load();

			if(!heroMapItems.TryGetValue(hero, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}