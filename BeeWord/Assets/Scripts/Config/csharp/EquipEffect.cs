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
	public class EquipEffectCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "effectType")]
		public int EffectType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "randomAttributesId")]
		public List<int> RandomAttributesId { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "randomAttributes")]
		public List<List<int>> RandomAttributes { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "skillBonus")]
		public List<int> SkillBonus { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "attributelBonus")]
		public List<List<int>> AttributelBonus { get; private set; }

		public EquipEffectCfg()
		{
		}

		[SerializationConstructor]
		public EquipEffectCfg(int Id, int EffectType, List<int> RandomAttributesId, List<List<int>> RandomAttributes, List<int> SkillBonus, List<List<int>> AttributelBonus)
		{
			this.Id = Id;
			this.EffectType = EffectType;
			this.RandomAttributesId = RandomAttributesId;
			this.RandomAttributes = RandomAttributes;
			this.SkillBonus = SkillBonus;
			this.AttributelBonus = AttributelBonus;
		}
	}
	public partial class EquipEffectCfgCollection : CfgCollectionBase<EquipEffectCfg>
	{
		private const string dataPath = "EquipEffect";
		private Dictionary<int, EquipEffectCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipEffectCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipEffectCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EquipEffectCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipEffectCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EquipEffectCfg GetDataById(int id)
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