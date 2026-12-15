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
	public class HuntProductsCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "huntType")]
		public int HuntType { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "quality")]
		public int Quality { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "decompose")]
		public List<Reward> Decompose { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		public HuntProductsCfg()
		{
		}

		[SerializationConstructor]
		public HuntProductsCfg(int Id, int Type, int HuntType, int Quality, List<Reward> Decompose, string Icon)
		{
			this.Id = Id;
			this.Type = Type;
			this.HuntType = HuntType;
			this.Quality = Quality;
			this.Decompose = Decompose;
			this.Icon = Icon;
		}
	}
	public partial class HuntProductsCfgCollection : CfgCollectionBase<HuntProductsCfg>
	{
		private const string dataPath = "HuntProducts";
		private Dictionary<int, HuntProductsCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<HuntProductsCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntProductsCfg>();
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

			var config = await DataTableManager.LoadTableAsync<HuntProductsCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HuntProductsCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HuntProductsCfg GetDataById(int id)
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