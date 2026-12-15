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
	public class DinoSoulCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "suit")]
		public int Suit { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "suitLine")]
		public int SuitLine { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "baseAtt")]
		public int BaseAtt { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "baseAttValue")]
		public List<int> BaseAttValue { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "adjAttNum")]
		public int AdjAttNum { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "adjAtt")]
		public List<int> AdjAtt { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "skill")]
		public List<int> Skill { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "RefineAtt")]
		public List<int> RefineAtt { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "RefineLimit")]
		public int RefineLimit { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "sale")]
		public List<Reward> Sale { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "fistReward")]
		public List<Reward> FistReward { get; private set; }

		public DinoSoulCfg()
		{
		}

		[SerializationConstructor]
		public DinoSoulCfg(int Id, int Suit, int SuitLine, int Type, int Qlt, int BaseAtt, List<int> BaseAttValue, int AdjAttNum, List<int> AdjAtt, List<int> Skill, List<int> RefineAtt, int RefineLimit, List<Reward> Sale, string Icon, List<Reward> FistReward)
		{
			this.Id = Id;
			this.Suit = Suit;
			this.SuitLine = SuitLine;
			this.Type = Type;
			this.Qlt = Qlt;
			this.BaseAtt = BaseAtt;
			this.BaseAttValue = BaseAttValue;
			this.AdjAttNum = AdjAttNum;
			this.AdjAtt = AdjAtt;
			this.Skill = Skill;
			this.RefineAtt = RefineAtt;
			this.RefineLimit = RefineLimit;
			this.Sale = Sale;
			this.Icon = Icon;
			this.FistReward = FistReward;
		}
	}
	public partial class DinoSoulCfgCollection : CfgCollectionBase<DinoSoulCfg>
	{
		private const string dataPath = "DinoSoul";
		private Dictionary<int, DinoSoulCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<DinoSoulCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DinoSoulCfg>();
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

			var config = await DataTableManager.LoadTableAsync<DinoSoulCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, DinoSoulCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public DinoSoulCfg GetDataById(int id)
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