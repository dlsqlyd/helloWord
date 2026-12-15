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
	public class TaskDailyProgressCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "activePoint")]
		public int ActivePoint { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "rewardShow")]
		public string RewardShow { get; private set; }

		public TaskDailyProgressCfg()
		{
		}

		[SerializationConstructor]
		public TaskDailyProgressCfg(int Id, int ActivePoint, List<Reward> Reward, string RewardShow)
		{
			this.Id = Id;
			this.ActivePoint = ActivePoint;
			this.Reward = Reward;
			this.RewardShow = RewardShow;
		}
	}
	public partial class TaskDailyProgressCfgCollection : CfgCollectionBase<TaskDailyProgressCfg>
	{
		private const string dataPath = "TaskDailyProgress";
		private Dictionary<int, TaskDailyProgressCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TaskDailyProgressCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskDailyProgressCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TaskDailyProgressCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TaskDailyProgressCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TaskDailyProgressCfg GetDataById(int id)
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