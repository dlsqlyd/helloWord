using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using MessagePack;
using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace DH.Config.Template
{
	[Preserve]
	[DHDataTableObject] 
	[MessagePackObject]
	public class TemplateCfg
	{
		[Key(0)]
		[JsonProperty(PropertyName = "id")]
		public long Id { get; private set; }
		
		[Key(1)]
		[JsonProperty(PropertyName = "type")]
		public TestEnumType Type { get; private set; }

		[Key(2)]
		[JsonProperty(PropertyName = "reward")]
		public List<TestReward> Reward { get; private set; }
		
		[Key(3)]
		[JsonProperty(PropertyName = "res")]
		public string Res { get; private set; }
		
		[Key(4)]
		[JsonProperty(PropertyName = "rank")]
		public long Rank { get; private set; }

		public TemplateCfg()
		{
			
		}

		[SerializationConstructor]
		public TemplateCfg(long id, TestEnumType type, List<TestReward> reward, string res, long rank)
		{
			this.Id = id;
			this.Type = type;
			this.Reward = reward;
			this.Res = res;
			this.Rank = rank;
		}
	}
	
	public partial class TemplateCfgCollection : CfgCollectionBase<TemplateCfg>
	{
		private const string dataPath = "template_confg"; //路径不需要后缀
		private Dictionary<long, TemplateCfg> idMapItems; //主key使用的dictionary
		private Dictionary<TestEnumType, List<TemplateCfg>> typeMapItems; //副key使用的dictionary

		public override void Load()
		{
			if (loaded)
			{
				return;
			}
			
			var config = DataTableManager.LoadTable<TemplateCfg>(dataPath);
			dataItems = config.Data;

			#region 填充对应key使用的dictionary

			idMapItems = new Dictionary<long, TemplateCfg>();
			typeMapItems = new Dictionary<TestEnumType, List<TemplateCfg>>();
			
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
			}

			#endregion
			
			loaded = true;
		}

		public override async UniTask LoadAsync()
		{
			if (loaded)
			{
				return;
			}
			
			var config = await DataTableManager.LoadTableAsync<TemplateCfg>(dataPath);
			dataItems = config.Data;

			#region 填充对应key使用的dictionary

			idMapItems = new Dictionary<long, TemplateCfg>();
			typeMapItems = new Dictionary<TestEnumType, List<TemplateCfg>>();
			
			foreach(var item in dataItems) 
			{
				AddItem(idMapItems, item.Id, item);
				AddItem(typeMapItems, item.Type, item);
			}

			#endregion
			
			loaded = true;
		}

		#region 使用对应key返回对象的接口
		
		public TemplateCfg GetDataById(long id)
		{
			Load();
			
			if(!idMapItems.TryGetValue(id, out var item))
			{
				return null;
			}
			return item;
		}

		public List<TemplateCfg> GetDataByType(TestEnumType type)
		{
			Load();
			
			if(!typeMapItems.TryGetValue(type, out var itemList))
			{
				return null;
			}
			
			return itemList;
		}

		#endregion
	}
}