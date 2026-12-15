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
	public class GemCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "gemType")]
		public int GemType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "costCoin")]
		public List<List<Consume>> CostCoin { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "cost")]
		public List<int> Cost { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "attribute1")]
		public int Attribute1 { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "num1")]
		public List<int> Num1 { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "attribute2")]
		public int Attribute2 { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "num2")]
		public List<int> Num2 { get; private set; }

		public GemCfg()
		{
		}

		[SerializationConstructor]
		public GemCfg(int Id, int GemType, List<List<Consume>> CostCoin, List<int> Cost, int Attribute1, List<int> Num1, int Attribute2, List<int> Num2)
		{
			this.Id = Id;
			this.GemType = GemType;
			this.CostCoin = CostCoin;
			this.Cost = Cost;
			this.Attribute1 = Attribute1;
			this.Num1 = Num1;
			this.Attribute2 = Attribute2;
			this.Num2 = Num2;
		}
	}
	public partial class GemCfgCollection : CfgCollectionBase<GemCfg>
	{
		private const string dataPath = "Gem";
		private Dictionary<int, GemCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GemCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GemCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GemCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GemCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GemCfg GetDataById(int id)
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