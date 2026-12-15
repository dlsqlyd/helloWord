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
	public class EquipmentFnCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "profession")]
		public int Profession { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "baseAtt")]
		public List<Attribute> BaseAtt { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "baseAttriCondi")]
		public List<int> BaseAttriCondi { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "baseAttriAdd")]
		public List<List<int>> BaseAttriAdd { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "upgradeCost")]
		public List<Consume> UpgradeCost { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "ExtraAttriId")]
		public List<int> ExtraAttriId { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "ExtraAttriCondi")]
		public List<int> ExtraAttriCondi { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "upgradeAttriAdd")]
		public List<List<int>> UpgradeAttriAdd { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "skill")]
		public int Skill { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "advanceAttriCondi")]
		public List<int> AdvanceAttriCondi { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "suitAtt")]
		public List<int> SuitAtt { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "spine")]
		public string Spine { get; private set; }

		public EquipmentFnCfg()
		{
		}

		[SerializationConstructor]
		public EquipmentFnCfg(int Id, int Profession, int Qlt, int Type, List<Attribute> BaseAtt, List<int> BaseAttriCondi, List<List<int>> BaseAttriAdd, List<Consume> UpgradeCost, List<int> ExtraAttriId, List<int> ExtraAttriCondi, List<List<int>> UpgradeAttriAdd, int Skill, List<int> AdvanceAttriCondi, List<int> SuitAtt, string Icon, string Spine)
		{
			this.Id = Id;
			this.Profession = Profession;
			this.Qlt = Qlt;
			this.Type = Type;
			this.BaseAtt = BaseAtt;
			this.BaseAttriCondi = BaseAttriCondi;
			this.BaseAttriAdd = BaseAttriAdd;
			this.UpgradeCost = UpgradeCost;
			this.ExtraAttriId = ExtraAttriId;
			this.ExtraAttriCondi = ExtraAttriCondi;
			this.UpgradeAttriAdd = UpgradeAttriAdd;
			this.Skill = Skill;
			this.AdvanceAttriCondi = AdvanceAttriCondi;
			this.SuitAtt = SuitAtt;
			this.Icon = Icon;
			this.Spine = Spine;
		}
	}
	public partial class EquipmentFnCfgCollection : CfgCollectionBase<EquipmentFnCfg>
	{
		private const string dataPath = "EquipmentFn";
		private Dictionary<int, EquipmentFnCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipmentFnCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipmentFnCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EquipmentFnCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipmentFnCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EquipmentFnCfg GetDataById(int id)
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