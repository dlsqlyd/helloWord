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
	public class BattlePvPUnitTestCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "teamA")]
		public int TeamA { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "teamB")]
		public int TeamB { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "hashCode")]
		public int HashCode { get; private set; }

		public BattlePvPUnitTestCfg()
		{
		}

		[SerializationConstructor]
		public BattlePvPUnitTestCfg(int Id, int TeamA, int TeamB, int HashCode)
		{
			this.Id = Id;
			this.TeamA = TeamA;
			this.TeamB = TeamB;
			this.HashCode = HashCode;
		}
	}
	public partial class BattlePvPUnitTestCfgCollection : CfgCollectionBase<BattlePvPUnitTestCfg>
	{
		private const string dataPath = "BattlePvPUnitTest";
		private Dictionary<int, BattlePvPUnitTestCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattlePvPUnitTestCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattlePvPUnitTestCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattlePvPUnitTestCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattlePvPUnitTestCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattlePvPUnitTestCfg GetDataById(int id)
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