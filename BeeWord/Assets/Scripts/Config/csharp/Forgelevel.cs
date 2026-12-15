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
	public class ForgelevelCfg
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
		public int ConsumeNum { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "consumeTime")]
		public int ConsumeTime { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "adTime")]
		public int AdTime { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "helpTime")]
		public int HelpTime { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "show")]
		public string Show { get; private set; }

		public ForgelevelCfg()
		{
		}

		[SerializationConstructor]
		public ForgelevelCfg(int Id, List<int> Quality, List<int> Probability, int ConsumeNum, int ConsumeTime, int AdTime, int HelpTime, string Show)
		{
			this.Id = Id;
			this.Quality = Quality;
			this.Probability = Probability;
			this.ConsumeNum = ConsumeNum;
			this.ConsumeTime = ConsumeTime;
			this.AdTime = AdTime;
			this.HelpTime = HelpTime;
			this.Show = Show;
		}
	}
	public partial class ForgelevelCfgCollection : CfgCollectionBase<ForgelevelCfg>
	{
		private const string dataPath = "Forgelevel";
		private Dictionary<int, ForgelevelCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ForgelevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ForgelevelCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ForgelevelCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ForgelevelCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ForgelevelCfg GetDataById(int id)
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