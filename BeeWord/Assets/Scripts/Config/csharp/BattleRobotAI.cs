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
	public class BattleRobotAICfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "ActionRecord")]
		public string ActionRecord { get; private set; }

		public BattleRobotAICfg()
		{
		}

		[SerializationConstructor]
		public BattleRobotAICfg(int Id, string ActionRecord)
		{
			this.Id = Id;
			this.ActionRecord = ActionRecord;
		}
	}
	public partial class BattleRobotAICfgCollection : CfgCollectionBase<BattleRobotAICfg>
	{
		private const string dataPath = "BattleRobotAI";
		private Dictionary<int, BattleRobotAICfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattleRobotAICfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleRobotAICfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattleRobotAICfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleRobotAICfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleRobotAICfg GetDataById(int id)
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