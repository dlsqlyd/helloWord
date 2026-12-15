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
	public class ArenaRewardBattleCfg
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

		public ArenaRewardBattleCfg()
		{
		}

		[SerializationConstructor]
		public ArenaRewardBattleCfg(int Id, List<Reward> WinRewards, List<Reward> LoseRewards)
		{
			this.Id = Id;
			this.WinRewards = WinRewards;
			this.LoseRewards = LoseRewards;
		}
	}
	public partial class ArenaRewardBattleCfgCollection : CfgCollectionBase<ArenaRewardBattleCfg>
	{
		private const string dataPath = "ArenaRewardBattle";
		private Dictionary<int, ArenaRewardBattleCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ArenaRewardBattleCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaRewardBattleCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ArenaRewardBattleCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaRewardBattleCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ArenaRewardBattleCfg GetDataById(int id)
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