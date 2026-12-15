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
	public class EquipAattributesCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "basicAttributes")]
		public List<List<EquipAttribute>> BasicAttributes { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "quality")]
		public List<int> Quality { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "randomEffect1")]
		public List<List<int>> RandomEffect1 { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "randomEffect2")]
		public List<List<int>> RandomEffect2 { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "randomEffect3")]
		public List<List<int>> RandomEffect3 { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "deco")]
		public List<List<Reward>> Deco { get; private set; }

		public EquipAattributesCfg()
		{
		}

		[SerializationConstructor]
		public EquipAattributesCfg(int Id, List<List<EquipAttribute>> BasicAttributes, List<int> Quality, List<List<int>> RandomEffect1, List<List<int>> RandomEffect2, List<List<int>> RandomEffect3, List<List<Reward>> Deco)
		{
			this.Id = Id;
			this.BasicAttributes = BasicAttributes;
			this.Quality = Quality;
			this.RandomEffect1 = RandomEffect1;
			this.RandomEffect2 = RandomEffect2;
			this.RandomEffect3 = RandomEffect3;
			this.Deco = Deco;
		}
	}
	public partial class EquipAattributesCfgCollection : CfgCollectionBase<EquipAattributesCfg>
	{
		private const string dataPath = "EquipAattributes";
		private Dictionary<int, EquipAattributesCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipAattributesCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipAattributesCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EquipAattributesCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipAattributesCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EquipAattributesCfg GetDataById(int id)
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