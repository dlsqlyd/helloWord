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
	public class EvolveCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "LevelCap")]
		public int LevelCap { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "title")]
		public int Title { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "eCriteria")]
		public List<int> ECriteria { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "BaseAtt")]
		public List<Attribute> BaseAtt { get; private set; }

		public EvolveCfg()
		{
		}

		[SerializationConstructor]
		public EvolveCfg(int Id, int LevelCap, int Title, List<int> ECriteria, List<Attribute> BaseAtt)
		{
			this.Id = Id;
			this.LevelCap = LevelCap;
			this.Title = Title;
			this.ECriteria = ECriteria;
			this.BaseAtt = BaseAtt;
		}
	}
	public partial class EvolveCfgCollection : CfgCollectionBase<EvolveCfg>
	{
		private const string dataPath = "Evolve";
		private Dictionary<int, EvolveCfg> idMapItems;
		private Dictionary<int, List<EvolveCfg>> titleMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EvolveCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EvolveCfg>();
			titleMapItems = new Dictionary<int, List<EvolveCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(titleMapItems, item.Title, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<EvolveCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EvolveCfg>();
			titleMapItems = new Dictionary<int, List<EvolveCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(titleMapItems, item.Title, item);
			}

			loaded = true;
		}

		public EvolveCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<EvolveCfg> GetDataByTitle(int title)
		{
			Load();

			if(!titleMapItems.TryGetValue(title, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}