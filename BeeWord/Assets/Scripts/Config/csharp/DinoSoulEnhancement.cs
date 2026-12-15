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
	public class DinoSoulEnhancementCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "reinforce")]
		public List<int> Reinforce { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "enhanceAttri")]
		public List<int> EnhanceAttri { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "limit")]
		public List<int> Limit { get; private set; }

		public DinoSoulEnhancementCfg()
		{
		}

		[SerializationConstructor]
		public DinoSoulEnhancementCfg(int Id, List<int> Reinforce, List<int> EnhanceAttri, List<int> Limit)
		{
			this.Id = Id;
			this.Reinforce = Reinforce;
			this.EnhanceAttri = EnhanceAttri;
			this.Limit = Limit;
		}
	}
	public partial class DinoSoulEnhancementCfgCollection : CfgCollectionBase<DinoSoulEnhancementCfg>
	{
		private const string dataPath = "DinoSoulEnhancement";
		private Dictionary<int, DinoSoulEnhancementCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<DinoSoulEnhancementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DinoSoulEnhancementCfg>();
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

			var config = await DataTableManager.LoadTableAsync<DinoSoulEnhancementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DinoSoulEnhancementCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public DinoSoulEnhancementCfg GetDataById(int id)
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