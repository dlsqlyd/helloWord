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
	public class HeroMergeCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "heroId")]
		public int HeroId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "quality")]
		public int Quality { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "attributeRate")]
		public int AttributeRate { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "skillGroup")]
		public List<int> SkillGroup { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "SpriteSkillLv")]
		public List<int> SpriteSkillLv { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "model")]
		public string Model { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "head")]
		public string Head { get; private set; }

		public HeroMergeCfg()
		{
		}

		[SerializationConstructor]
		public HeroMergeCfg(int Id, int HeroId, int Quality, int AttributeRate, List<int> SkillGroup, List<int> SpriteSkillLv, string Model, string Head)
		{
			this.Id = Id;
			this.HeroId = HeroId;
			this.Quality = Quality;
			this.AttributeRate = AttributeRate;
			this.SkillGroup = SkillGroup;
			this.SpriteSkillLv = SpriteSkillLv;
			this.Model = Model;
			this.Head = Head;
		}
	}
	public partial class HeroMergeCfgCollection : CfgCollectionBase<HeroMergeCfg>
	{
		private const string dataPath = "HeroMerge";
		private Dictionary<int, HeroMergeCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<HeroMergeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HeroMergeCfg>();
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

			var config = await DataTableManager.LoadTableAsync<HeroMergeCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, HeroMergeCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public HeroMergeCfg GetDataById(int id)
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