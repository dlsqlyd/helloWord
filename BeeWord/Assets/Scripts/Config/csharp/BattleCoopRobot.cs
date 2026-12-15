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
	public class BattleCoopRobotCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "cups")]
		public List<int> Cups { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "PvpRobotHp")]
		public List<int> PvpRobotHp { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "PvpRobotHeroLevel")]
		public List<int> PvpRobotHeroLevel { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "headIcon")]
		public int HeadIcon { get; private set; }

		public BattleCoopRobotCfg()
		{
		}

		[SerializationConstructor]
		public BattleCoopRobotCfg(int Id, List<int> Cups, List<int> PvpRobotHp, List<int> PvpRobotHeroLevel, int HeadIcon)
		{
			this.Id = Id;
			this.Cups = Cups;
			this.PvpRobotHp = PvpRobotHp;
			this.PvpRobotHeroLevel = PvpRobotHeroLevel;
			this.HeadIcon = HeadIcon;
		}
	}
	public partial class BattleCoopRobotCfgCollection : CfgCollectionBase<BattleCoopRobotCfg>
	{
		private const string dataPath = "BattleCoopRobot";
		private Dictionary<int, BattleCoopRobotCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattleCoopRobotCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleCoopRobotCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattleCoopRobotCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleCoopRobotCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleCoopRobotCfg GetDataById(int id)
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