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
	public class GemAmuletCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "amuletType")]
		public int AmuletType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "unlockCondi")]
		public int UnlockCondi { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "lvCost")]
		public List<int> LvCost { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "attribute")]
		public int Attribute { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "num1")]
		public List<int> Num1 { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "tireUp")]
		public List<int> TireUp { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "tireCost")]
		public List<int> TireCost { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "quality")]
		public List<int> Quality { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "amuletSkill")]
		public List<List<int>> AmuletSkill { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "amuletPic")]
		public string AmuletPic { get; private set; }

		public GemAmuletCfg()
		{
		}

		[SerializationConstructor]
		public GemAmuletCfg(int Id, int AmuletType, int UnlockCondi, List<int> LvCost, int Attribute, List<int> Num1, List<int> TireUp, List<int> TireCost, List<int> Quality, List<List<int>> AmuletSkill, string AmuletPic)
		{
			this.Id = Id;
			this.AmuletType = AmuletType;
			this.UnlockCondi = UnlockCondi;
			this.LvCost = LvCost;
			this.Attribute = Attribute;
			this.Num1 = Num1;
			this.TireUp = TireUp;
			this.TireCost = TireCost;
			this.Quality = Quality;
			this.AmuletSkill = AmuletSkill;
			this.AmuletPic = AmuletPic;
		}
	}
	public partial class GemAmuletCfgCollection : CfgCollectionBase<GemAmuletCfg>
	{
		private const string dataPath = "GemAmulet";
		private Dictionary<int, GemAmuletCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GemAmuletCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GemAmuletCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GemAmuletCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GemAmuletCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GemAmuletCfg GetDataById(int id)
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