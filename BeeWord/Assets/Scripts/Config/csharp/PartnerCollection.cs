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
	public class PartnerCollectionCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "starRequire")]
		public int StarRequire { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "statusUp")]
		public int StatusUp { get; private set; }

		public PartnerCollectionCfg()
		{
		}

		[SerializationConstructor]
		public PartnerCollectionCfg(int Id, int StarRequire, int StatusUp)
		{
			this.Id = Id;
			this.StarRequire = StarRequire;
			this.StatusUp = StatusUp;
		}
	}
	public partial class PartnerCollectionCfgCollection : CfgCollectionBase<PartnerCollectionCfg>
	{
		private const string dataPath = "PartnerCollection";
		private Dictionary<int, PartnerCollectionCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PartnerCollectionCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerCollectionCfg>();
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

			var config = await DataTableManager.LoadTableAsync<PartnerCollectionCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PartnerCollectionCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PartnerCollectionCfg GetDataById(int id)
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