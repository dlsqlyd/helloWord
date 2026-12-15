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
	public class HuntProductsLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "desc")]
		public string Desc { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "title")]
		public string Title { get; private set; }

		public HuntProductsLanguageCfg()
		{
		}

		[SerializationConstructor]
		public HuntProductsLanguageCfg(int Id, string Desc, string Title)
		{
			this.Id = Id;
			this.Desc = Desc;
			this.Title = Title;
		}
	}
	public partial class HuntProductsLanguageCfgCollection : LocalizeCollectionBase<HuntProductsLanguageCfg>
	{
		private const string dataPath = "strings/{0}/HuntProductsLanguage";
		private Dictionary<int, HuntProductsLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<HuntProductsLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntProductsLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<HuntProductsLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntProductsLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HuntProductsLanguageCfg GetDataById(int id)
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