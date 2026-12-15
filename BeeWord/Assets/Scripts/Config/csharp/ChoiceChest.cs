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
	public class ChoiceChestCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public ChoiceChestCfg()
		{
		}

		[SerializationConstructor]
		public ChoiceChestCfg(int Id, List<Reward> Reward)
		{
			this.Id = Id;
			this.Reward = Reward;
		}
	}
	public partial class ChoiceChestCfgCollection : CfgCollectionBase<ChoiceChestCfg>
	{
		private const string dataPath = "ChoiceChest";
		private Dictionary<int, ChoiceChestCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ChoiceChestCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChoiceChestCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ChoiceChestCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChoiceChestCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ChoiceChestCfg GetDataById(int id)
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