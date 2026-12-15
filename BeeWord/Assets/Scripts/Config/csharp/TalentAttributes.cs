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
	public class TalentAttributesCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "attriHero")]
		public int AttriHero { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "AttributesId")]
		public int AttributesId { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "attriUnlockCondi")]
		public int AttriUnlockCondi { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "addedValue")]
		public int AddedValue { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "talentCost")]
		public int TalentCost { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "consumePoint")]
		public int ConsumePoint { get; private set; }

		public TalentAttributesCfg()
		{
		}

		[SerializationConstructor]
		public TalentAttributesCfg(int Id, int AttriHero, int AttributesId, int AttriUnlockCondi, int AddedValue, int TalentCost, int ConsumePoint)
		{
			this.Id = Id;
			this.AttriHero = AttriHero;
			this.AttributesId = AttributesId;
			this.AttriUnlockCondi = AttriUnlockCondi;
			this.AddedValue = AddedValue;
			this.TalentCost = TalentCost;
			this.ConsumePoint = ConsumePoint;
		}
	}
	public partial class TalentAttributesCfgCollection : CfgCollectionBase<TalentAttributesCfg>
	{
		private const string dataPath = "TalentAttributes";
		private Dictionary<int, TalentAttributesCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TalentAttributesCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TalentAttributesCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TalentAttributesCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TalentAttributesCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TalentAttributesCfg GetDataById(int id)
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