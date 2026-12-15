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
	public class SkillTriggerCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "condType")]
		public int CondType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "number")]
		public List<int> Number { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "occurProb")]
		public int OccurProb { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "countTrigger")]
		public int CountTrigger { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "occurCD")]
		public int OccurCD { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "obj")]
		public int Obj { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "objParam")]
		public int ObjParam { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "targetNumber")]
		public int TargetNumber { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "StatusId")]
		public List<int> StatusId { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "overlay")]
		public int Overlay { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "param1")]
		public int Param1 { get; private set; }

		public SkillTriggerCfg()
		{
		}

		[SerializationConstructor]
		public SkillTriggerCfg(int Id, int CondType, List<int> Number, int OccurProb, int CountTrigger, int OccurCD, int Obj, int ObjParam, int TargetNumber, List<int> StatusId, int Overlay, int Param1)
		{
			this.Id = Id;
			this.CondType = CondType;
			this.Number = Number;
			this.OccurProb = OccurProb;
			this.CountTrigger = CountTrigger;
			this.OccurCD = OccurCD;
			this.Obj = Obj;
			this.ObjParam = ObjParam;
			this.TargetNumber = TargetNumber;
			this.StatusId = StatusId;
			this.Overlay = Overlay;
			this.Param1 = Param1;
		}
	}
	public partial class SkillTriggerCfgCollection : CfgCollectionBase<SkillTriggerCfg>
	{
		private const string dataPath = "SkillTrigger";
		private Dictionary<int, SkillTriggerCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillTriggerCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillTriggerCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SkillTriggerCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillTriggerCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillTriggerCfg GetDataById(int id)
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