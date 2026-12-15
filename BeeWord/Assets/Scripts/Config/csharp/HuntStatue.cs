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
	public class HuntStatueCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "statueShardId")]
		public int StatueShardId { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "unlockCondi")]
		public List<int> UnlockCondi { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "unlockConsume")]
		public List<Consume> UnlockConsume { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "statueExpConsume")]
		public List<int> StatueExpConsume { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "statueLvReward")]
		public List<Reward> StatueLvReward { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "statueBaseAttri")]
		public List<List<Attribute>> StatueBaseAttri { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "statueAttachmentLv")]
		public List<int> StatueAttachmentLv { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "statueAddAttriId")]
		public int StatueAddAttriId { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "statueAddAttri")]
		public List<int> StatueAddAttri { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "statueAddEffectId")]
		public int StatueAddEffectId { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "statueAddEffect")]
		public List<int> StatueAddEffect { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "pic")]
		public string Pic { get; private set; }

		public HuntStatueCfg()
		{
		}

		[SerializationConstructor]
		public HuntStatueCfg(int Id, int Qlt, int StatueShardId, List<int> UnlockCondi, List<Consume> UnlockConsume, List<int> StatueExpConsume, List<Reward> StatueLvReward, List<List<Attribute>> StatueBaseAttri, List<int> StatueAttachmentLv, int StatueAddAttriId, List<int> StatueAddAttri, int StatueAddEffectId, List<int> StatueAddEffect, string Icon, string Pic)
		{
			this.Id = Id;
			this.Qlt = Qlt;
			this.StatueShardId = StatueShardId;
			this.UnlockCondi = UnlockCondi;
			this.UnlockConsume = UnlockConsume;
			this.StatueExpConsume = StatueExpConsume;
			this.StatueLvReward = StatueLvReward;
			this.StatueBaseAttri = StatueBaseAttri;
			this.StatueAttachmentLv = StatueAttachmentLv;
			this.StatueAddAttriId = StatueAddAttriId;
			this.StatueAddAttri = StatueAddAttri;
			this.StatueAddEffectId = StatueAddEffectId;
			this.StatueAddEffect = StatueAddEffect;
			this.Icon = Icon;
			this.Pic = Pic;
		}
	}
	public partial class HuntStatueCfgCollection : CfgCollectionBase<HuntStatueCfg>
	{
		private const string dataPath = "HuntStatue";
		private Dictionary<int, HuntStatueCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<HuntStatueCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntStatueCfg>();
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

			var config = await DataTableManager.LoadTableAsync<HuntStatueCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntStatueCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HuntStatueCfg GetDataById(int id)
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