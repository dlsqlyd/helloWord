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
	public class MountsCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "mountsQut")]
		public int MountsQut { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "unlockCondition")]
		public List<Consume> UnlockCondition { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "unlockCondition2")]
		public int UnlockCondition2 { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "unlockCondition3")]
		public int UnlockCondition3 { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "addAttri")]
		public List<Attribute> AddAttri { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "mountsGet")]
		public string MountsGet { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "mountsPic")]
		public string MountsPic { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "mountsSpine")]
		public string MountsSpine { get; private set; }

		public MountsCfg()
		{
		}

		[SerializationConstructor]
		public MountsCfg(int Id, int MountsQut, List<Consume> UnlockCondition, int UnlockCondition2, int UnlockCondition3, List<Attribute> AddAttri, string MountsGet, string MountsPic, string MountsSpine)
		{
			this.Id = Id;
			this.MountsQut = MountsQut;
			this.UnlockCondition = UnlockCondition;
			this.UnlockCondition2 = UnlockCondition2;
			this.UnlockCondition3 = UnlockCondition3;
			this.AddAttri = AddAttri;
			this.MountsGet = MountsGet;
			this.MountsPic = MountsPic;
			this.MountsSpine = MountsSpine;
		}
	}
	public partial class MountsCfgCollection : CfgCollectionBase<MountsCfg>
	{
		private const string dataPath = "Mounts";
		private Dictionary<int, MountsCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<MountsCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MountsCfg>();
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

			var config = await DataTableManager.LoadTableAsync<MountsCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, MountsCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public MountsCfg GetDataById(int id)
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