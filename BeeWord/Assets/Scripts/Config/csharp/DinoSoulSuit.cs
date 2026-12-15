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
	public class DinoSoulSuitCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "suitCoop")]
		public List<List<int>> SuitCoop { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "suitAtt")]
		public List<List<int>> SuitAtt { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		public DinoSoulSuitCfg()
		{
		}

		[SerializationConstructor]
		public DinoSoulSuitCfg(int Id, List<List<int>> SuitCoop, List<List<int>> SuitAtt, string Icon)
		{
			this.Id = Id;
			this.SuitCoop = SuitCoop;
			this.SuitAtt = SuitAtt;
			this.Icon = Icon;
		}
	}
	public partial class DinoSoulSuitCfgCollection : CfgCollectionBase<DinoSoulSuitCfg>
	{
		private const string dataPath = "DinoSoulSuit";
		private Dictionary<int, DinoSoulSuitCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<DinoSoulSuitCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DinoSoulSuitCfg>();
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

			var config = await DataTableManager.LoadTableAsync<DinoSoulSuitCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DinoSoulSuitCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public DinoSoulSuitCfg GetDataById(int id)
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