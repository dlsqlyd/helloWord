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
	public class TitleMasterPathCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "titleId")]
		public int TitleId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "titleReward")]
		public List<Reward> TitleReward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "titleExp")]
		public int TitleExp { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "titleTask")]
		public List<int> TitleTask { get; private set; }

		public TitleMasterPathCfg()
		{
		}

		[SerializationConstructor]
		public TitleMasterPathCfg(int Id, int TitleId, List<Reward> TitleReward, int TitleExp, List<int> TitleTask)
		{
			this.Id = Id;
			this.TitleId = TitleId;
			this.TitleReward = TitleReward;
			this.TitleExp = TitleExp;
			this.TitleTask = TitleTask;
		}
	}
	public partial class TitleMasterPathCfgCollection : CfgCollectionBase<TitleMasterPathCfg>
	{
		private const string dataPath = "TitleMasterPath";
		private Dictionary<int, TitleMasterPathCfg> idMapItems;
		private Dictionary<int, List<TitleMasterPathCfg>> titleIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TitleMasterPathCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMasterPathCfg>();
			titleIdMapItems = new Dictionary<int, List<TitleMasterPathCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(titleIdMapItems, item.TitleId, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<TitleMasterPathCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMasterPathCfg>();
			titleIdMapItems = new Dictionary<int, List<TitleMasterPathCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(titleIdMapItems, item.TitleId, item);
			}

			loaded = true;
		}

		public TitleMasterPathCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<TitleMasterPathCfg> GetDataByTitleId(int titleId)
		{
			Load();

			if(!titleIdMapItems.TryGetValue(titleId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}