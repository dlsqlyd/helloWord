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
	public class EvolveTaskCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "otype")]
		public int Otype { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "save")]
		public int Save { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "oNumber")]
		public int ONumber { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "reward")]
		public List<Reward> Reward { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "taskGuide")]
		public int TaskGuide { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "taskLanguage")]
		public string TaskLanguage { get; private set; }

		public EvolveTaskCfg()
		{
		}

		[SerializationConstructor]
		public EvolveTaskCfg(int Id, int Otype, int Save, int ONumber, List<Reward> Reward, int TaskGuide, string TaskLanguage)
		{
			this.Id = Id;
			this.Otype = Otype;
			this.Save = Save;
			this.ONumber = ONumber;
			this.Reward = Reward;
			this.TaskGuide = TaskGuide;
			this.TaskLanguage = TaskLanguage;
		}
	}
	public partial class EvolveTaskCfgCollection : CfgCollectionBase<EvolveTaskCfg>
	{
		private const string dataPath = "EvolveTask";
		private Dictionary<int, EvolveTaskCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EvolveTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EvolveTaskCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EvolveTaskCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EvolveTaskCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EvolveTaskCfg GetDataById(int id)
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