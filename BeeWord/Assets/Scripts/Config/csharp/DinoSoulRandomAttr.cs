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
	public class DinoSoulRandomAttrCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "randomAttr")]
		public List<List<int>> RandomAttr { get; private set; }

		public DinoSoulRandomAttrCfg()
		{
		}

		[SerializationConstructor]
		public DinoSoulRandomAttrCfg(int Id, List<List<int>> RandomAttr)
		{
			this.Id = Id;
			this.RandomAttr = RandomAttr;
		}
	}
	public partial class DinoSoulRandomAttrCfgCollection : CfgCollectionBase<DinoSoulRandomAttrCfg>
	{
		private const string dataPath = "DinoSoulRandomAttr";
		private Dictionary<int, DinoSoulRandomAttrCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<DinoSoulRandomAttrCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DinoSoulRandomAttrCfg>();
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

			var config = await DataTableManager.LoadTableAsync<DinoSoulRandomAttrCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DinoSoulRandomAttrCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public DinoSoulRandomAttrCfg GetDataById(int id)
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