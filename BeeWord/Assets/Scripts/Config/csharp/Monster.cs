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
	public class MonsterCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "attrbTemp")]
		public int AttrbTemp { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "skillGroup")]
		public List<int> SkillGroup { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "SpriteSkillLv")]
		public List<int> SpriteSkillLv { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "collisionOffset")]
		public List<int> CollisionOffset { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "collisionRadius")]
		public int CollisionRadius { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "model")]
		public string Model { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "modelScale")]
		public int ModelScale { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "fxTarget")]
		public string FxTarget { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "fxAttack")]
		public string FxAttack { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "fxBorn")]
		public string FxBorn { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "card")]
		public string Card { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "headIcon")]
		public string HeadIcon { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "posType")]
		public int PosType { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "gold")]
		public int Gold { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "monsterLv")]
		public int MonsterLv { get; private set; }

		public MonsterCfg()
		{
		}

		[SerializationConstructor]
		public MonsterCfg(int Id, int Qlt, int AttrbTemp, List<int> SkillGroup, List<int> SpriteSkillLv, List<int> CollisionOffset, int CollisionRadius, string Model, int ModelScale, string FxTarget, string FxAttack, string FxBorn, string Card, string HeadIcon, int PosType, int Gold, int MonsterLv)
		{
			this.Id = Id;
			this.Qlt = Qlt;
			this.AttrbTemp = AttrbTemp;
			this.SkillGroup = SkillGroup;
			this.SpriteSkillLv = SpriteSkillLv;
			this.CollisionOffset = CollisionOffset;
			this.CollisionRadius = CollisionRadius;
			this.Model = Model;
			this.ModelScale = ModelScale;
			this.FxTarget = FxTarget;
			this.FxAttack = FxAttack;
			this.FxBorn = FxBorn;
			this.Card = Card;
			this.HeadIcon = HeadIcon;
			this.PosType = PosType;
			this.Gold = Gold;
			this.MonsterLv = MonsterLv;
		}
	}
	public partial class MonsterCfgCollection : CfgCollectionBase<MonsterCfg>
	{
		private const string dataPath = "Monster";
		private Dictionary<int, MonsterCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<MonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MonsterCfg>();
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

			var config = await DataTableManager.LoadTableAsync<MonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MonsterCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public MonsterCfg GetDataById(int id)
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