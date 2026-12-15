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
	public class ActNoviceLoginCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "Reward")]
		public List<Reward> Reward { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "text")]
		public string Text { get; private set; }

		public ActNoviceLoginCfg()
		{
		}

		[SerializationConstructor]
		public ActNoviceLoginCfg(int Id, List<Reward> Reward, string Text)
		{
			this.Id = Id;
			this.Reward = Reward;
			this.Text = Text;
		}
	}
	public partial class ActNoviceLoginCfgCollection : CfgCollectionBase<ActNoviceLoginCfg>
	{
		private const string dataPath = "ActNoviceLogin";
		private Dictionary<int, ActNoviceLoginCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ActNoviceLoginCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActNoviceLoginCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ActNoviceLoginCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ActNoviceLoginCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ActNoviceLoginCfg GetDataById(int id)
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