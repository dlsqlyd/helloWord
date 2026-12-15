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
	public class AttributesSpecialCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "specialType")]
		public int SpecialType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "param1")]
		public int Param1 { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "attribType")]
		public int AttribType { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "panelDisplay")]
		public int PanelDisplay { get; private set; }

		public AttributesSpecialCfg()
		{
		}

		[SerializationConstructor]
		public AttributesSpecialCfg(int Id, int SpecialType, int Param1, int AttribType, int PanelDisplay)
		{
			this.Id = Id;
			this.SpecialType = SpecialType;
			this.Param1 = Param1;
			this.AttribType = AttribType;
			this.PanelDisplay = PanelDisplay;
		}
	}
	public partial class AttributesSpecialCfgCollection : CfgCollectionBase<AttributesSpecialCfg>
	{
		private const string dataPath = "AttributesSpecial";
		private Dictionary<int, AttributesSpecialCfg> idMapItems;
		private Dictionary<int, List<AttributesSpecialCfg>> specialTypeMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<AttributesSpecialCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AttributesSpecialCfg>();
			specialTypeMapItems = new Dictionary<int, List<AttributesSpecialCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(specialTypeMapItems, item.SpecialType, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<AttributesSpecialCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AttributesSpecialCfg>();
			specialTypeMapItems = new Dictionary<int, List<AttributesSpecialCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(specialTypeMapItems, item.SpecialType, item);
			}

			loaded = true;
		}

		public AttributesSpecialCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<AttributesSpecialCfg> GetDataBySpecialType(int specialType)
		{
			Load();

			if(!specialTypeMapItems.TryGetValue(specialType, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public AttributesSpecialCfg GetDataBySpecialTypeParam1(int specialType, int param1)
		{
			Load();

			Predicate<AttributesSpecialCfg> predicate = cfg => cfg.SpecialType == specialType && cfg.Param1 == param1;
			return GetData(predicate);
		}
	}
}