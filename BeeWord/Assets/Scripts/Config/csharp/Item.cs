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
	public class ItemCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "showType")]
		public int ShowType { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "recovery")]
		public int Recovery { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "use")]
		public List<Reward> Use { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "heroId")]
		public int HeroId { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "choiceChest")]
		public int ChoiceChest { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "randomChest")]
		public int RandomChest { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "bapType")]
		public int BapType { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "getway")]
		public List<int> Getway { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "taskGo")]
		public List<int> TaskGo { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "page")]
		public int Page { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "max")]
		public int Max { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "dropitem")]
		public int Dropitem { get; private set; }

		public ItemCfg()
		{
		}

		[SerializationConstructor]
		public ItemCfg(int Id, int ShowType, int Qlt, int Recovery, List<Reward> Use, string Icon, int HeroId, int ChoiceChest, int RandomChest, int BapType, List<int> Getway, List<int> TaskGo, int Page, int Max, int Dropitem)
		{
			this.Id = Id;
			this.ShowType = ShowType;
			this.Qlt = Qlt;
			this.Recovery = Recovery;
			this.Use = Use;
			this.Icon = Icon;
			this.HeroId = HeroId;
			this.ChoiceChest = ChoiceChest;
			this.RandomChest = RandomChest;
			this.BapType = BapType;
			this.Getway = Getway;
			this.TaskGo = TaskGo;
			this.Page = Page;
			this.Max = Max;
			this.Dropitem = Dropitem;
		}
	}
	public partial class ItemCfgCollection : CfgCollectionBase<ItemCfg>
	{
		private const string dataPath = "Item";
		private Dictionary<int, ItemCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ItemCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ItemCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ItemCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ItemCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ItemCfg GetDataById(int id)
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