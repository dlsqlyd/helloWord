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
	public class PartnerTranscendCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "spriteId")]
		public int SpriteId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "lv")]
		public int Lv { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "attributeType")]
		public int AttributeType { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "attribute")]
		public List<Attribute> Attribute { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "skillId")]
		public List<int> SkillId { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "starUp")]
		public int StarUp { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "unlockTalent")]
		public int UnlockTalent { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "cost")]
		public int Cost { get; private set; }

		public PartnerTranscendCfg()
		{
		}

		[SerializationConstructor]
		public PartnerTranscendCfg(int Id, int SpriteId, int Lv, int AttributeType, List<Attribute> Attribute, List<int> SkillId, int StarUp, int UnlockTalent, int Cost)
		{
			this.Id = Id;
			this.SpriteId = SpriteId;
			this.Lv = Lv;
			this.AttributeType = AttributeType;
			this.Attribute = Attribute;
			this.SkillId = SkillId;
			this.StarUp = StarUp;
			this.UnlockTalent = UnlockTalent;
			this.Cost = Cost;
		}
	}
	public partial class PartnerTranscendCfgCollection : CfgCollectionBase<PartnerTranscendCfg>
	{
		private const string dataPath = "PartnerTranscend";
		private Dictionary<int, PartnerTranscendCfg> idMapItems;
		private Dictionary<int, List<PartnerTranscendCfg>> spriteIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PartnerTranscendCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerTranscendCfg>();
			spriteIdMapItems = new Dictionary<int, List<PartnerTranscendCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(spriteIdMapItems, item.SpriteId, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<PartnerTranscendCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerTranscendCfg>();
			spriteIdMapItems = new Dictionary<int, List<PartnerTranscendCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(spriteIdMapItems, item.SpriteId, item);
			}

			loaded = true;
		}

		public PartnerTranscendCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<PartnerTranscendCfg> GetDataBySpriteId(int spriteId)
		{
			Load();

			if(!spriteIdMapItems.TryGetValue(spriteId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public PartnerTranscendCfg GetDataBySpriteIdLv(int spriteId, int lv)
		{
			Load();

			Predicate<PartnerTranscendCfg> predicate = cfg => cfg.SpriteId == spriteId && cfg.Lv == lv;
			return GetData(predicate);
		}
	}
}