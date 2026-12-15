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
	public class PartnerUpgradeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "partnerLvupCost")]
		public int PartnerLvupCost { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "gradeupAttri")]
		public int GradeupAttri { get; private set; }

		public PartnerUpgradeCfg()
		{
		}

		[SerializationConstructor]
		public PartnerUpgradeCfg(int Id, int PartnerLvupCost, int GradeupAttri)
		{
			this.Id = Id;
			this.PartnerLvupCost = PartnerLvupCost;
			this.GradeupAttri = GradeupAttri;
		}
	}
	public partial class PartnerUpgradeCfgCollection : CfgCollectionBase<PartnerUpgradeCfg>
	{
		private const string dataPath = "PartnerUpgrade";
		private Dictionary<int, PartnerUpgradeCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PartnerUpgradeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerUpgradeCfg>();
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

			var config = await DataTableManager.LoadTableAsync<PartnerUpgradeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerUpgradeCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PartnerUpgradeCfg GetDataById(int id)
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