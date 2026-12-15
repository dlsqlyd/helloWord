using System.Collections.Generic;
using System.Text;
using Facebook.MiniJSON;

namespace DH.NativeCore
{
    /// <summary>
    /// 商品类型信息
    /// </summary>
    public enum ProductType
    {
        /// <summary>
        /// 可以多次购买的消耗性商品，金币、钻石等
        /// </summary>
        Consumable = 0,
        /// <summary>
        /// 只可以购买一次，购买后终生有效，不可以再次购买
        /// </summary>
        NonConsumable = 1,
        /// <summary>
        /// 订阅类型
        /// </summary>
        Subscription = 2,
    }
    
    /// <summary>
    /// 代表商品在Google/apple等支付平台配置的信息
    /// </summary>
    internal sealed class ProductMetadata
    {
        /// <summary>
        /// 来自Google/Apple后台配置的，本地化的价格信息，例如: HK$0.99
        /// </summary>
        public string LocalizedPriceString { get; internal set; }
        /// <summary>
        /// 来自Google/Apple后台配置的，本地化的Title
        /// </summary>
        public string LocalizedTitle { get; internal set; }
        /// <summary>
        /// 来自Google/Apple后台配置的，本地化的description
        /// </summary>
        public string LocalizedDescription { get; internal set; }
        /// <summary>
        /// 来自Google/Apple后台配置的，货币代码，例如：HKD
        /// </summary>
        public string ISOCurrencyCode { get; internal set; }
        /// <summary>
        /// 来自Google/Apple后台配置的，价格信息，具体数值Google为：8.00(元) * 1000000 = 8000000；Apple后台为普通的0.99(元)=0.99(元)
        /// </summary>
        public decimal LocalizedPrice { get; internal set; }
    }
    
    /// <summary>
    /// 代表一个商品
    /// </summary>
    public sealed class Product
    {
        public ProductDefinition ProductDefinition { get; internal set; }
        internal ProductMetadata Metadata { get; set; }
    }

    /// <summary>
    /// 商品的定义信息
    /// </summary>
    public sealed class ProductDefinition
    {
        /// <summary>
        /// 项目内部定义的商品Id
        /// </summary>
        public string ProductId { get; internal set; }
        /// <summary>
        /// Google/Apple后台配置的商品Id
        /// </summary>
        public string StoreSpecificId { get; internal set; }
        /// <summary>
        /// 商品的类型
        /// </summary>
        public ProductType ProductType { get; internal set; }

        /// <summary>
        /// 商品的默认价格；
        /// 在Google/Apple平台无效，在国内支付平台微信/支付宝有效
        /// </summary>
        public decimal Price { get; internal set; }
        
        /// <summary>
        /// 商品所属组
        /// 用于GooglePlay订阅分组，实现订阅的升降级等操作
        /// </summary>
        internal string Group { get;  set; }
        
        private StringBuilder _stringBuilder = new StringBuilder();
        
        internal string ToJson()
        {
            Dictionary<string, object> prepareData = new Dictionary<string, object>();
            prepareData.Add(nameof(ProductId), ProductId);
            prepareData.Add(nameof(StoreSpecificId), StoreSpecificId);
            prepareData.Add(nameof(ProductType), (int)ProductType);
            prepareData.Add(nameof(Price), Price);
            
            return Json.Serialize(prepareData);
        }
        
        internal string GetPlatformInfo(List<string> productIdList)
        {
            string jsonArgs = Json.Serialize(productIdList);
            _stringBuilder.Length = 0;
            _stringBuilder.Append("{\"oldProductIds\":");
            _stringBuilder.Append(jsonArgs);
            _stringBuilder.Append("}");
            return _stringBuilder.ToString();
        }
    }
    
}