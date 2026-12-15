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
	public class GetWaysCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "functionID")]
		public int FunctionID { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "functionParam")]
		public List<string> FunctionParam { get; private set; }

		public GetWaysCfg()
		{
		}

		[SerializationConstructor]
		public GetWaysCfg(int Id, int FunctionID, List<string> FunctionParam)
		{
			this.Id = Id;
			this.FunctionID = FunctionID;
			this.FunctionParam = FunctionParam;
		}
	}
	public partial class GetWaysCfgCollection : CfgCollectionBase<GetWaysCfg>
	{
		private const string dataPath = "GetWays";
		private Dictionary<int, GetWaysCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GetWaysCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GetWaysCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GetWaysCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GetWaysCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GetWaysCfg GetDataById(int id)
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