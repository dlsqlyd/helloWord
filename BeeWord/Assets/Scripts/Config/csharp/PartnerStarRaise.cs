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
	public class PartnerStarRaiseCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "SpritId")]
		public int SpritId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "starNum")]
		public int StarNum { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "transcendLv")]
		public int TranscendLv { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "starRaiseCost1")]
		public int StarRaiseCost1 { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "levelLimitAdd")]
		public int LevelLimitAdd { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "attributeAdd")]
		public int AttributeAdd { get; private set; }

		public PartnerStarRaiseCfg()
		{
		}

		[SerializationConstructor]
		public PartnerStarRaiseCfg(int Id, int SpritId, int StarNum, int TranscendLv, int StarRaiseCost1, int LevelLimitAdd, int AttributeAdd)
		{
			this.Id = Id;
			this.SpritId = SpritId;
			this.StarNum = StarNum;
			this.TranscendLv = TranscendLv;
			this.StarRaiseCost1 = StarRaiseCost1;
			this.LevelLimitAdd = LevelLimitAdd;
			this.AttributeAdd = AttributeAdd;
		}
	}
	public partial class PartnerStarRaiseCfgCollection : CfgCollectionBase<PartnerStarRaiseCfg>
	{
		private const string dataPath = "PartnerStarRaise";
		private Dictionary<int, PartnerStarRaiseCfg> idMapItems;
		private Dictionary<int, List<PartnerStarRaiseCfg>> SpritIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PartnerStarRaiseCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerStarRaiseCfg>();
			SpritIdMapItems = new Dictionary<int, List<PartnerStarRaiseCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(SpritIdMapItems, item.SpritId, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<PartnerStarRaiseCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerStarRaiseCfg>();
			SpritIdMapItems = new Dictionary<int, List<PartnerStarRaiseCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(SpritIdMapItems, item.SpritId, item);
			}

			loaded = true;
		}

		public PartnerStarRaiseCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<PartnerStarRaiseCfg> GetDataBySpritId(int SpritId)
		{
			Load();

			if(!SpritIdMapItems.TryGetValue(SpritId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public PartnerStarRaiseCfg GetDataBySpritIdStarNum(int SpritId, int starNum)
		{
			Load();

			Predicate<PartnerStarRaiseCfg> predicate = cfg => cfg.SpritId == SpritId && cfg.StarNum == starNum;
			return GetData(predicate);
		}
	}
}