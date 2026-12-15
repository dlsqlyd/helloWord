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
	public class DropCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "dropWight")]
		public int DropWight { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "dropReward")]
		public List<Drop> DropReward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "dropRewardMax")]
		public List<int> DropRewardMax { get; private set; }

		public DropCfg()
		{
		}

		[SerializationConstructor]
		public DropCfg(int Id, int DropWight, List<Drop> DropReward, List<int> DropRewardMax)
		{
			this.Id = Id;
			this.DropWight = DropWight;
			this.DropReward = DropReward;
			this.DropRewardMax = DropRewardMax;
		}
	}
	public partial class DropCfgCollection : CfgCollectionBase<DropCfg>
	{
		private const string dataPath = "Drop";
		private Dictionary<int, DropCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<DropCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DropCfg>();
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

			var config = await DataTableManager.LoadTableAsync<DropCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DropCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public DropCfg GetDataById(int id)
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