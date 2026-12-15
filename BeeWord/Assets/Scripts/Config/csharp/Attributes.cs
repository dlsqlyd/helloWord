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
	public class AttributesCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "panelDisplay")]
		public int PanelDisplay { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "attrib")]
		public string Attrib { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "attribType")]
		public int AttribType { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "isCalculate")]
		public int IsCalculate { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "formulaType")]
		public int FormulaType { get; private set; }

		public AttributesCfg()
		{
		}

		[SerializationConstructor]
		public AttributesCfg(int Id, int PanelDisplay, string Attrib, int AttribType, int IsCalculate, string Icon, int FormulaType)
		{
			this.Id = Id;
			this.PanelDisplay = PanelDisplay;
			this.Attrib = Attrib;
			this.AttribType = AttribType;
			this.IsCalculate = IsCalculate;
			this.Icon = Icon;
			this.FormulaType = FormulaType;
		}
	}
	public partial class AttributesCfgCollection : CfgCollectionBase<AttributesCfg>
	{
		private const string dataPath = "Attributes";
		private Dictionary<int, AttributesCfg> idMapItems;
		private Dictionary<string, List<AttributesCfg>> attribMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<AttributesCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AttributesCfg>();
			attribMapItems = new Dictionary<string, List<AttributesCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(attribMapItems, item.Attrib, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<AttributesCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AttributesCfg>();
			attribMapItems = new Dictionary<string, List<AttributesCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(attribMapItems, item.Attrib, item);
			}

			loaded = true;
		}

		public AttributesCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<AttributesCfg> GetDataByAttrib(string attrib)
		{
			Load();

			if(!attribMapItems.TryGetValue(attrib, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}