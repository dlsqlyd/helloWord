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
	public class EquipmentCompositeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "compositeCondi")]
		public int CompositeCondi { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "basePrShow")]
		public int BasePrShow { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "basePr")]
		public List<RandomReward> BasePr { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "return")]
		public List<Reward> Return { get; private set; }

		public EquipmentCompositeCfg()
		{
		}

		[SerializationConstructor]
		public EquipmentCompositeCfg(int Id, int Type, int CompositeCondi, int BasePrShow, List<RandomReward> BasePr, List<Reward> Return)
		{
			this.Id = Id;
			this.Type = Type;
			this.CompositeCondi = CompositeCondi;
			this.BasePrShow = BasePrShow;
			this.BasePr = BasePr;
			this.Return = Return;
		}
	}
	public partial class EquipmentCompositeCfgCollection : CfgCollectionBase<EquipmentCompositeCfg>
	{
		private const string dataPath = "EquipmentComposite";
		private Dictionary<int, EquipmentCompositeCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipmentCompositeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipmentCompositeCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EquipmentCompositeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipmentCompositeCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EquipmentCompositeCfg GetDataById(int id)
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