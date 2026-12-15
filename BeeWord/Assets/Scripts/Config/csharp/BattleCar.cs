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
	public class BattleCarCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "attrbTemp")]
		public List<int> AttrbTemp { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "skillGroup")]
		public List<int> SkillGroup { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "SpriteSkillLv")]
		public List<List<int>> SpriteSkillLv { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "levelUpCost1")]
		public List<int> LevelUpCost1 { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "levelUpCost2")]
		public List<int> LevelUpCost2 { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "levelConsume")]
		public List<int> LevelConsume { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "heroNumber")]
		public List<int> HeroNumber { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "collisionRadius")]
		public int CollisionRadius { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "battleModel")]
		public string BattleModel { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "choicePic")]
		public string ChoicePic { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		public BattleCarCfg()
		{
		}

		[SerializationConstructor]
		public BattleCarCfg(int Id, int Qlt, List<int> AttrbTemp, List<int> SkillGroup, List<List<int>> SpriteSkillLv, List<int> LevelUpCost1, List<int> LevelUpCost2, List<int> LevelConsume, List<int> HeroNumber, int CollisionRadius, string BattleModel, string ChoicePic, string Icon)
		{
			this.Id = Id;
			this.Qlt = Qlt;
			this.AttrbTemp = AttrbTemp;
			this.SkillGroup = SkillGroup;
			this.SpriteSkillLv = SpriteSkillLv;
			this.LevelUpCost1 = LevelUpCost1;
			this.LevelUpCost2 = LevelUpCost2;
			this.LevelConsume = LevelConsume;
			this.HeroNumber = HeroNumber;
			this.CollisionRadius = CollisionRadius;
			this.BattleModel = BattleModel;
			this.ChoicePic = ChoicePic;
			this.Icon = Icon;
		}
	}
	public partial class BattleCarCfgCollection : CfgCollectionBase<BattleCarCfg>
	{
		private const string dataPath = "BattleCar";
		private Dictionary<int, BattleCarCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattleCarCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleCarCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattleCarCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleCarCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleCarCfg GetDataById(int id)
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