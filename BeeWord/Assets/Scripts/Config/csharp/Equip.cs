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
	public class EquipCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "class")]
		public int Class { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "FirstId")]
		public int FirstId { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "break")]
		public int Break { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "upgradeCost")]
		public List<List<Consume>> UpgradeCost { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "baseAttHero")]
		public int BaseAttHero { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "baseAttHeroValue")]
		public List<int> BaseAttHeroValue { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "breakQitCost")]
		public int BreakQitCost { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "attSpecial")]
		public List<List<int>> AttSpecial { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		public EquipCfg()
		{
		}

		[SerializationConstructor]
		public EquipCfg(int Id, int Type, int Class, int FirstId, int Qlt, int Break, List<List<Consume>> UpgradeCost, int BaseAttHero, List<int> BaseAttHeroValue, int BreakQitCost, List<List<int>> AttSpecial, string Icon)
		{
			this.Id = Id;
			this.Type = Type;
			this.Class = Class;
			this.FirstId = FirstId;
			this.Qlt = Qlt;
			this.Break = Break;
			this.UpgradeCost = UpgradeCost;
			this.BaseAttHero = BaseAttHero;
			this.BaseAttHeroValue = BaseAttHeroValue;
			this.BreakQitCost = BreakQitCost;
			this.AttSpecial = AttSpecial;
			this.Icon = Icon;
		}
	}
	public partial class EquipCfgCollection : CfgCollectionBase<EquipCfg>
	{
		private const string dataPath = "Equip";
		private Dictionary<int, EquipCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EquipCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EquipCfg GetDataById(int id)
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