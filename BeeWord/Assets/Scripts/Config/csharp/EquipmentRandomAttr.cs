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
	public class EquipmentRandomAttrCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "randomAttr")]
		public List<List<int>> RandomAttr { get; private set; }

		public EquipmentRandomAttrCfg()
		{
		}

		[SerializationConstructor]
		public EquipmentRandomAttrCfg(int Id, List<List<int>> RandomAttr)
		{
			this.Id = Id;
			this.RandomAttr = RandomAttr;
		}
	}
	public partial class EquipmentRandomAttrCfgCollection : CfgCollectionBase<EquipmentRandomAttrCfg>
	{
		private const string dataPath = "EquipmentRandomAttr";
		private Dictionary<int, EquipmentRandomAttrCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipmentRandomAttrCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipmentRandomAttrCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EquipmentRandomAttrCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipmentRandomAttrCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EquipmentRandomAttrCfg GetDataById(int id)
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