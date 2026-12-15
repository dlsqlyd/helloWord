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
	public class MountsGradeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "lv")]
		public int Lv { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "cost")]
		public List<Consume> Cost { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "addAttriBase")]
		public List<Attribute> AddAttriBase { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "extrAttriResis")]
		public List<Attribute> ExtrAttriResis { get; private set; }

		public MountsGradeCfg()
		{
		}

		[SerializationConstructor]
		public MountsGradeCfg(int Id, int Lv, List<Consume> Cost, List<Attribute> AddAttriBase, List<Attribute> ExtrAttriResis)
		{
			this.Id = Id;
			this.Lv = Lv;
			this.Cost = Cost;
			this.AddAttriBase = AddAttriBase;
			this.ExtrAttriResis = ExtrAttriResis;
		}
	}
	public partial class MountsGradeCfgCollection : CfgCollectionBase<MountsGradeCfg>
	{
		private const string dataPath = "MountsGrade";
		private Dictionary<int, MountsGradeCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<MountsGradeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MountsGradeCfg>();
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

			var config = await DataTableManager.LoadTableAsync<MountsGradeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MountsGradeCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public MountsGradeCfg GetDataById(int id)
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