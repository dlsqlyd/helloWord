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
	public class GuildExpCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "exp")]
		public int Exp { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "dailyExp")]
		public int DailyExp { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "member")]
		public int Member { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "vicepresident")]
		public int Vicepresident { get; private set; }

		public GuildExpCfg()
		{
		}

		[SerializationConstructor]
		public GuildExpCfg(int Id, int Exp, int DailyExp, int Member, int Vicepresident)
		{
			this.Id = Id;
			this.Exp = Exp;
			this.DailyExp = DailyExp;
			this.Member = Member;
			this.Vicepresident = Vicepresident;
		}
	}
	public partial class GuildExpCfgCollection : CfgCollectionBase<GuildExpCfg>
	{
		private const string dataPath = "GuildExp";
		private Dictionary<int, GuildExpCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GuildExpCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildExpCfg>();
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

			var config = await DataTableManager.LoadTableAsync<GuildExpCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GuildExpCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public GuildExpCfg GetDataById(int id)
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