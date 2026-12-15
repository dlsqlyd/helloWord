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
	public class FossilBookCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "level")]
		public List<int> Level { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "FossilId")]
		public List<int> FossilId { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "equalLevel")]
		public List<int> EqualLevel { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "attributeValue")]
		public List<int> AttributeValue { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "attributes")]
		public List<List<int>> Attributes { get; private set; }

		public FossilBookCfg()
		{
		}

		[SerializationConstructor]
		public FossilBookCfg(int Id, string Name, List<int> Level, List<int> FossilId, List<int> EqualLevel, List<int> AttributeValue, List<List<int>> Attributes)
		{
			this.Id = Id;
			this.Name = Name;
			this.Level = Level;
			this.FossilId = FossilId;
			this.EqualLevel = EqualLevel;
			this.AttributeValue = AttributeValue;
			this.Attributes = Attributes;
		}
	}
	public partial class FossilBookCfgCollection : CfgCollectionBase<FossilBookCfg>
	{
		private const string dataPath = "FossilBook";
		private Dictionary<int, FossilBookCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<FossilBookCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, FossilBookCfg>();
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

			var config = await DataTableManager.LoadTableAsync<FossilBookCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, FossilBookCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public FossilBookCfg GetDataById(int id)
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