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
	public class GlyphsCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "qlt")]
		public int Qlt { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "skill")]
		public int Skill { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "effect")]
		public int Effect { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "spirit")]
		public int Spirit { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "skillGroup")]
		public int SkillGroup { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "breakNum")]
		public int BreakNum { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "glyGroup")]
		public int GlyGroup { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "attribute")]
		public List<int> Attribute { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "attributeNum")]
		public List<List<int>> AttributeNum { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "attributeLvCost")]
		public List<int> AttributeLvCost { get; private set; }

		[Key(11)]
		[JsonProperty(PropertyName = "zoom")]
		public List<int> Zoom { get; private set; }

		[Key(12)]
		[JsonProperty(PropertyName = "specialAttribute")]
		public int SpecialAttribute { get; private set; }

		[Key(13)]
		[JsonProperty(PropertyName = "specialAttributeum")]
		public List<int> SpecialAttributeum { get; private set; }

		[Key(14)]
		[JsonProperty(PropertyName = "limitLv")]
		public int LimitLv { get; private set; }

		[Key(15)]
		[JsonProperty(PropertyName = "glyphsIcon")]
		public string GlyphsIcon { get; private set; }

		[Key(16)]
		[JsonProperty(PropertyName = "class")]
		public int Class { get; private set; }

		[Key(17)]
		[JsonProperty(PropertyName = "glyphsLv")]
		public int GlyphsLv { get; private set; }

		[Key(18)]
		[JsonProperty(PropertyName = "upCost")]
		public List<Consume> UpCost { get; private set; }

		public GlyphsCfg()
		{
		}

		[SerializationConstructor]
		public GlyphsCfg(int Id, int Qlt, int Skill, int Effect, int Spirit, int SkillGroup, int BreakNum, int GlyGroup, List<int> Attribute, List<List<int>> AttributeNum, List<int> AttributeLvCost, List<int> Zoom, int SpecialAttribute, List<int> SpecialAttributeum, int LimitLv, string GlyphsIcon, int Class, int GlyphsLv, List<Consume> UpCost)
		{
			this.Id = Id;
			this.Qlt = Qlt;
			this.Skill = Skill;
			this.Effect = Effect;
			this.Spirit = Spirit;
			this.SkillGroup = SkillGroup;
			this.BreakNum = BreakNum;
			this.GlyGroup = GlyGroup;
			this.Attribute = Attribute;
			this.AttributeNum = AttributeNum;
			this.AttributeLvCost = AttributeLvCost;
			this.Zoom = Zoom;
			this.SpecialAttribute = SpecialAttribute;
			this.SpecialAttributeum = SpecialAttributeum;
			this.LimitLv = LimitLv;
			this.GlyphsIcon = GlyphsIcon;
			this.Class = Class;
			this.GlyphsLv = GlyphsLv;
			this.UpCost = UpCost;
		}
	}
	public partial class GlyphsCfgCollection : CfgCollectionBase<GlyphsCfg>
	{
		private const string dataPath = "Glyphs";
		private Dictionary<int, GlyphsCfg> idMapItems;
		private Dictionary<int, List<GlyphsCfg>> qltMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<GlyphsCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GlyphsCfg>();
			qltMapItems = new Dictionary<int, List<GlyphsCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(qltMapItems, item.Qlt, item);
			}

			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}

			var config = await DataTableManager.LoadTableAsync<GlyphsCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, GlyphsCfg>();
			qltMapItems = new Dictionary<int, List<GlyphsCfg>>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(qltMapItems, item.Qlt, item);
			}

			loaded = true;
		}

		public GlyphsCfg GetDataById(int id)
		{
			Load();

			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<GlyphsCfg> GetDataByQlt(int qlt)
		{
			Load();

			if(!qltMapItems.TryGetValue(qlt, out var itemList))
			{
				return null;
			}
			return itemList;
		}

		public GlyphsCfg GetDataByQltGlyGroup(int qlt, int glyGroup)
		{
			Load();

			Predicate<GlyphsCfg> predicate = cfg => cfg.Qlt == qlt && cfg.GlyGroup == glyGroup;
			return GetData(predicate);
		}
	}
}