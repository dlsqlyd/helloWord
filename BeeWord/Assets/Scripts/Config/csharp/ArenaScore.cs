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
	public class ArenaScoreCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "rank")]
		public int Rank { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "rankLevel")]
		public int RankLevel { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "score")]
		public List<int> Score { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "rankIcon")]
		public string RankIcon { get; private set; }

		public ArenaScoreCfg()
		{
		}

		[SerializationConstructor]
		public ArenaScoreCfg(int Id, int Rank, int RankLevel, List<int> Score, string RankIcon)
		{
			this.Id = Id;
			this.Rank = Rank;
			this.RankLevel = RankLevel;
			this.Score = Score;
			this.RankIcon = RankIcon;
		}
	}
	public partial class ArenaScoreCfgCollection : CfgCollectionBase<ArenaScoreCfg>
	{
		private const string dataPath = "ArenaScore";
		private Dictionary<int, ArenaScoreCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ArenaScoreCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaScoreCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ArenaScoreCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ArenaScoreCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ArenaScoreCfg GetDataById(int id)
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