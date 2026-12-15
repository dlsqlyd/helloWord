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
	public class EnhancementCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "reinforce")]
		public List<int> Reinforce { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "breakthrough")]
		public List<int> Breakthrough { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "enhanceAttri")]
		public List<List<int>> EnhanceAttri { get; private set; }

		public EnhancementCfg()
		{
		}

		[SerializationConstructor]
		public EnhancementCfg(int Id, List<int> Reinforce, List<int> Breakthrough, List<List<int>> EnhanceAttri)
		{
			this.Id = Id;
			this.Reinforce = Reinforce;
			this.Breakthrough = Breakthrough;
			this.EnhanceAttri = EnhanceAttri;
		}
	}
	public partial class EnhancementCfgCollection : CfgCollectionBase<EnhancementCfg>
	{
		private const string dataPath = "Enhancement";
		private Dictionary<int, EnhancementCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EnhancementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EnhancementCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EnhancementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EnhancementCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EnhancementCfg GetDataById(int id)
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