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
	public class TemplateCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "HpBasic")]
		public long HpBasic { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "AdDmgBasic")]
		public long AdDmgBasic { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "AtkSpdBasic")]
		public int AtkSpdBasic { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "MissBasic")]
		public int MissBasic { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "HitBasic")]
		public int HitBasic { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "ActSpeedBasic")]
		public int ActSpeedBasic { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "MoveSpdBasic")]
		public int MoveSpdBasic { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "AdCritBasic")]
		public int AdCritBasic { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "AdCritResBasic")]
		public int AdCritResBasic { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "CritDmgBasic")]
		public int CritDmgBasic { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "CritDmgResBasic")]
		public int CritDmgResBasic { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "AdDmgPerBasic")]
		public int AdDmgPerBasic { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "AdDmgResistBasic")]
		public int AdDmgResistBasic { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "WarDmgReBasic")]
		public int WarDmgReBasic { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "MagDmgReBasic")]
		public int MagDmgReBasic { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "ArcDmgReBasic")]
		public int ArcDmgReBasic { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "SmnDmgReBasic")]
		public int SmnDmgReBasic { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "CcDmgReBasic")]
		public int CcDmgReBasic { get; private set; }

		[Key(19)]
		[JsonProperty(PropertyName = "AdDrBasic")]
		public long AdDrBasic { get; private set; }

		[Key(20)]
		[JsonProperty(PropertyName = "GeneralSpeedBasic")]
		public long GeneralSpeedBasic { get; private set; }

		[Key(21)]
		[JsonProperty(PropertyName = "MPBasic")]
		public int MPBasic { get; private set; }

		[Key(22)]
		[JsonProperty(PropertyName = "MPRecoverBasic")]
		public int MPRecoverBasic { get; private set; }

		[Key(23)]
		[JsonProperty(PropertyName = "BloodBasic")]
		public int BloodBasic { get; private set; }

		[Key(24)]
		[JsonProperty(PropertyName = "BrkBloodBasic")]
		public int BrkBloodBasic { get; private set; }

		[Key(25)]
		[JsonProperty(PropertyName = "HPRecoverBasic")]
		public int HPRecoverBasic { get; private set; }

		[Key(26)]
		[JsonProperty(PropertyName = "ballReBasic")]
		public int BallReBasic { get; private set; }

		[Key(27)]
		[JsonProperty(PropertyName = "AdAtkAddBasic")]
		public int AdAtkAddBasic { get; private set; }

		[Key(28)]
		[JsonProperty(PropertyName = "AdAtkReduceBasic")]
		public int AdAtkReduceBasic { get; private set; }

		[Key(29)]
		[JsonProperty(PropertyName = "EleDmgBasic")]
		public int EleDmgBasic { get; private set; }

		[Key(30)]
		[JsonProperty(PropertyName = "EleDmgReBasic")]
		public int EleDmgReBasic { get; private set; }

		[Key(31)]
		[JsonProperty(PropertyName = "FireDmgBasic")]
		public int FireDmgBasic { get; private set; }

		[Key(32)]
		[JsonProperty(PropertyName = "FireDmgReBasic")]
		public int FireDmgReBasic { get; private set; }

		[Key(33)]
		[JsonProperty(PropertyName = "scopeDmgBasic")]
		public int ScopeDmgBasic { get; private set; }

		[Key(34)]
		[JsonProperty(PropertyName = "scopeDmgReBasic")]
		public int ScopeDmgReBasic { get; private set; }

		[Key(35)]
		[JsonProperty(PropertyName = "remDmgBasic")]
		public int RemDmgBasic { get; private set; }

		[Key(36)]
		[JsonProperty(PropertyName = "remDmgReBasic")]
		public int RemDmgReBasic { get; private set; }

		[Key(37)]
		[JsonProperty(PropertyName = "HealEffectBasic")]
		public int HealEffectBasic { get; private set; }

		public TemplateCfg()
		{
		}

		[SerializationConstructor]
		public TemplateCfg(int Id, long HpBasic, long AdDmgBasic, int AtkSpdBasic, int MissBasic, int HitBasic, int ActSpeedBasic, int MoveSpdBasic, int AdCritBasic, int AdCritResBasic, int CritDmgBasic, int CritDmgResBasic, int AdDmgPerBasic, int AdDmgResistBasic, int WarDmgReBasic, int MagDmgReBasic, int ArcDmgReBasic, int SmnDmgReBasic, int CcDmgReBasic, long AdDrBasic, long GeneralSpeedBasic, int MPBasic, int MPRecoverBasic, int BloodBasic, int BrkBloodBasic, int HPRecoverBasic, int BallReBasic, int AdAtkAddBasic, int AdAtkReduceBasic, int EleDmgBasic, int EleDmgReBasic, int FireDmgBasic, int FireDmgReBasic, int ScopeDmgBasic, int ScopeDmgReBasic, int RemDmgBasic, int RemDmgReBasic, int HealEffectBasic)
		{
			this.Id = Id;
			this.HpBasic = HpBasic;
			this.AdDmgBasic = AdDmgBasic;
			this.AtkSpdBasic = AtkSpdBasic;
			this.MissBasic = MissBasic;
			this.HitBasic = HitBasic;
			this.ActSpeedBasic = ActSpeedBasic;
			this.MoveSpdBasic = MoveSpdBasic;
			this.AdCritBasic = AdCritBasic;
			this.AdCritResBasic = AdCritResBasic;
			this.CritDmgBasic = CritDmgBasic;
			this.CritDmgResBasic = CritDmgResBasic;
			this.AdDmgPerBasic = AdDmgPerBasic;
			this.AdDmgResistBasic = AdDmgResistBasic;
			this.WarDmgReBasic = WarDmgReBasic;
			this.MagDmgReBasic = MagDmgReBasic;
			this.ArcDmgReBasic = ArcDmgReBasic;
			this.SmnDmgReBasic = SmnDmgReBasic;
			this.CcDmgReBasic = CcDmgReBasic;
			this.AdDrBasic = AdDrBasic;
			this.GeneralSpeedBasic = GeneralSpeedBasic;
			this.MPBasic = MPBasic;
			this.MPRecoverBasic = MPRecoverBasic;
			this.BloodBasic = BloodBasic;
			this.BrkBloodBasic = BrkBloodBasic;
			this.HPRecoverBasic = HPRecoverBasic;
			this.BallReBasic = BallReBasic;
			this.AdAtkAddBasic = AdAtkAddBasic;
			this.AdAtkReduceBasic = AdAtkReduceBasic;
			this.EleDmgBasic = EleDmgBasic;
			this.EleDmgReBasic = EleDmgReBasic;
			this.FireDmgBasic = FireDmgBasic;
			this.FireDmgReBasic = FireDmgReBasic;
			this.ScopeDmgBasic = ScopeDmgBasic;
			this.ScopeDmgReBasic = ScopeDmgReBasic;
			this.RemDmgBasic = RemDmgBasic;
			this.RemDmgReBasic = RemDmgReBasic;
			this.HealEffectBasic = HealEffectBasic;
		}
	}
	public partial class TemplateCfgCollection : CfgCollectionBase<TemplateCfg>
	{
		private const string dataPath = "Template";
		private Dictionary<int, TemplateCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TemplateCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TemplateCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TemplateCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TemplateCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TemplateCfg GetDataById(int id)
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