using System.Collections.Generic;
using Newtonsoft.Json;
using DH.Config;
using UnityEngine.Scripting;
using MessagePack;
namespace Slot.Config 
{
	[Preserve]
	[MessagePackObject]
	public class Attribute
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "count")]
		public int Count { get; private set; }

		public Attribute()
		{
		}

		[SerializationConstructor]
		public Attribute(int Id, int Count)
		{
			this.Id = Id;
			this.Count = Count;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class Fx
	{
		[Key(0)]
		[JsonProperty(PropertyName = "bind")]
		public string Bind { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "fxName")]
		public string FxName { get; private set; }

		public Fx()
		{
		}

		[SerializationConstructor]
		public Fx(string Bind, string FxName)
		{
			this.Bind = Bind;
			this.FxName = FxName;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class Reward
	{
		[Key(0)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "count")]
		public long Count { get; private set; }

		public Reward()
		{
		}

		[SerializationConstructor]
		public Reward(int Type, int Id, long Count)
		{
			this.Type = Type;
			this.Id = Id;
			this.Count = Count;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class Drop
	{
		[Key(0)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "num1")]
		public int Num1 { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "num2")]
		public int Num2 { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "ratio")]
		public int Ratio { get; private set; }

		public Drop()
		{
		}

		[SerializationConstructor]
		public Drop(int Type, int Id, int Num1, int Num2, int Ratio)
		{
			this.Type = Type;
			this.Id = Id;
			this.Num1 = Num1;
			this.Num2 = Num2;
			this.Ratio = Ratio;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class RandomReward
	{
		[Key(0)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "num")]
		public int Num { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "ratio")]
		public int Ratio { get; private set; }

		public RandomReward()
		{
		}

		[SerializationConstructor]
		public RandomReward(int Type, int Id, int Num, int Ratio)
		{
			this.Type = Type;
			this.Id = Id;
			this.Num = Num;
			this.Ratio = Ratio;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class Consume
	{
		[Key(0)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "count")]
		public int Count { get; private set; }

		public Consume()
		{
		}

		[SerializationConstructor]
		public Consume(int Type, int Id, int Count)
		{
			this.Type = Type;
			this.Id = Id;
			this.Count = Count;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class BasicProp
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "count")]
		public int Count { get; private set; }

		public BasicProp()
		{
		}

		[SerializationConstructor]
		public BasicProp(int Id, int Count)
		{
			this.Id = Id;
			this.Count = Count;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class AddProp
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "count")]
		public int Count { get; private set; }

		public AddProp()
		{
		}

		[SerializationConstructor]
		public AddProp(int Id, int Count)
		{
			this.Id = Id;
			this.Count = Count;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class AddAttribute
	{
		[Key(0)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "count")]
		public int Count { get; private set; }

		public AddAttribute()
		{
		}

		[SerializationConstructor]
		public AddAttribute(int Type, int Id, int Count)
		{
			this.Type = Type;
			this.Id = Id;
			this.Count = Count;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class Status
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "count")]
		public int Count { get; private set; }

		public Status()
		{
		}

		[SerializationConstructor]
		public Status(int Id, int Count)
		{
			this.Id = Id;
			this.Count = Count;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class Suit
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "count")]
		public int Count { get; private set; }

		public Suit()
		{
		}

		[SerializationConstructor]
		public Suit(int Id, int Count)
		{
			this.Id = Id;
			this.Count = Count;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class Unlock
	{
		[Key(0)]
		[JsonProperty(PropertyName = "location")]
		public int Location { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skillLevel")]
		public int SkillLevel { get; private set; }

		public Unlock()
		{
		}

		[SerializationConstructor]
		public Unlock(int Location, int SkillLevel)
		{
			this.Location = Location;
			this.SkillLevel = SkillLevel;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class Item
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "num")]
		public int Num { get; private set; }

		public Item()
		{
		}

		[SerializationConstructor]
		public Item(int Id, int Num)
		{
			this.Id = Id;
			this.Num = Num;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class DmgChange
	{
		[Key(0)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "count")]
		public int Count { get; private set; }

		public DmgChange()
		{
		}

		[SerializationConstructor]
		public DmgChange(int Type, int Count)
		{
			this.Type = Type;
			this.Count = Count;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class SpecialCondition
	{
		[Key(0)]
		[JsonProperty(PropertyName = "skill")]
		public int Skill { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skillLevel")]
		public int SkillLevel { get; private set; }

		public SpecialCondition()
		{
		}

		[SerializationConstructor]
		public SpecialCondition(int Skill, int SkillLevel)
		{
			this.Skill = Skill;
			this.SkillLevel = SkillLevel;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class RandomRewardPer
	{
		[Key(0)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "num")]
		public int Num { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "ratio")]
		public int Ratio { get; private set; }

		public RandomRewardPer()
		{
		}

		[SerializationConstructor]
		public RandomRewardPer(int Type, int Id, int Num, int Ratio)
		{
			this.Type = Type;
			this.Id = Id;
			this.Num = Num;
			this.Ratio = Ratio;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class AddPropRan
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "ratio")]
		public int Ratio { get; private set; }

		public AddPropRan()
		{
		}

		[SerializationConstructor]
		public AddPropRan(int Id, int Ratio)
		{
			this.Id = Id;
			this.Ratio = Ratio;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class RowFx
	{
		[Key(0)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "fxName")]
		public string FxName { get; private set; }

		public RowFx()
		{
		}

		[SerializationConstructor]
		public RowFx(int Type, string FxName)
		{
			this.Type = Type;
			this.FxName = FxName;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class RandomRewardStage
	{
		[Key(0)]
		[JsonProperty(PropertyName = "type")]
		public int Type { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "num")]
		public int Num { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "ratio")]
		public int Ratio { get; private set; }

		public RandomRewardStage()
		{
		}

		[SerializationConstructor]
		public RandomRewardStage(int Type, int Id, int Num, int Ratio)
		{
			this.Type = Type;
			this.Id = Id;
			this.Num = Num;
			this.Ratio = Ratio;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class EquipAttribute
	{
		[Key(0)]
		[JsonProperty(PropertyName = "low")]
		public int Low { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "high")]
		public int High { get; private set; }

		public EquipAttribute()
		{
		}

		[SerializationConstructor]
		public EquipAttribute(int Low, int High)
		{
			this.Low = Low;
			this.High = High;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class TowerAttribute
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "ratio")]
		public int Ratio { get; private set; }

		public TowerAttribute()
		{
		}

		[SerializationConstructor]
		public TowerAttribute(int Id, int Ratio)
		{
			this.Id = Id;
			this.Ratio = Ratio;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class TowerMonstAttribute
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "count")]
		public int Count { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "ratio")]
		public int Ratio { get; private set; }

		public TowerMonstAttribute()
		{
		}

		[SerializationConstructor]
		public TowerMonstAttribute(int Id, int Count, int Ratio)
		{
			this.Id = Id;
			this.Count = Count;
			this.Ratio = Ratio;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class RandomEquipment
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "ratio")]
		public int Ratio { get; private set; }

		public RandomEquipment()
		{
		}

		[SerializationConstructor]
		public RandomEquipment(int Id, int Ratio)
		{
			this.Id = Id;
			this.Ratio = Ratio;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class PuckBreedLv
	{
		[Key(0)]
		[JsonProperty(PropertyName = "breedLv")]
		public int BreedLv { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skillId")]
		public int SkillId { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "skillLv")]
		public int SkillLv { get; private set; }

		public PuckBreedLv()
		{
		}

		[SerializationConstructor]
		public PuckBreedLv(int BreedLv, int SkillId, int SkillLv)
		{
			this.BreedLv = BreedLv;
			this.SkillId = SkillId;
			this.SkillLv = SkillLv;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class GlyphsBreed
	{
		[Key(0)]
		[JsonProperty(PropertyName = "breedLv")]
		public int BreedLv { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "glyphs")]
		public int Glyphs { get; private set; }

		public GlyphsBreed()
		{
		}

		[SerializationConstructor]
		public GlyphsBreed(int BreedLv, int Glyphs)
		{
			this.BreedLv = BreedLv;
			this.Glyphs = Glyphs;
		}
	}

	[Preserve]
	[MessagePackObject]
	public class PartnerSkill
	{
		[Key(0)]
		[JsonProperty(PropertyName = "skill")]
		public int Skill { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "skillLevel")]
		public int SkillLevel { get; private set; }

		public PartnerSkill()
		{
		}

		[SerializationConstructor]
		public PartnerSkill(int Skill, int SkillLevel)
		{
			this.Skill = Skill;
			this.SkillLevel = SkillLevel;
		}
	}

}