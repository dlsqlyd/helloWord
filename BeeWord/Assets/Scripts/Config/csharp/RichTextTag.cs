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
	public class RichTextTagCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "des")]
		public string Des { get; private set; }

		public RichTextTagCfg()
		{
		}

		[SerializationConstructor]
		public RichTextTagCfg(int Id, string Des)
		{
			this.Id = Id;
			this.Des = Des;
		}
	}
	public partial class RichTextTagCfgCollection : CfgCollectionBase<RichTextTagCfg>
	{
		private const string dataPath = "RichTextTag";
		private Dictionary<int, RichTextTagCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<RichTextTagCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, RichTextTagCfg>();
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

			var config = await DataTableManager.LoadTableAsync<RichTextTagCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, RichTextTagCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public RichTextTagCfg GetDataById(int id)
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