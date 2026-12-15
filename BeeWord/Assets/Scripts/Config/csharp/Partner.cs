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
	public class PartnerCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "class")]
		public int Class { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "attrbInherit")]
		public List<int> AttrbInherit { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "attriRebackAdd")]
		public List<int> AttriRebackAdd { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "attriRebackAddMax")]
		public List<int> AttriRebackAddMax { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "starMax")]
		public int StarMax { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "skillGroup")]
		public List<int> SkillGroup { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "partnerSkillLv")]
		public List<List<int>> PartnerSkillLv { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "skillTranscendGroup")]
		public int SkillTranscendGroup { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "partnerSkillTranscendLv")]
		public List<int> PartnerSkillTranscendLv { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "partnerSkillRange")]
		public PartnerSkill PartnerSkillRange { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "reviveTime")]
		public int ReviveTime { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "patrolRadius")]
		public int PatrolRadius { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "collisionRadius")]
		public int CollisionRadius { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "model")]
		public string Model { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "headPartner")]
		public string HeadPartner { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "modelCoordinate")]
		public List<int> ModelCoordinate { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "fxTarget")]
		public string FxTarget { get; private set; }

		[Key(19)]
		[JsonProperty(PropertyName = "fxAttack")]
		public string FxAttack { get; private set; }

		public PartnerCfg()
		{
		}

		[SerializationConstructor]
		public PartnerCfg(int Id, int Class, int Qlt, List<int> AttrbInherit, List<int> AttriRebackAdd, List<int> AttriRebackAddMax, int StarMax, List<int> SkillGroup, List<List<int>> PartnerSkillLv, int SkillTranscendGroup, List<int> PartnerSkillTranscendLv, PartnerSkill PartnerSkillRange, int ReviveTime, int PatrolRadius, int CollisionRadius, string Model, string HeadPartner, List<int> ModelCoordinate, string FxTarget, string FxAttack)
		{
			this.Id = Id;
			this.Class = Class;
			this.Qlt = Qlt;
			this.AttrbInherit = AttrbInherit;
			this.AttriRebackAdd = AttriRebackAdd;
			this.AttriRebackAddMax = AttriRebackAddMax;
			this.StarMax = StarMax;
			this.SkillGroup = SkillGroup;
			this.PartnerSkillLv = PartnerSkillLv;
			this.SkillTranscendGroup = SkillTranscendGroup;
			this.PartnerSkillTranscendLv = PartnerSkillTranscendLv;
			this.PartnerSkillRange = PartnerSkillRange;
			this.ReviveTime = ReviveTime;
			this.PatrolRadius = PatrolRadius;
			this.CollisionRadius = CollisionRadius;
			this.Model = Model;
			this.HeadPartner = HeadPartner;
			this.ModelCoordinate = ModelCoordinate;
			this.FxTarget = FxTarget;
			this.FxAttack = FxAttack;
		}
	}
	public partial class PartnerCfgCollection : CfgCollectionBase<PartnerCfg>
	{
		private const string dataPath = "Partner";
		private Dictionary<int, PartnerCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PartnerCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerCfg>();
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

			var config = await DataTableManager.LoadTableAsync<PartnerCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PartnerCfg GetDataById(int id)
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