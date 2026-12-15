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
	public class GuildIconCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "headIcon")]
		public string HeadIcon { get; private set; }

		public GuildIconCfg()
		{
		}

		[SerializationConstructor]
		public GuildIconCfg(int Id, int Type, string HeadIcon)
		{
			this.Id = Id;
			this.Type = Type;
			this.HeadIcon = HeadIcon;
		}
	}
	public partial class GuildIconCfgCollection : CfgCollectionBase<GuildIconCfg>
	{
		private const string dataPath = "GuildIcon";
		private Dictionary<int, GuildIconCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildIconCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildIconCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GuildIconCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildIconCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GuildIconCfg GetDataById(int id)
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