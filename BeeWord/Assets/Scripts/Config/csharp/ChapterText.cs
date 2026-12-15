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
	public class ChapterTextCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "pic")]
		public List<string> Pic { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "textId")]
		public List<int> TextId { get; private set; }

		public ChapterTextCfg()
		{
		}

		[SerializationConstructor]
		public ChapterTextCfg(int Id, List<string> Pic, List<int> TextId)
		{
			this.Id = Id;
			this.Pic = Pic;
			this.TextId = TextId;
		}
	}
	public partial class ChapterTextCfgCollection : CfgCollectionBase<ChapterTextCfg>
	{
		private const string dataPath = "ChapterText";
		private Dictionary<int, ChapterTextCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ChapterTextCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChapterTextCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ChapterTextCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ChapterTextCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ChapterTextCfg GetDataById(int id)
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