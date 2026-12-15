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
	public class EquipmentCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "typeNum")]
		public int TypeNum { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "suitLine")]
		public int SuitLine { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "suitCoopShow")]
		public List<int> SuitCoopShow { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "position")]
		public List<int> Position { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "class")]
		public int Class { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "equipLv")]
		public int EquipLv { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "itemLv")]
		public int ItemLv { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "baseAtt")]
		public List<Attribute> BaseAtt { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "adjAttNum")]
		public int AdjAttNum { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "adjAtt")]
		public int AdjAtt { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "skill")]
		public int Skill { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "suitAtt")]
		public List<int> SuitAtt { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "suitCoop")]
		public List<int> SuitCoop { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "roleRig")]
		public int RoleRig { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "solo")]
		public int Solo { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "sale")]
		public List<Reward> Sale { get; private set; }

		[Key(19)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		[Key(20)]
		[JsonProperty(PropertyName = "getway")]
		public List<int> Getway { get; private set; }

		public EquipmentCfg()
		{
		}

		[SerializationConstructor]
		public EquipmentCfg(int Id, int TypeNum, int SuitLine, List<int> SuitCoopShow, int Type, List<int> Position, int Class, int Qlt, int EquipLv, int ItemLv, List<Attribute> BaseAtt, int AdjAttNum, int AdjAtt, int Skill, List<int> SuitAtt, List<int> SuitCoop, int RoleRig, int Solo, List<Reward> Sale, string Icon, List<int> Getway)
		{
			this.Id = Id;
			this.TypeNum = TypeNum;
			this.SuitLine = SuitLine;
			this.SuitCoopShow = SuitCoopShow;
			this.Type = Type;
			this.Position = Position;
			this.Class = Class;
			this.Qlt = Qlt;
			this.EquipLv = EquipLv;
			this.ItemLv = ItemLv;
			this.BaseAtt = BaseAtt;
			this.AdjAttNum = AdjAttNum;
			this.AdjAtt = AdjAtt;
			this.Skill = Skill;
			this.SuitAtt = SuitAtt;
			this.SuitCoop = SuitCoop;
			this.RoleRig = RoleRig;
			this.Solo = Solo;
			this.Sale = Sale;
			this.Icon = Icon;
			this.Getway = Getway;
		}
	}
	public partial class EquipmentCfgCollection : CfgCollectionBase<EquipmentCfg>
	{
		private const string dataPath = "Equipment";
		private Dictionary<int, EquipmentCfg> idMapItems;
		private Dictionary<int, List<EquipmentCfg>> suitLineMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipmentCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipmentCfg>();
			suitLineMapItems = new Dictionary<int, List<EquipmentCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(suitLineMapItems, item.SuitLine, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<EquipmentCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipmentCfg>();
			suitLineMapItems = new Dictionary<int, List<EquipmentCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(suitLineMapItems, item.SuitLine, item);
			}

			loaded = true;
		}

		public EquipmentCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<EquipmentCfg> GetDataBySuitLine(int suitLine)
		{
			Load();

			if(!suitLineMapItems.TryGetValue(suitLine, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}