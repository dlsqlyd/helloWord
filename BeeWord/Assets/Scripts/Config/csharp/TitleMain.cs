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
	public class TitleMainCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "titleType")]
		public int TitleType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "titleAttri")]
		public List<Attribute> TitleAttri { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "titleQlt")]
		public int TitleQlt { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "titleTime")]
		public int TitleTime { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "titleRewardIcon")]
		public string TitleRewardIcon { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "titleSort")]
		public int TitleSort { get; private set; }

		public TitleMainCfg()
		{
		}

		[SerializationConstructor]
		public TitleMainCfg(int Id, int TitleType, List<Attribute> TitleAttri, int TitleQlt, int TitleTime, string TitleRewardIcon, int TitleSort)
		{
			this.Id = Id;
			this.TitleType = TitleType;
			this.TitleAttri = TitleAttri;
			this.TitleQlt = TitleQlt;
			this.TitleTime = TitleTime;
			this.TitleRewardIcon = TitleRewardIcon;
			this.TitleSort = TitleSort;
		}
	}
	public partial class TitleMainCfgCollection : CfgCollectionBase<TitleMainCfg>
	{
		private const string dataPath = "TitleMain";
		private Dictionary<int, TitleMainCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TitleMainCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMainCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TitleMainCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TitleMainCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TitleMainCfg GetDataById(int id)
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