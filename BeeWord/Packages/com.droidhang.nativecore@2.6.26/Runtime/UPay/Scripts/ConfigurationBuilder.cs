using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DH.NativeCore
{
    /// <summary>
    /// 选择支持的平台
    /// </summary>
    [Flags]
    public enum PayPlatform : int
    {
        Fake,           //使用测试支付逻辑和UI
        GoogleStore,    //Google 支付，目前只支持此项功能
        AppleStore,     //AppStore支付
        Domestic,       //国内统一支付渠道
        WindowsStore, //Windows平台支付商店
        WeChatMini,     //微信小游戏支付平台
        
        MiniProgram,    //除了微信小游戏之外所有小游戏平台使用的类型，使用功能均以依赖注册实现
    }
    
    public sealed class ConfigurationBuilder
    {
        public const string PackageVersion = "0.0.1";
        
        /// <summary>
        /// 国内渠道商品结构
        /// </summary>
        public struct Metadata
        {
            /// <summary>
            /// 商品标题
            /// </summary>
            public string Title;

            /// <summary>
            /// 商品描述
            /// </summary>
            public string Description;
        }


        private readonly Dictionary<string, ProductDefinition> _productDic = new Dictionary<string, ProductDefinition>();
        private readonly Dictionary<string, ProductMetadata> productsMetadata = new Dictionary<string, ProductMetadata>();
        private readonly List<Product> products = new List<Product>();
        
        internal bool disableQueryUnrewardedOrders = false;
        
        internal List<Product> Products => products;
        
        internal Dictionary<string,List<string>> productsGroup = new Dictionary<string, List<string>>();

        /// <summary>
        /// 选择当前的支付平台，Fake会使用Unity Editor测试UI，其他设置需要和原生平台绑定打包。
        /// </summary>
        public PayPlatform PayPlatform { get; set; }
        
        /// <summary>
        /// 服务器ID
        /// </summary>
        public string ServerId { get; internal set; }

        /// <summary>
        /// 当前登录的账户Id
        /// </summary>
        public long AccountId { get; internal set; }
        
        /// <summary>
        /// 当前登录的角色Id
        /// </summary>
        public long RoleId { get; internal set; }

        /// <summary>
        /// 创建UPay配置信息
        /// </summary>
        /// <param name="uPayServerUrl">支付服务器url</param>
        /// <exception cref="ArgumentNullException">如果参数为null，会抛出异常信息</exception>
        [Obsolete("接口已废弃，不再需要对Pay server url进行设置，由Usdk自动在请求LoginCenterConfig完成后初始化，请使用不带参数的构造函数")]
        public ConfigurationBuilder(string uPayServerUrl = null)
        {
            
        }
        
        /// <summary>
        /// 创建UPay配置信息
        /// </summary>
        public ConfigurationBuilder()
        {
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="storeID"></param>
        /// <param name="metadata"></param>
        /// <param name="price"></param>
        /// <param name="group"></param>
        public void AddProduct(string id, ProductType type, string storeID, Metadata metadata,
            string price = "0", string group = "")
        {
            var priceDecimal = Decimal.Parse(price);
            AddProductInternal(id, type, storeID, metadata, priceDecimal, group);
        }

        public void DisableQueryUnrewardedOrders()
        {
            disableQueryUnrewardedOrders = true;
        }


        /// <summary>
        /// 添加商品信息
        /// </summary>
        /// <param name="id">项目定义的Id</param>
        /// <param name="type">商品类型</param>
        /// <param name="storeID">google/apple 商品 id</param>
        /// <param name="metadata">物品说明</param>
        /// <param name="price">商品的价格，单位：元；google/apple平台无效；国内支付平台使用</param>
        /// <param name="group"></param>
        internal void AddProductInternal(string id, ProductType type, string storeID, Metadata metadata,
            decimal price = 0, string group = "")
        {
            if (_productDic.ContainsKey(id))
            {
                Debug.LogError($"Already exist product id : {id}");
                return;
            }

            ProductDefinition productDefinition = new ProductDefinition()
            {
                ProductId = id,
                ProductType = type,
                StoreSpecificId = storeID,
                Price = price,
                Group = group,
            };

            ProductMetadata productMetadata = new ProductMetadata()
            {
                LocalizedPriceString = $"¥{price}",
                ISOCurrencyCode = "CNY",
                LocalizedPrice = price,
                LocalizedTitle = metadata.Title,
                LocalizedDescription = metadata.Description
            };
            
            productsMetadata.Add(id, productMetadata);
            
            _productDic.Add(id, productDefinition);

            Product product = new Product();
            product.ProductDefinition = productDefinition;
            product.Metadata = productMetadata;
            Products.Add(product);

            if (string.IsNullOrEmpty(group))
            {
                return;
            }

            if (productsGroup.ContainsKey(group))
            {
                productsGroup[group].Add(storeID);
            }
            else
            {
                productsGroup.Add(group,new List<string>(){storeID});
            }
        }
    }
}