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
	public class TopArenaRewardBattleCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "winRewards")]
		public List<Reward> WinRewards { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "loseRewards")]
		public List<Reward> LoseRewards { get; private set; }

		public TopArenaRewardBattleCfg()
		{
		}

		[SerializationConstructor]
		public TopArenaRewardBattleCfg(int Id, List<Reward> WinRewards, List<Reward> LoseRewards)
		{
			this.Id = Id;
			this.WinRewards = WinRewards;
			this.LoseRewards = LoseRewards;
		}
	}
	public partial class TopArenaRewardBattleCfgCollection : CfgCollectionBase<TopArenaRewardBattleCfg>
	{
		private const string dataPath = "TopArenaRewardBattle";
		private Dictionary<int, TopArenaRewardBattleCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TopArenaRewardBattleCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaRewardBattleCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TopArenaRewardBattleCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaRewardBattleCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TopArenaRewardBattleCfg GetDataById(int id)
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