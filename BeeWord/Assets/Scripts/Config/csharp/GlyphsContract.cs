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
	public class GlyphsContractCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "group")]
		public int Group { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "glyphs")]
		public List<int> Glyphs { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "schedule")]
		public List<int> Schedule { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "AttributeId")]
		public List<int> AttributeId { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "AttributeValue")]
		public List<List<int>> AttributeValue { get; private set; }

		public GlyphsContractCfg()
		{
		}

		[SerializationConstructor]
		public GlyphsContractCfg(int Id, int Group, List<int> Glyphs, List<int> Schedule, List<int> AttributeId, List<List<int>> AttributeValue)
		{
			this.Id = Id;
			this.Group = Group;
			this.Glyphs = Glyphs;
			this.Schedule = Schedule;
			this.AttributeId = AttributeId;
			this.AttributeValue = AttributeValue;
		}
	}
	public partial class GlyphsContractCfgCollection : CfgCollectionBase<GlyphsContractCfg>
	{
		private const string dataPath = "GlyphsContract";
		private Dictionary<int, GlyphsContractCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GlyphsContractCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GlyphsContractCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GlyphsContractCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GlyphsContractCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GlyphsContractCfg GetDataById(int id)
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