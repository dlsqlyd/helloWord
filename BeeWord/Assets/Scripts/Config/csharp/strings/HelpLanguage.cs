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
	public class HelpLanguageCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "Text")]
		public string Text { get; private set; }

		public HelpLanguageCfg()
		{
		}

		[SerializationConstructor]
		public HelpLanguageCfg(int Id, string Text)
		{
			this.Id = Id;
			this.Text = Text;
		}
	}
	public partial class HelpLanguageCfgCollection : LocalizeCollectionBase<HelpLanguageCfg>
	{
		private const string dataPath = "strings/{0}/HelpLanguage";
		private Dictionary<int, HelpLanguageCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadLocalizeTable<HelpLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HelpLanguageCfg>();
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

			var config = await DataTableManager.LoadLocalizeTableAsync<HelpLanguageCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HelpLanguageCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HelpLanguageCfg GetDataById(int id)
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