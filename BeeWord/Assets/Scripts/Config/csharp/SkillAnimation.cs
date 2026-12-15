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
	public class SkillAnimationCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "moveMarker")]
		public int MoveMarker { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "attackMark")]
		public int AttackMark { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "keyFrame")]
		public List<int> KeyFrame { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "posX")]
		public List<string> PosX { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "posY")]
		public List<string> PosY { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "hitFrame")]
		public List<int> HitFrame { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "shock")]
		public List<int> Shock { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "actionTrigger")]
		public List<string> ActionTrigger { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "combatEffects")]
		public List<string> CombatEffects { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "shadow")]
		public int Shadow { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "bulletFrame")]
		public List<List<int>> BulletFrame { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "bulletPosX")]
		public List<List<string>> BulletPosX { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "bulletPosY")]
		public List<List<string>> BulletPosY { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "bulletWaveTime")]
		public List<int> BulletWaveTime { get; private set; }

		public SkillAnimationCfg()
		{
		}

		[SerializationConstructor]
		public SkillAnimationCfg(int Id, int MoveMarker, int AttackMark, List<int> KeyFrame, List<string> PosX, List<string> PosY, List<int> HitFrame, List<int> Shock, List<string> ActionTrigger, List<string> CombatEffects, int Shadow, List<List<int>> BulletFrame, List<List<string>> BulletPosX, List<List<string>> BulletPosY, List<int> BulletWaveTime)
		{
			this.Id = Id;
			this.MoveMarker = MoveMarker;
			this.AttackMark = AttackMark;
			this.KeyFrame = KeyFrame;
			this.PosX = PosX;
			this.PosY = PosY;
			this.HitFrame = HitFrame;
			this.Shock = Shock;
			this.ActionTrigger = ActionTrigger;
			this.CombatEffects = CombatEffects;
			this.Shadow = Shadow;
			this.BulletFrame = BulletFrame;
			this.BulletPosX = BulletPosX;
			this.BulletPosY = BulletPosY;
			this.BulletWaveTime = BulletWaveTime;
		}
	}
	public partial class SkillAnimationCfgCollection : CfgCollectionBase<SkillAnimationCfg>
	{
		private const string dataPath = "SkillAnimation";
		private Dictionary<int, SkillAnimationCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillAnimationCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillAnimationCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SkillAnimationCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillAnimationCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillAnimationCfg GetDataById(int id)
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