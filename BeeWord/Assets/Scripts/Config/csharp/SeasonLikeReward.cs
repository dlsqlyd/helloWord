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
	public class SeasonLikeRewardCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "beLike")]
		public int BeLike { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "beLikeLimit")]
		public int BeLikeLimit { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "Like")]
		public int Like { get; private set; }

		public SeasonLikeRewardCfg()
		{
		}

		[SerializationConstructor]
		public SeasonLikeRewardCfg(int Id, int BeLike, int BeLikeLimit, int Like)
		{
			this.Id = Id;
			this.BeLike = BeLike;
			this.BeLikeLimit = BeLikeLimit;
			this.Like = Like;
		}
	}
	public partial class SeasonLikeRewardCfgCollection : CfgCollectionBase<SeasonLikeRewardCfg>
	{
		private const string dataPath = "SeasonLikeReward";
		private Dictionary<int, SeasonLikeRewardCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SeasonLikeRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonLikeRewardCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SeasonLikeRewardCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SeasonLikeRewardCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SeasonLikeRewardCfg GetDataById(int id)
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