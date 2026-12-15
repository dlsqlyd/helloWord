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
	public class EquipFashionlibraryCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "lv")]
		public int Lv { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "position")]
		public int Position { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "library")]
		public List<List<BasicProp>> Library { get; private set; }

		public EquipFashionlibraryCfg()
		{
		}

		[SerializationConstructor]
		public EquipFashionlibraryCfg(int Id, int Lv, int Position, List<List<BasicProp>> Library)
		{
			this.Id = Id;
			this.Lv = Lv;
			this.Position = Position;
			this.Library = Library;
		}
	}
	public partial class EquipFashionlibraryCfgCollection : CfgCollectionBase<EquipFashionlibraryCfg>
	{
		private const string dataPath = "EquipFashionlibrary";
		private Dictionary<int, EquipFashionlibraryCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipFashionlibraryCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipFashionlibraryCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EquipFashionlibraryCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipFashionlibraryCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EquipFashionlibraryCfg GetDataById(int id)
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