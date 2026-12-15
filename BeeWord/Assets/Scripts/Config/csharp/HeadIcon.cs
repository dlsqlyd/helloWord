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
	public class HeadIconCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "heroId")]
		public int HeroId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "headIcon")]
		public string HeadIcon { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "headIcon2")]
		public string HeadIcon2 { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "AvatarType")]
		public int AvatarType { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "headTime")]
		public int HeadTime { get; private set; }

		public HeadIconCfg()
		{
		}

		[SerializationConstructor]
		public HeadIconCfg(int Id, int HeroId, string HeadIcon, string HeadIcon2, int AvatarType, int HeadTime)
		{
			this.Id = Id;
			this.HeroId = HeroId;
			this.HeadIcon = HeadIcon;
			this.HeadIcon2 = HeadIcon2;
			this.AvatarType = AvatarType;
			this.HeadTime = HeadTime;
		}
	}
	public partial class HeadIconCfgCollection : CfgCollectionBase<HeadIconCfg>
	{
		private const string dataPath = "HeadIcon";
		private Dictionary<int, HeadIconCfg> idMapItems;
		private Dictionary<int, List<HeadIconCfg>> heroIdMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<HeadIconCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HeadIconCfg>();
			heroIdMapItems = new Dictionary<int, List<HeadIconCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(heroIdMapItems, item.HeroId, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<HeadIconCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HeadIconCfg>();
			heroIdMapItems = new Dictionary<int, List<HeadIconCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(heroIdMapItems, item.HeroId, item);
			}

			loaded = true;
		}

		public HeadIconCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<HeadIconCfg> GetDataByHeroId(int heroId)
		{
			Load();

			if(!heroIdMapItems.TryGetValue(heroId, out var itemList))
			{
				return null;
			}
			return itemList;
		}

	}
}