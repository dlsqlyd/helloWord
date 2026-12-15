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
	public class PuckBreedCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "breedCost")]
		public List<List<Consume>> BreedCost { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "breedAttr")]
		public List<int> BreedAttr { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "breedSkill")]
		public List<PuckBreedLv> BreedSkill { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "glyphsBreed")]
		public List<List<GlyphsBreed>> GlyphsBreed { get; private set; }

		public PuckBreedCfg()
		{
		}

		[SerializationConstructor]
		public PuckBreedCfg(int Id, List<List<Consume>> BreedCost, List<int> BreedAttr, List<PuckBreedLv> BreedSkill, List<List<GlyphsBreed>> GlyphsBreed)
		{
			this.Id = Id;
			this.BreedCost = BreedCost;
			this.BreedAttr = BreedAttr;
			this.BreedSkill = BreedSkill;
			this.GlyphsBreed = GlyphsBreed;
		}
	}
	public partial class PuckBreedCfgCollection : CfgCollectionBase<PuckBreedCfg>
	{
		private const string dataPath = "PuckBreed";
		private Dictionary<int, PuckBreedCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PuckBreedCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PuckBreedCfg>();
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

			var config = await DataTableManager.LoadTableAsync<PuckBreedCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PuckBreedCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PuckBreedCfg GetDataById(int id)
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