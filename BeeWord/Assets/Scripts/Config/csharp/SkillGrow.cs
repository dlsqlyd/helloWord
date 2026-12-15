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
	public class SkillGrowCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "group")]
		public int Group { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "heroId")]
		public int HeroId { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "skill1")]
		public int Skill1 { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "skillUnlock")]
		public List<int> SkillUnlock { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "attribute")]
		public int Attribute { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "attributeNum")]
		public List<int> AttributeNum { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "attribute2")]
		public int Attribute2 { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "attributeNum2")]
		public List<int> AttributeNum2 { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "attributeLvCost")]
		public List<int> AttributeLvCost { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "limitLv")]
		public int LimitLv { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "factionaryStar")]
		public int FactionaryStar { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "skill2")]
		public int Skill2 { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "skill3")]
		public int Skill3 { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "attributeStarCost")]
		public List<int> AttributeStarCost { get; private set; }

		public SkillGrowCfg()
		{
		}

		[SerializationConstructor]
		public SkillGrowCfg(int Id, int Qlt, int Group, int HeroId, int Skill1, List<int> SkillUnlock, int Attribute, List<int> AttributeNum, int Attribute2, List<int> AttributeNum2, List<int> AttributeLvCost, int LimitLv, int FactionaryStar, int Skill2, int Skill3, List<int> AttributeStarCost)
		{
			this.Id = Id;
			this.Qlt = Qlt;
			this.Group = Group;
			this.HeroId = HeroId;
			this.Skill1 = Skill1;
			this.SkillUnlock = SkillUnlock;
			this.Attribute = Attribute;
			this.AttributeNum = AttributeNum;
			this.Attribute2 = Attribute2;
			this.AttributeNum2 = AttributeNum2;
			this.AttributeLvCost = AttributeLvCost;
			this.LimitLv = LimitLv;
			this.FactionaryStar = FactionaryStar;
			this.Skill2 = Skill2;
			this.Skill3 = Skill3;
			this.AttributeStarCost = AttributeStarCost;
		}
	}
	public partial class SkillGrowCfgCollection : CfgCollectionBase<SkillGrowCfg>
	{
		private const string dataPath = "SkillGrow";
		private Dictionary<int, SkillGrowCfg> idMapItems;
		private Dictionary<int, List<SkillGrowCfg>> qltMapItems;
		private Dictionary<int, List<SkillGrowCfg>> groupMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillGrowCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillGrowCfg>();
			qltMapItems = new Dictionary<int, List<SkillGrowCfg>>();
			groupMapItems = new Dictionary<int, List<SkillGrowCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(qltMapItems, item.Qlt, item);
				AddItem(groupMapItems, item.Group, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<SkillGrowCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillGrowCfg>();
			qltMapItems = new Dictionary<int, List<SkillGrowCfg>>();
			groupMapItems = new Dictionary<int, List<SkillGrowCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(qltMapItems, item.Qlt, item);
				AddItem(groupMapItems, item.Group, item);
			}

			loaded = true;
		}

		public SkillGrowCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<SkillGrowCfg> GetDataByQlt(int qlt)
		{
			Load();

			if(!qltMapItems.TryGetValue(qlt, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public List<SkillGrowCfg> GetDataByGroup(int group)
		{
			Load();

			if(!groupMapItems.TryGetValue(group, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}