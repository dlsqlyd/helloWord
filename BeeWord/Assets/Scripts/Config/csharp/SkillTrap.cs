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
	public class SkillTrapCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "duration")]
		public int Duration { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "interval")]
		public int Interval { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "effectTrigger")]
		public int EffectTrigger { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "trapObj")]
		public int TrapObj { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "triggerTiming")]
		public int TriggerTiming { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "trapFollow")]
		public int TrapFollow { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "collisionRadius")]
		public int CollisionRadius { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "collisionRect")]
		public List<int> CollisionRect { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "isInScenes")]
		public int IsInScenes { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "statusId")]
		public List<int> StatusId { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "fxTrap")]
		public string FxTrap { get; private set; }

		public SkillTrapCfg()
		{
		}

		[SerializationConstructor]
		public SkillTrapCfg(int Id, int Duration, int Interval, int EffectTrigger, int TrapObj, int TriggerTiming, int TrapFollow, int CollisionRadius, List<int> CollisionRect, int IsInScenes, List<int> StatusId, string FxTrap)
		{
			this.Id = Id;
			this.Duration = Duration;
			this.Interval = Interval;
			this.EffectTrigger = EffectTrigger;
			this.TrapObj = TrapObj;
			this.TriggerTiming = TriggerTiming;
			this.TrapFollow = TrapFollow;
			this.CollisionRadius = CollisionRadius;
			this.CollisionRect = CollisionRect;
			this.IsInScenes = IsInScenes;
			this.StatusId = StatusId;
			this.FxTrap = FxTrap;
		}
	}
	public partial class SkillTrapCfgCollection : CfgCollectionBase<SkillTrapCfg>
	{
		private const string dataPath = "SkillTrap";
		private Dictionary<int, SkillTrapCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillTrapCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillTrapCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SkillTrapCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillTrapCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillTrapCfg GetDataById(int id)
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