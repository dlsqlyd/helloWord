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
	public class BattleBaseScoreValueNCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "down")]
		public int Down { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "top")]
		public int Top { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "valueN")]
		public int ValueN { get; private set; }

		public BattleBaseScoreValueNCfg()
		{
		}

		[SerializationConstructor]
		public BattleBaseScoreValueNCfg(int Id, int Down, int Top, int ValueN)
		{
			this.Id = Id;
			this.Down = Down;
			this.Top = Top;
			this.ValueN = ValueN;
		}
	}
	public partial class BattleBaseScoreValueNCfgCollection : CfgCollectionBase<BattleBaseScoreValueNCfg>
	{
		private const string dataPath = "BattleBaseScoreValueN";
		private Dictionary<int, BattleBaseScoreValueNCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<BattleBaseScoreValueNCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseScoreValueNCfg>();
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

			var config = await DataTableManager.LoadTableAsync<BattleBaseScoreValueNCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, BattleBaseScoreValueNCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public BattleBaseScoreValueNCfg GetDataById(int id)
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