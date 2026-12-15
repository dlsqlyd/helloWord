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
	public class FunctionOpenCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "stage")]
		public int Stage { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "page")]
		public int Page { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "mainTask")]
		public int MainTask { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "forgeLevel")]
		public int ForgeLevel { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "level")]
		public int Level { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "openReward")]
		public List<Reward> OpenReward { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "previewReward")]
		public List<Reward> PreviewReward { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "previewSequence")]
		public int PreviewSequence { get; private set; }

		public FunctionOpenCfg()
		{
		}

		[SerializationConstructor]
		public FunctionOpenCfg(int Id, int Stage, int Page, string Icon, int MainTask, int ForgeLevel, int Level, List<Reward> OpenReward, List<Reward> PreviewReward, int PreviewSequence)
		{
			this.Id = Id;
			this.Stage = Stage;
			this.Page = Page;
			this.Icon = Icon;
			this.MainTask = MainTask;
			this.ForgeLevel = ForgeLevel;
			this.Level = Level;
			this.OpenReward = OpenReward;
			this.PreviewReward = PreviewReward;
			this.PreviewSequence = PreviewSequence;
		}
	}
	public partial class FunctionOpenCfgCollection : CfgCollectionBase<FunctionOpenCfg>
	{
		private const string dataPath = "FunctionOpen";
		private Dictionary<int, FunctionOpenCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<FunctionOpenCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, FunctionOpenCfg>();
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

			var config = await DataTableManager.LoadTableAsync<FunctionOpenCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, FunctionOpenCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public FunctionOpenCfg GetDataById(int id)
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