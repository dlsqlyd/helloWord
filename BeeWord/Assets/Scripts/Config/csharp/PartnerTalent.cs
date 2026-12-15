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
	public class PartnerTalentCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "randomAttributesId")]
		public int RandomAttributesId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "qualificationType")]
		public int QualificationType { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "weight")]
		public int Weight { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "Attributes")]
		public int Attributes { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "AttributesAdd")]
		public int AttributesAdd { get; private set; }

		public PartnerTalentCfg()
		{
		}

		[SerializationConstructor]
		public PartnerTalentCfg(int Id, int RandomAttributesId, int QualificationType, int Weight, int Attributes, int AttributesAdd)
		{
			this.Id = Id;
			this.RandomAttributesId = RandomAttributesId;
			this.QualificationType = QualificationType;
			this.Weight = Weight;
			this.Attributes = Attributes;
			this.AttributesAdd = AttributesAdd;
		}
	}
	public partial class PartnerTalentCfgCollection : CfgCollectionBase<PartnerTalentCfg>
	{
		private const string dataPath = "PartnerTalent";
		private Dictionary<int, PartnerTalentCfg> idMapItems;
		private Dictionary<int, List<PartnerTalentCfg>> randomAttributesIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PartnerTalentCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerTalentCfg>();
			randomAttributesIdMapItems = new Dictionary<int, List<PartnerTalentCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(randomAttributesIdMapItems, item.RandomAttributesId, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<PartnerTalentCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerTalentCfg>();
			randomAttributesIdMapItems = new Dictionary<int, List<PartnerTalentCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(randomAttributesIdMapItems, item.RandomAttributesId, item);
			}

			loaded = true;
		}

		public PartnerTalentCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<PartnerTalentCfg> GetDataByRandomAttributesId(int randomAttributesId)
		{
			Load();

			if(!randomAttributesIdMapItems.TryGetValue(randomAttributesId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}