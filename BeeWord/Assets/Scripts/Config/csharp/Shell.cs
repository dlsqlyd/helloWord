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
	public class ShellCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "reward")]
		public int Reward { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "arrribute")]
		public List<Attribute> Arrribute { get; private set; }

		public ShellCfg()
		{
		}

		[SerializationConstructor]
		public ShellCfg(int Id, int Reward, List<Attribute> Arrribute)
		{
			this.Id = Id;
			this.Reward = Reward;
			this.Arrribute = Arrribute;
		}
	}
	public partial class ShellCfgCollection : CfgCollectionBase<ShellCfg>
	{
		private const string dataPath = "Shell";
		private Dictionary<int, ShellCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ShellCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ShellCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ShellCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ShellCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ShellCfg GetDataById(int id)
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