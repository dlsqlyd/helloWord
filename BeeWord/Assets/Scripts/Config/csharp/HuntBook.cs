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
	public class HuntBookCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "bookBelong")]
		public int BookBelong { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "bookInclude")]
		public List<int> BookInclude { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "attributes")]
		public List<Attribute> Attributes { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "bookShow")]
		public string BookShow { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "bookName")]
		public string BookName { get; private set; }

		public HuntBookCfg()
		{
		}

		[SerializationConstructor]
		public HuntBookCfg(int Id, int BookBelong, List<int> BookInclude, List<Attribute> Attributes, string BookShow, string BookName)
		{
			this.Id = Id;
			this.BookBelong = BookBelong;
			this.BookInclude = BookInclude;
			this.Attributes = Attributes;
			this.BookShow = BookShow;
			this.BookName = BookName;
		}
	}
	public partial class HuntBookCfgCollection : CfgCollectionBase<HuntBookCfg>
	{
		private const string dataPath = "HuntBook";
		private Dictionary<int, HuntBookCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<HuntBookCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntBookCfg>();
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

			var config = await DataTableManager.LoadTableAsync<HuntBookCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntBookCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HuntBookCfg GetDataById(int id)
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