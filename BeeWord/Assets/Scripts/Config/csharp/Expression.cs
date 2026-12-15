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
	public class ExpressionCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "icon")]
		public string Icon { get; private set; }

		public ExpressionCfg()
		{
		}

		[SerializationConstructor]
		public ExpressionCfg(int Id, string Icon)
		{
			this.Id = Id;
			this.Icon = Icon;
		}
	}
	public partial class ExpressionCfgCollection : CfgCollectionBase<ExpressionCfg>
	{
		private const string dataPath = "Expression";
		private Dictionary<int, ExpressionCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<ExpressionCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ExpressionCfg>();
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

			var config = await DataTableManager.LoadTableAsync<ExpressionCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, ExpressionCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public ExpressionCfg GetDataById(int id)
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