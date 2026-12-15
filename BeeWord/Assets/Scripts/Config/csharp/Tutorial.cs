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
	public class TutorialCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "guideTypeStr")]
		public string GuideTypeStr { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "guideDescribeStr")]
		public string GuideDescribeStr { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "guideConditionStr")]
		public string GuideConditionStr { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "guideType")]
		public int GuideType { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "firsId")]
		public int FirsId { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "condition")]
		public List<List<int>> Condition { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "isConditionAll")]
		public int IsConditionAll { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "isSave")]
		public int IsSave { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "delay")]
		public double Delay { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "triggerType")]
		public int TriggerType { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "triggerParam1")]
		public string TriggerParam1 { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "triggerParam2")]
		public string TriggerParam2 { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "extraParam")]
		public string ExtraParam { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "guideClickAll")]
		public int GuideClickAll { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "guideMaskShield")]
		public int GuideMaskShield { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "delayFinishTime")]
		public double DelayFinishTime { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "pauseBattle")]
		public int PauseBattle { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "resetGroup")]
		public int ResetGroup { get; private set; }

		[Key(19)]
		[JsonProperty(PropertyName = "uiPath")]
		public string UiPath { get; private set; }

		[Key(20)]
		[JsonProperty(PropertyName = "compentPath")]
		public string CompentPath { get; private set; }

		[Key(21)]
		[JsonProperty(PropertyName = "dragTargetCompentPath")]
		public string DragTargetCompentPath { get; private set; }

		[Key(22)]
		[JsonProperty(PropertyName = "guideFinger")]
		public int GuideFinger { get; private set; }

		[Key(23)]
		[JsonProperty(PropertyName = "guideTxt")]
		public int GuideTxt { get; private set; }

		[Key(24)]
		[JsonProperty(PropertyName = "guider")]
		public int Guider { get; private set; }

		[Key(25)]
		[JsonProperty(PropertyName = "guideMask")]
		public int GuideMask { get; private set; }

		[Key(26)]
		[JsonProperty(PropertyName = "guideMaskParam")]
		public List<int> GuideMaskParam { get; private set; }

		[Key(27)]
		[JsonProperty(PropertyName = "guideKuangType")]
		public int GuideKuangType { get; private set; }

		[Key(28)]
		[JsonProperty(PropertyName = "guideKuangParam")]
		public List<int> GuideKuangParam { get; private set; }

		[Key(29)]
		[JsonProperty(PropertyName = "guideFingerPos")]
		public List<int> GuideFingerPos { get; private set; }

		[Key(30)]
		[JsonProperty(PropertyName = "guideTxtAnchor")]
		public int GuideTxtAnchor { get; private set; }

		[Key(31)]
		[JsonProperty(PropertyName = "guideTxtPos")]
		public List<int> GuideTxtPos { get; private set; }

		[Key(32)]
		[JsonProperty(PropertyName = "guiderSpine")]
		public string GuiderSpine { get; private set; }

		[Key(33)]
		[JsonProperty(PropertyName = "guiderSkin")]
		public string GuiderSkin { get; private set; }

		[Key(34)]
		[JsonProperty(PropertyName = "guiderLocation")]
		public int GuiderLocation { get; private set; }

		public TutorialCfg()
		{
		}

		[SerializationConstructor]
		public TutorialCfg(int Id, string GuideTypeStr, string GuideDescribeStr, string GuideConditionStr, int GuideType, int FirsId, List<List<int>> Condition, int IsConditionAll, int IsSave, double Delay, int TriggerType, string TriggerParam1, string TriggerParam2, string ExtraParam, int GuideClickAll, int GuideMaskShield, double DelayFinishTime, int PauseBattle, int ResetGroup, string UiPath, string CompentPath, string DragTargetCompentPath, int GuideFinger, int GuideTxt, int Guider, int GuideMask, List<int> GuideMaskParam, int GuideKuangType, List<int> GuideKuangParam, List<int> GuideFingerPos, int GuideTxtAnchor, List<int> GuideTxtPos, string GuiderSpine, string GuiderSkin, int GuiderLocation)
		{
			this.Id = Id;
			this.GuideTypeStr = GuideTypeStr;
			this.GuideDescribeStr = GuideDescribeStr;
			this.GuideConditionStr = GuideConditionStr;
			this.GuideType = GuideType;
			this.FirsId = FirsId;
			this.Condition = Condition;
			this.IsConditionAll = IsConditionAll;
			this.IsSave = IsSave;
			this.Delay = Delay;
			this.TriggerType = TriggerType;
			this.TriggerParam1 = TriggerParam1;
			this.TriggerParam2 = TriggerParam2;
			this.ExtraParam = ExtraParam;
			this.GuideClickAll = GuideClickAll;
			this.GuideMaskShield = GuideMaskShield;
			this.DelayFinishTime = DelayFinishTime;
			this.PauseBattle = PauseBattle;
			this.ResetGroup = ResetGroup;
			this.UiPath = UiPath;
			this.CompentPath = CompentPath;
			this.DragTargetCompentPath = DragTargetCompentPath;
			this.GuideFinger = GuideFinger;
			this.GuideTxt = GuideTxt;
			this.Guider = Guider;
			this.GuideMask = GuideMask;
			this.GuideMaskParam = GuideMaskParam;
			this.GuideKuangType = GuideKuangType;
			this.GuideKuangParam = GuideKuangParam;
			this.GuideFingerPos = GuideFingerPos;
			this.GuideTxtAnchor = GuideTxtAnchor;
			this.GuideTxtPos = GuideTxtPos;
			this.GuiderSpine = GuiderSpine;
			this.GuiderSkin = GuiderSkin;
			this.GuiderLocation = GuiderLocation;
		}
	}
	public partial class TutorialCfgCollection : CfgCollectionBase<TutorialCfg>
	{
		private const string dataPath = "Tutorial";
		private Dictionary<int, TutorialCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TutorialCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TutorialCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TutorialCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TutorialCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TutorialCfg GetDataById(int id)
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