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
	public class BossInvasionRankCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "bossID")]
		public int BossID { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "num")]
		public List<int> Num { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		public BossInvasionRankCfg()
		{
		}

		[SerializationConstructor]
		public BossInvasionRankCfg(int Id, int BossID, List<int> Num, List<Reward> Reward)
		{
			this.Id = Id;
			this.BossID = BossID;
			this.Num = Num;
			this.Reward = Reward;
		}
	}
	public partial class BossInvasionRankCfgCollection : CfgCollectionBase<BossInvasionRankCfg>
	{
		private const string dataPath = "BossInvasionRank";
		private Dictionary<int, BossInvasionRankCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BossInvasionRankCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BossInvasionRankCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BossInvasionRankCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BossInvasionRankCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BossInvasionRankCfg GetDataById(int id)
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