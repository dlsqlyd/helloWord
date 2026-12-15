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
	public class GlyphsSummonCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "reward")]
		public int Reward { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "weight")]
		public int Weight { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "guarantee")]
		public int Guarantee { get; private set; }

		public GlyphsSummonCfg()
		{
		}

		[SerializationConstructor]
		public GlyphsSummonCfg(int Id, int Reward, int Weight, int Guarantee)
		{
			this.Id = Id;
			this.Reward = Reward;
			this.Weight = Weight;
			this.Guarantee = Guarantee;
		}
	}
	public partial class GlyphsSummonCfgCollection : CfgCollectionBase<GlyphsSummonCfg>
	{
		private const string dataPath = "GlyphsSummon";
		private Dictionary<int, GlyphsSummonCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GlyphsSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GlyphsSummonCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GlyphsSummonCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GlyphsSummonCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GlyphsSummonCfg GetDataById(int id)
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