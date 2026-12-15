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
	public class SkillParamCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		public SkillParamCfg()
		{
		}

		[SerializationConstructor]
		public SkillParamCfg(int Id)
		{
			this.Id = Id;
		}
	}
	public partial class SkillParamCfgCollection : CfgCollectionBase<SkillParamCfg>
	{
		private const string dataPath = "SkillParam";
		private Dictionary<int, SkillParamCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<SkillParamCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillParamCfg>();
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

			var config = await DataTableManager.LoadTableAsync<SkillParamCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, SkillParamCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public SkillParamCfg GetDataById(int id)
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