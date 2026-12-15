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
	public class EquipEnhancementCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "chapter")]
		public int Chapter { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "position")]
		public int Position { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "level")]
		public List<int> Level { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "item")]
		public List<int> Item { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "reinforce")]
		public List<List<int>> Reinforce { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "att")]
		public int Att { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "enhanceAtt")]
		public List<int> EnhanceAtt { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "titleName")]
		public string TitleName { get; private set; }

		public EquipEnhancementCfg()
		{
		}

		[SerializationConstructor]
		public EquipEnhancementCfg(int Id, int Chapter, int Position, List<int> Level, List<int> Item, List<List<int>> Reinforce, int Att, List<int> EnhanceAtt, string TitleName)
		{
			this.Id = Id;
			this.Chapter = Chapter;
			this.Position = Position;
			this.Level = Level;
			this.Item = Item;
			this.Reinforce = Reinforce;
			this.Att = Att;
			this.EnhanceAtt = EnhanceAtt;
			this.TitleName = TitleName;
		}
	}
	public partial class EquipEnhancementCfgCollection : CfgCollectionBase<EquipEnhancementCfg>
	{
		private const string dataPath = "EquipEnhancement";
		private Dictionary<int, EquipEnhancementCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<EquipEnhancementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipEnhancementCfg>();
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

			var config = await DataTableManager.LoadTableAsync<EquipEnhancementCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, EquipEnhancementCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public EquipEnhancementCfg GetDataById(int id)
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