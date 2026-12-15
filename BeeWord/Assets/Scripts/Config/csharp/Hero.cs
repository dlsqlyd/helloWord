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
	public class HeroCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "ItemId")]
		public int ItemId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "heroShow")]
		public int HeroShow { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "class")]
		public int Class { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "attrbTemp")]
		public int AttrbTemp { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "headIcon")]
		public string HeadIcon { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "skillGroup")]
		public int SkillGroup { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "collisionRadius")]
		public int CollisionRadius { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "model")]
		public string Model { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "fxTarget")]
		public string FxTarget { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "fxAttack")]
		public string FxAttack { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "bornSkill")]
		public List<int> BornSkill { get; private set; }

		public HeroCfg()
		{
		}

		[SerializationConstructor]
		public HeroCfg(int Id, int ItemId, int HeroShow, int Class, int AttrbTemp, string HeadIcon, int SkillGroup, int CollisionRadius, string Model, string FxTarget, string FxAttack, List<int> BornSkill)
		{
			this.Id = Id;
			this.ItemId = ItemId;
			this.HeroShow = HeroShow;
			this.Class = Class;
			this.AttrbTemp = AttrbTemp;
			this.HeadIcon = HeadIcon;
			this.SkillGroup = SkillGroup;
			this.CollisionRadius = CollisionRadius;
			this.Model = Model;
			this.FxTarget = FxTarget;
			this.FxAttack = FxAttack;
			this.BornSkill = BornSkill;
		}
	}
	public partial class HeroCfgCollection : CfgCollectionBase<HeroCfg>
	{
		private const string dataPath = "Hero";
		private Dictionary<int, HeroCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<HeroCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HeroCfg>();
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

			var config = await DataTableManager.LoadTableAsync<HeroCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HeroCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HeroCfg GetDataById(int id)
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