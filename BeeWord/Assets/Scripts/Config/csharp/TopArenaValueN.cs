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
	public class TopArenaValueNCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "Score")]
		public List<int> Score { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "valueK")]
		public int ValueK { get; private set; }

		public TopArenaValueNCfg()
		{
		}

		[SerializationConstructor]
		public TopArenaValueNCfg(int Id, List<int> Score, int ValueK)
		{
			this.Id = Id;
			this.Score = Score;
			this.ValueK = ValueK;
		}
	}
	public partial class TopArenaValueNCfgCollection : CfgCollectionBase<TopArenaValueNCfg>
	{
		private const string dataPath = "TopArenaValueN";
		private Dictionary<int, TopArenaValueNCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TopArenaValueNCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaValueNCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TopArenaValueNCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TopArenaValueNCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TopArenaValueNCfg GetDataById(int id)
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