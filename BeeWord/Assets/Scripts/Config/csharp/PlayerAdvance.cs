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
	public class PlayerAdvanceCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public int Id { get; private set; }

		[Key(1)]
		[JsonProperty(PropertyName = "grade")]
		public int Grade { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "class")]
		public int Class { get; private set; }

		[Key(3)]
		[JsonProperty(PropertyName = "exp")]
		public long Exp { get; private set; }

		[Key(4)]
		[JsonProperty(PropertyName = "itemId")]
		public int ItemId { get; private set; }

		[Key(5)]
		[JsonProperty(PropertyName = "times")]
		public int Times { get; private set; }

		[Key(6)]
		[JsonProperty(PropertyName = "outputTime")]
		public int OutputTime { get; private set; }

		[Key(7)]
		[JsonProperty(PropertyName = "output")]
		public int Output { get; private set; }

		[Key(8)]
		[JsonProperty(PropertyName = "outputLimitShow")]
		public int OutputLimitShow { get; private set; }

		[Key(9)]
		[JsonProperty(PropertyName = "outputLimit")]
		public long OutputLimit { get; private set; }

		[Key(10)]
		[JsonProperty(PropertyName = "attribute")]
		public List<Attribute> Attribute { get; private set; }

		public PlayerAdvanceCfg()
		{
		}

		[SerializationConstructor]
		public PlayerAdvanceCfg(int Id, int Grade, int Class, long Exp, int ItemId, int Times, int OutputTime, int Output, int OutputLimitShow, long OutputLimit, List<Attribute> Attribute)
		{
			this.Id = Id;
			this.Grade = Grade;
			this.Class = Class;
			this.Exp = Exp;
			this.ItemId = ItemId;
			this.Times = Times;
			this.OutputTime = OutputTime;
			this.Output = Output;
			this.OutputLimitShow = OutputLimitShow;
			this.OutputLimit = OutputLimit;
			this.Attribute = Attribute;
		}
	}
	public partial class PlayerAdvanceCfgCollection : CfgCollectionBase<PlayerAdvanceCfg>
	{
		private const string dataPath = "PlayerAdvance";
		private Dictionary<int, PlayerAdvanceCfg> idMapItems;

		public override void Load()
		{
			if (loaded)
			{
				return;
			}

			var config = DataTableManager.LoadTable<PlayerAdvanceCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PlayerAdvanceCfg>();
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

			var config = await DataTableManager.LoadTableAsync<PlayerAdvanceCfg>(dataPath);
			dataItems = config.Data;

			idMapItems = new Dictionary<int, PlayerAdvanceCfg>();
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
			}

			loaded = true;
		}

		public PlayerAdvanceCfg GetDataById(int id)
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