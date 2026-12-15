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
	public class TalentTreeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "nees")]
		public int Nees { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "allNeed")]
		public int AllNeed { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "pointNum")]
		public int PointNum { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "pointNumSum")]
		public int PointNumSum { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "treeAttribute")]
		public List<int> TreeAttribute { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "treeGrowth")]
		public List<int> TreeGrowth { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "treeGrowthAttri")]
		public List<int> TreeGrowthAttri { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "treeGrowthAttriAll")]
		public List<int> TreeGrowthAttriAll { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "treeGrowthConsume")]
		public List<int> TreeGrowthConsume { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "treeGrowthTitle")]
		public List<Reward> TreeGrowthTitle { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "idleShow")]
		public string IdleShow { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "growShow")]
		public string GrowShow { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "feedShow")]
		public string FeedShow { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "growEffect")]
		public int GrowEffect { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "feedEffect")]
		public int FeedEffect { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "treeGrowthPic")]
		public string TreeGrowthPic { get; private set; }

		public TalentTreeCfg()
		{
		}

		[SerializationConstructor]
		public TalentTreeCfg(int Id, int Nees, int AllNeed, int PointNum, int PointNumSum, List<int> TreeAttribute, List<int> TreeGrowth, List<int> TreeGrowthAttri, List<int> TreeGrowthAttriAll, List<int> TreeGrowthConsume, List<Reward> TreeGrowthTitle, string IdleShow, string GrowShow, string FeedShow, int GrowEffect, int FeedEffect, string TreeGrowthPic)
		{
			this.Id = Id;
			this.Nees = Nees;
			this.AllNeed = AllNeed;
			this.PointNum = PointNum;
			this.PointNumSum = PointNumSum;
			this.TreeAttribute = TreeAttribute;
			this.TreeGrowth = TreeGrowth;
			this.TreeGrowthAttri = TreeGrowthAttri;
			this.TreeGrowthAttriAll = TreeGrowthAttriAll;
			this.TreeGrowthConsume = TreeGrowthConsume;
			this.TreeGrowthTitle = TreeGrowthTitle;
			this.IdleShow = IdleShow;
			this.GrowShow = GrowShow;
			this.FeedShow = FeedShow;
			this.GrowEffect = GrowEffect;
			this.FeedEffect = FeedEffect;
			this.TreeGrowthPic = TreeGrowthPic;
		}
	}
	public partial class TalentTreeCfgCollection : CfgCollectionBase<TalentTreeCfg>
	{
		private const string dataPath = "TalentTree";
		private Dictionary<int, TalentTreeCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<TalentTreeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TalentTreeCfg>();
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

			var config = await DataTableManager.LoadTableAsync<TalentTreeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, TalentTreeCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public TalentTreeCfg GetDataById(int id)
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