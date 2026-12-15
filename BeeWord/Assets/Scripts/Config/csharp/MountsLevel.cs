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
	public class MountsLevelCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "strengthCost")]
		public List<Consume> StrengthCost { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "strengthAttri")]
		public List<Attribute> StrengthAttri { get; private set; }

		public MountsLevelCfg()
		{
		}

		[SerializationConstructor]
		public MountsLevelCfg(int Id, List<Consume> StrengthCost, List<Attribute> StrengthAttri)
		{
			this.Id = Id;
			this.StrengthCost = StrengthCost;
			this.StrengthAttri = StrengthAttri;
		}
	}
	public partial class MountsLevelCfgCollection : CfgCollectionBase<MountsLevelCfg>
	{
		private const string dataPath = "MountsLevel";
		private Dictionary<int, MountsLevelCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<MountsLevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MountsLevelCfg>();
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

			var config = await DataTableManager.LoadTableAsync<MountsLevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MountsLevelCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public MountsLevelCfg GetDataById(int id)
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