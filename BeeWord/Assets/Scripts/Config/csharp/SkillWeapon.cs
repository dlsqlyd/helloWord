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
	public class SkillWeaponCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skillId")]
		public int SkillId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "effect")]
		public List<int> Effect { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "effectParam")]
		public List<List<int>> EffectParam { get; private set; }

		public SkillWeaponCfg()
		{
		}

		[SerializationConstructor]
		public SkillWeaponCfg(int Id, int SkillId, List<int> Effect, List<List<int>> EffectParam)
		{
			this.Id = Id;
			this.SkillId = SkillId;
			this.Effect = Effect;
			this.EffectParam = EffectParam;
		}
	}
	public partial class SkillWeaponCfgCollection : CfgCollectionBase<SkillWeaponCfg>
	{
		private const string dataPath = "SkillWeapon";
		private Dictionary<int, SkillWeaponCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillWeaponCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillWeaponCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SkillWeaponCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillWeaponCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillWeaponCfg GetDataById(int id)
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