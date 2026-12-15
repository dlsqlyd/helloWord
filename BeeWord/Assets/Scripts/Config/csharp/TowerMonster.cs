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
	public class TowerMonsterCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "monsterId")]
		public List<int> MonsterId { get; private set; }

		public TowerMonsterCfg()
		{
		}

		[SerializationConstructor]
		public TowerMonsterCfg(int Id, List<int> MonsterId)
		{
			this.Id = Id;
			this.MonsterId = MonsterId;
		}
	}
	public partial class TowerMonsterCfgCollection : CfgCollectionBase<TowerMonsterCfg>
	{
		private const string dataPath = "TowerMonster";
		private Dictionary<int, TowerMonsterCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TowerMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TowerMonsterCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TowerMonsterCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TowerMonsterCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TowerMonsterCfg GetDataById(int id)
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