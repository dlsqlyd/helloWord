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
	public class ConstCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "attrib")]
		public string Attrib { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "value")]
		public int Value { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "valueList")]
		public List<int> ValueList { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "valueList2")]
		public List<List<int>> ValueList2 { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "valueString")]
		public string ValueString { get; private set; }

		public ConstCfg()
		{
		}

		[SerializationConstructor]
		public ConstCfg(int Id, string Attrib, int Value, List<int> ValueList, List<List<int>> ValueList2, string ValueString)
		{
			this.Id = Id;
			this.Attrib = Attrib;
			this.Value = Value;
			this.ValueList = ValueList;
			this.ValueList2 = ValueList2;
			this.ValueString = ValueString;
		}
	}
	public partial class ConstCfgCollection : CfgCollectionBase<ConstCfg>
	{
		private const string dataPath = "Const";
		private Dictionary<int, ConstCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ConstCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ConstCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ConstCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ConstCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ConstCfg GetDataById(int id)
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