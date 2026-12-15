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
	public class ActivityFirstChargeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "frontRecharge")]
		public int FrontRecharge { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<List<Reward>> Reward { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "showSpine")]
		public int ShowSpine { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "showSkill")]
		public int ShowSkill { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "showWord")]
		public string ShowWord { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "showWord1")]
		public string ShowWord1 { get; private set; }

		public ActivityFirstChargeCfg()
		{
		}

		[SerializationConstructor]
		public ActivityFirstChargeCfg(int Id, int FrontRecharge, List<List<Reward>> Reward, int ShowSpine, int ShowSkill, string ShowWord, string ShowWord1)
		{
			this.Id = Id;
			this.FrontRecharge = FrontRecharge;
			this.Reward = Reward;
			this.ShowSpine = ShowSpine;
			this.ShowSkill = ShowSkill;
			this.ShowWord = ShowWord;
			this.ShowWord1 = ShowWord1;
		}
	}
	public partial class ActivityFirstChargeCfgCollection : CfgCollectionBase<ActivityFirstChargeCfg>
	{
		private const string dataPath = "ActivityFirstCharge";
		private Dictionary<int, ActivityFirstChargeCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActivityFirstChargeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityFirstChargeCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActivityFirstChargeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActivityFirstChargeCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActivityFirstChargeCfg GetDataById(int id)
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