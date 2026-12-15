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
	public class BattleEquipCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "Weights")]
		public List<int> Weights { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "quality")]
		public List<int> Quality { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "gold")]
		public List<int> Gold { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "qualityAttr")]
		public List<int> QualityAttr { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		public BattleEquipCfg()
		{
		}

		[SerializationConstructor]
		public BattleEquipCfg(int Id, List<int> Weights, List<int> Quality, List<int> Gold, List<int> QualityAttr, string Icon)
		{
			this.Id = Id;
			this.Weights = Weights;
			this.Quality = Quality;
			this.Gold = Gold;
			this.QualityAttr = QualityAttr;
			this.Icon = Icon;
		}
	}
	public partial class BattleEquipCfgCollection : CfgCollectionBase<BattleEquipCfg>
	{
		private const string dataPath = "BattleEquip";
		private Dictionary<int, BattleEquipCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattleEquipCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleEquipCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattleEquipCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleEquipCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleEquipCfg GetDataById(int id)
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