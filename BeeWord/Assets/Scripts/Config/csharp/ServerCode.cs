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
	public class ServerCodeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "globalId")]
		public string GlobalId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "showType")]
		public int ShowType { get; private set; }

		public ServerCodeCfg()
		{
		}

		[SerializationConstructor]
		public ServerCodeCfg(int Id, string GlobalId, int ShowType)
		{
			this.Id = Id;
			this.GlobalId = GlobalId;
			this.ShowType = ShowType;
		}
	}
	public partial class ServerCodeCfgCollection : CfgCollectionBase<ServerCodeCfg>
	{
		private const string dataPath = "ServerCode";
		private Dictionary<int, ServerCodeCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ServerCodeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ServerCodeCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ServerCodeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ServerCodeCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ServerCodeCfg GetDataById(int id)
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