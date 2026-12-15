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
	public class ActivityTurkeyCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "TurkeyMonsterId")]
		public int TurkeyMonsterId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "monsterLevel")]
		public int MonsterLevel { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewardChallenge")]
		public List<Reward> RewardChallenge { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "rewardAdd")]
		public List<Reward> RewardAdd { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "rewardLast")]
		public List<Reward> RewardLast { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "rewardKill")]
		public List<Reward> RewardKill { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "monsterName")]
		public string MonsterName { get; private set; }

		public ActivityTurkeyCfg()
		{
		}

		[SerializationConstructor]
		public ActivityTurkeyCfg(int Id, int TurkeyMonsterId, int MonsterLevel, List<Reward> RewardChallenge, List<Reward> RewardAdd, List<Reward> RewardLast, List<Reward> RewardKill, string MonsterName)
		{
			this.Id = Id;
			this.TurkeyMonsterId = TurkeyMonsterId;
			this.MonsterLevel = MonsterLevel;
			this.RewardChallenge = RewardChallenge;
			this.RewardAdd = RewardAdd;
			this.RewardLast = RewardLast;
			this.RewardKill = RewardKill;
			this.MonsterName = MonsterName;
		}
	}
	public partial class ActivityTurkeyCfgCollection : CfgCollectionBase<ActivityTurkeyCfg>
	{
		private const string dataPath = "ActivityTurkey";
		private Dictionary<int, ActivityTurkeyCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityTurkeyCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityTurkeyCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityTurkeyCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityTurkeyCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityTurkeyCfg GetDataById(int id)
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