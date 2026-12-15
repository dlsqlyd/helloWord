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
	public class SubmarineLevelCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "quality")]
		public List<int> Quality { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "probability")]
		public List<int> Probability { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "consumeNum")]
		public List<Consume> ConsumeNum { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "consumeTime")]
		public int ConsumeTime { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "adTime")]
		public int AdTime { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "adTimeCD")]
		public int AdTimeCD { get; private set; }

		public SubmarineLevelCfg()
		{
		}

		[SerializationConstructor]
		public SubmarineLevelCfg(int Id, List<int> Quality, List<int> Probability, List<Consume> ConsumeNum, int ConsumeTime, int AdTime, int AdTimeCD)
		{
			this.Id = Id;
			this.Quality = Quality;
			this.Probability = Probability;
			this.ConsumeNum = ConsumeNum;
			this.ConsumeTime = ConsumeTime;
			this.AdTime = AdTime;
			this.AdTimeCD = AdTimeCD;
		}
	}
	public partial class SubmarineLevelCfgCollection : CfgCollectionBase<SubmarineLevelCfg>
	{
		private const string dataPath = "SubmarineLevel";
		private Dictionary<int, SubmarineLevelCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SubmarineLevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SubmarineLevelCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SubmarineLevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SubmarineLevelCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SubmarineLevelCfg GetDataById(int id)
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