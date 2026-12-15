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
	public class HuntGachaCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "weights")]
		public int Weights { get; private set; }

		public HuntGachaCfg()
		{
		}

		[SerializationConstructor]
		public HuntGachaCfg(int Id, int Type, int Weights)
		{
			this.Id = Id;
			this.Type = Type;
			this.Weights = Weights;
		}
	}
	public partial class HuntGachaCfgCollection : CfgCollectionBase<HuntGachaCfg>
	{
		private const string dataPath = "HuntGacha";
		private Dictionary<int, HuntGachaCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<HuntGachaCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntGachaCfg>();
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

			var config = await DataTableManager.LoadTableAsync<HuntGachaCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntGachaCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HuntGachaCfg GetDataById(int id)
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