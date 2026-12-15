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
	public class WorkShopCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "level")]
		public int Level { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "proficiencyGrade")]
		public int ProficiencyGrade { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "proficiencyGradeNeed")]
		public int ProficiencyGradeNeed { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "proficiencyAdd")]
		public List<int> ProficiencyAdd { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "cost")]
		public List<Consume> Cost { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "productPr")]
		public List<List<int>> ProductPr { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "showPr")]
		public List<int> ShowPr { get; private set; }

		public WorkShopCfg()
		{
		}

		[SerializationConstructor]
		public WorkShopCfg(int Id, int Type, int Level, int ProficiencyGrade, int ProficiencyGradeNeed, List<int> ProficiencyAdd, List<Consume> Cost, List<List<int>> ProductPr, List<int> ShowPr)
		{
			this.Id = Id;
			this.Type = Type;
			this.Level = Level;
			this.ProficiencyGrade = ProficiencyGrade;
			this.ProficiencyGradeNeed = ProficiencyGradeNeed;
			this.ProficiencyAdd = ProficiencyAdd;
			this.Cost = Cost;
			this.ProductPr = ProductPr;
			this.ShowPr = ShowPr;
		}
	}
	public partial class WorkShopCfgCollection : CfgCollectionBase<WorkShopCfg>
	{
		private const string dataPath = "WorkShop";
		private Dictionary<int, WorkShopCfg> idMapItems;
		private Dictionary<int, List<WorkShopCfg>> typeMapItems;
		private Dictionary<int, List<WorkShopCfg>> levelMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<WorkShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WorkShopCfg>();
			typeMapItems = new Dictionary<int, List<WorkShopCfg>>();
			levelMapItems = new Dictionary<int, List<WorkShopCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
				AddItem(levelMapItems, item.Level, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<WorkShopCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, WorkShopCfg>();
			typeMapItems = new Dictionary<int, List<WorkShopCfg>>();
			levelMapItems = new Dictionary<int, List<WorkShopCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
				AddItem(levelMapItems, item.Level, item);
			}

			loaded = true;
		}

		public WorkShopCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<WorkShopCfg> GetDataByType(int type)
		{
			Load();

			if(!typeMapItems.TryGetValue(type, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<WorkShopCfg> GetDataByLevel(int level)
		{
			Load();

			if(!levelMapItems.TryGetValue(level, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}