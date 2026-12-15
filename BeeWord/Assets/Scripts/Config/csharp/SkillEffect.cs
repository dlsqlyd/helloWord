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
	public class SkillEffectCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skillObj")]
		public int SkillObj { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "numberType")]
		public int NumberType { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "targetType")]
		public int TargetType { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "targetTypeParam")]
		public List<int> TargetTypeParam { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "targetNumber")]
		public int TargetNumber { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "StatusId")]
		public List<int> StatusId { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "effectDelay")]
		public List<int> EffectDelay { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "fxTarget")]
		public List<Fx> FxTarget { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "fxSpecial")]
		public string FxSpecial { get; private set; }

		public SkillEffectCfg()
		{
		}

		[SerializationConstructor]
		public SkillEffectCfg(int Id, int SkillObj, int NumberType, int TargetType, List<int> TargetTypeParam, int TargetNumber, List<int> StatusId, List<int> EffectDelay, List<Fx> FxTarget, string FxSpecial)
		{
			this.Id = Id;
			this.SkillObj = SkillObj;
			this.NumberType = NumberType;
			this.TargetType = TargetType;
			this.TargetTypeParam = TargetTypeParam;
			this.TargetNumber = TargetNumber;
			this.StatusId = StatusId;
			this.EffectDelay = EffectDelay;
			this.FxTarget = FxTarget;
			this.FxSpecial = FxSpecial;
		}
	}
	public partial class SkillEffectCfgCollection : CfgCollectionBase<SkillEffectCfg>
	{
		private const string dataPath = "SkillEffect";
		private Dictionary<int, SkillEffectCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillEffectCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillEffectCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SkillEffectCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillEffectCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillEffectCfg GetDataById(int id)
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