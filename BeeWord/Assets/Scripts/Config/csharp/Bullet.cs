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
	public class BulletCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "bulletRes")]
		public string BulletRes { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "collisionRadius")]
		public int CollisionRadius { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "trackType")]
		public int TrackType { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "fxTarget")]
		public string FxTarget { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "hitSolt")]
		public string HitSolt { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "shootSolt")]
		public string ShootSolt { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "forwardTime")]
		public int ForwardTime { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "flyVec")]
		public int FlyVec { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "lifeCycle")]
		public int LifeCycle { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "parabolaHeight")]
		public int ParabolaHeight { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "pointOffset")]
		public List<int> PointOffset { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "trapSkin")]
		public int TrapSkin { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "adsorption")]
		public int Adsorption { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "trapId")]
		public int TrapId { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "trapDelay")]
		public int TrapDelay { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "bulletParam")]
		public List<int> BulletParam { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "specialFxDelay")]
		public List<int> SpecialFxDelay { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "specialFx")]
		public List<Fx> SpecialFx { get; private set; }

		public BulletCfg()
		{
		}

		[SerializationConstructor]
		public BulletCfg(int Id, string BulletRes, int CollisionRadius, int TrackType, string FxTarget, string HitSolt, string ShootSolt, int ForwardTime, int FlyVec, int LifeCycle, int ParabolaHeight, List<int> PointOffset, int TrapSkin, int Adsorption, int TrapId, int TrapDelay, List<int> BulletParam, List<int> SpecialFxDelay, List<Fx> SpecialFx)
		{
			this.Id = Id;
			this.BulletRes = BulletRes;
			this.CollisionRadius = CollisionRadius;
			this.TrackType = TrackType;
			this.FxTarget = FxTarget;
			this.HitSolt = HitSolt;
			this.ShootSolt = ShootSolt;
			this.ForwardTime = ForwardTime;
			this.FlyVec = FlyVec;
			this.LifeCycle = LifeCycle;
			this.ParabolaHeight = ParabolaHeight;
			this.PointOffset = PointOffset;
			this.TrapSkin = TrapSkin;
			this.Adsorption = Adsorption;
			this.TrapId = TrapId;
			this.TrapDelay = TrapDelay;
			this.BulletParam = BulletParam;
			this.SpecialFxDelay = SpecialFxDelay;
			this.SpecialFx = SpecialFx;
		}
	}
	public partial class BulletCfgCollection : CfgCollectionBase<BulletCfg>
	{
		private const string dataPath = "Bullet";
		private Dictionary<int, BulletCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BulletCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BulletCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BulletCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BulletCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BulletCfg GetDataById(int id)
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