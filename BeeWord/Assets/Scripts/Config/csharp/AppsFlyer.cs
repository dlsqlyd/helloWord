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
	public class AppsFlyerCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "qlt")]
		public string Qlt { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "condition")]
		public int Condition { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "tips2")]
		public string Tips2 { get; private set; }

		public AppsFlyerCfg()
		{
		}

		[SerializationConstructor]
		public AppsFlyerCfg(int Id, int Type, string Qlt, string Name, int Condition, string Tips2)
		{
			this.Id = Id;
			this.Type = Type;
			this.Qlt = Qlt;
			this.Name = Name;
			this.Condition = Condition;
			this.Tips2 = Tips2;
		}
	}
	public partial class AppsFlyerCfgCollection : CfgCollectionBase<AppsFlyerCfg>
	{
		private const string dataPath = "AppsFlyer";
		private Dictionary<int, AppsFlyerCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<AppsFlyerCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AppsFlyerCfg>();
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

			var config = await DataTableManager.LoadTableAsync<AppsFlyerCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, AppsFlyerCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public AppsFlyerCfg GetDataById(int id)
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