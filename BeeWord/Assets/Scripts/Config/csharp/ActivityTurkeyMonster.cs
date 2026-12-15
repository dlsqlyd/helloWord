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
	public class ActivityTurkeyMonsterCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "monsterId")]
		public int MonsterId { get; private set; }

		public ActivityTurkeyMonsterCfg()
		{
		}

		[SerializationConstructor]
		public ActivityTurkeyMonsterCfg(int Id, int MonsterId)
		{
			this.Id = Id;
			this.MonsterId = MonsterId;
		}
	}
	public partial class ActivityTurkeyMonsterCfgCollection : CfgCollectionBase<ActivityTurkeyMonsterCfg>
	{
		private const string dataPath = "ActivityTurkeyMonster";
		private Dictionary<int, ActivityTurkeyMonsterCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityTurkeyMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityTurkeyMonsterCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityTurkeyMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityTurkeyMonsterCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityTurkeyMonsterCfg GetDataById(int id)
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