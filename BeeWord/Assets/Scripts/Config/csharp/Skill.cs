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
	public class SkillCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skill")]
		public int Skill { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "skillLevel")]
		public int SkillLevel { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "skillType")]
		public int SkillType { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "skillFreed")]
		public List<int> SkillFreed { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "skillUseNum")]
		public int SkillUseNum { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "atkType")]
		public int AtkType { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "atkNum")]
		public int AtkNum { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "skillToEffect")]
		public int SkillToEffect { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "isMove")]
		public int IsMove { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "MoveParam")]
		public List<List<int>> MoveParam { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "passiveEffect")]
		public List<int> PassiveEffect { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "innateSkill")]
		public List<int> InnateSkill { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "skillAtt")]
		public List<Attribute> SkillAtt { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "castingTime")]
		public int CastingTime { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "skillCd")]
		public List<int> SkillCd { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "commonCd")]
		public int CommonCd { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "atkDistance")]
		public int AtkDistance { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "atkRange")]
		public int AtkRange { get; private set; }

		[Key(19)]
		[JsonProperty(PropertyName = "actTrigger")]
		public List<string> ActTrigger { get; private set; }

		[Key(20)]
		[JsonProperty(PropertyName = "sound")]
		public string Sound { get; private set; }

		[Key(21)]
		[JsonProperty(PropertyName = "skillIcon")]
		public string SkillIcon { get; private set; }

		[Key(22)]
		[JsonProperty(PropertyName = "fxSelf")]
		public List<Fx> FxSelf { get; private set; }

		[Key(23)]
		[JsonProperty(PropertyName = "fxFull")]
		public string FxFull { get; private set; }

		[Key(24)]
		[JsonProperty(PropertyName = "bulletId")]
		public int BulletId { get; private set; }

		[Key(25)]
		[JsonProperty(PropertyName = "actionDuration")]
		public int ActionDuration { get; private set; }

		[Key(26)]
		[JsonProperty(PropertyName = "fxTarget")]
		public List<Fx> FxTarget { get; private set; }

		public SkillCfg()
		{
		}

		[SerializationConstructor]
		public SkillCfg(int Id, int Skill, int SkillLevel, int SkillType, List<int> SkillFreed, int SkillUseNum, int AtkType, int AtkNum, int SkillToEffect, int IsMove, List<List<int>> MoveParam, List<int> PassiveEffect, List<int> InnateSkill, List<Attribute> SkillAtt, int CastingTime, List<int> SkillCd, int CommonCd, int AtkDistance, int AtkRange, List<string> ActTrigger, string Sound, string SkillIcon, List<Fx> FxSelf, string FxFull, int BulletId, int ActionDuration, List<Fx> FxTarget)
		{
			this.Id = Id;
			this.Skill = Skill;
			this.SkillLevel = SkillLevel;
			this.SkillType = SkillType;
			this.SkillFreed = SkillFreed;
			this.SkillUseNum = SkillUseNum;
			this.AtkType = AtkType;
			this.AtkNum = AtkNum;
			this.SkillToEffect = SkillToEffect;
			this.IsMove = IsMove;
			this.MoveParam = MoveParam;
			this.PassiveEffect = PassiveEffect;
			this.InnateSkill = InnateSkill;
			this.SkillAtt = SkillAtt;
			this.CastingTime = CastingTime;
			this.SkillCd = SkillCd;
			this.CommonCd = CommonCd;
			this.AtkDistance = AtkDistance;
			this.AtkRange = AtkRange;
			this.ActTrigger = ActTrigger;
			this.Sound = Sound;
			this.SkillIcon = SkillIcon;
			this.FxSelf = FxSelf;
			this.FxFull = FxFull;
			this.BulletId = BulletId;
			this.ActionDuration = ActionDuration;
			this.FxTarget = FxTarget;
		}
	}
	public partial class SkillCfgCollection : CfgCollectionBase<SkillCfg>
	{
		private const string dataPath = "Skill";
		private Dictionary<int, SkillCfg> idMapItems;
		private Dictionary<int, List<SkillCfg>> skillMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillCfg>();
			skillMapItems = new Dictionary<int, List<SkillCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(skillMapItems, item.Skill, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<SkillCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillCfg>();
			skillMapItems = new Dictionary<int, List<SkillCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(skillMapItems, item.Skill, item);
			}

			loaded = true;
		}

		public SkillCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<SkillCfg> GetDataBySkill(int skill)
		{
			Load();

			if(!skillMapItems.TryGetValue(skill, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public SkillCfg GetDataBySkillSkillLevel(int skill, int skillLevel)
		{
			Load();

			Predicate<SkillCfg> predicate = cfg => cfg.Skill == skill && cfg.SkillLevel == skillLevel;
			return GetData(predicate);
		}
	}
}