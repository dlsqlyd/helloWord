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
	public class CellBattleTeamCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "team")]
		public List<int> Team { get; private set; }

		public CellBattleTeamCfg()
		{
		}

		[SerializationConstructor]
		public CellBattleTeamCfg(int Id, List<int> Team)
		{
			this.Id = Id;
			this.Team = Team;
		}
	}
	public partial class CellBattleTeamCfgCollection : CfgCollectionBase<CellBattleTeamCfg>
	{
		private const string dataPath = "CellBattleTeam";
		private Dictionary<int, CellBattleTeamCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<CellBattleTeamCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, CellBattleTeamCfg>();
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

			var config = await DataTableManager.LoadTableAsync<CellBattleTeamCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, CellBattleTeamCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public CellBattleTeamCfg GetDataById(int id)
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