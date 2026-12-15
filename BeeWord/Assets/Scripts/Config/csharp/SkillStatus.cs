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
	public class SkillStatusCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "duration")]
		public int Duration { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "effectTrigger")]
		public int EffectTrigger { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "interval")]
		public int Interval { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "globalFlag")]
		public int GlobalFlag { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "buffGroup")]
		public int BuffGroup { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "buffGroupLevel")]
		public int BuffGroupLevel { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "statusDuplicate")]
		public int StatusDuplicate { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "statusNum")]
		public int StatusNum { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "buffType")]
		public int BuffType { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "effect")]
		public List<int> Effect { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "effectParam")]
		public List<List<int>> EffectParam { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "weight")]
		public int Weight { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "specialTag")]
		public List<int> SpecialTag { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "statusDmg")]
		public List<int> StatusDmg { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "takeEffectNum")]
		public int TakeEffectNum { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "attrib")]
		public List<Attribute> Attrib { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "fxSelfScenes")]
		public Fx FxSelfScenes { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "fxSelfUi")]
		public Fx FxSelfUi { get; private set; }

		[Key(19)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		[Key(20)]
		[JsonProperty(PropertyName = "screenShake")]
		public int ScreenShake { get; private set; }

		public SkillStatusCfg()
		{
		}

		[SerializationConstructor]
		public SkillStatusCfg(int Id, int Duration, int EffectTrigger, int Interval, int GlobalFlag, int BuffGroup, int BuffGroupLevel, int StatusDuplicate, int StatusNum, int BuffType, List<int> Effect, List<List<int>> EffectParam, int Weight, List<int> SpecialTag, List<int> StatusDmg, int TakeEffectNum, List<Attribute> Attrib, Fx FxSelfScenes, Fx FxSelfUi, string Icon, int ScreenShake)
		{
			this.Id = Id;
			this.Duration = Duration;
			this.EffectTrigger = EffectTrigger;
			this.Interval = Interval;
			this.GlobalFlag = GlobalFlag;
			this.BuffGroup = BuffGroup;
			this.BuffGroupLevel = BuffGroupLevel;
			this.StatusDuplicate = StatusDuplicate;
			this.StatusNum = StatusNum;
			this.BuffType = BuffType;
			this.Effect = Effect;
			this.EffectParam = EffectParam;
			this.Weight = Weight;
			this.SpecialTag = SpecialTag;
			this.StatusDmg = StatusDmg;
			this.TakeEffectNum = TakeEffectNum;
			this.Attrib = Attrib;
			this.FxSelfScenes = FxSelfScenes;
			this.FxSelfUi = FxSelfUi;
			this.Icon = Icon;
			this.ScreenShake = ScreenShake;
		}
	}
	public partial class SkillStatusCfgCollection : CfgCollectionBase<SkillStatusCfg>
	{
		private const string dataPath = "SkillStatus";
		private Dictionary<int, SkillStatusCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillStatusCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillStatusCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SkillStatusCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillStatusCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillStatusCfg GetDataById(int id)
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