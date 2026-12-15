using System.Collections;
using System.Collections.Generic;

namespace DH.NativeCore
{
    public sealed class ProductCollection : IEnumerable<KeyValuePair<string, Product>>, IEnumerable
    {
        private readonly Dictionary<string, Product> products;

        public ProductCollection()
        {
            products = new Dictionary<string, Product>();
        }

        /// <summary>
        /// 添加一个Product信息
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="productMetadata"></param>
        // internal void AddProductMetadata(string productId, ProductMetadata productMetadata)
        // {
        //     if (products.ContainsKey(productId))
        //     {
        //         products[productId].Metadata = productMetadata;
        //     }
        //     else
        //     {
        //         products[productId] = new Product()
        //         {
        //             Metadata = productMetadata,
        //         };
        //         products.Add(productId, products[productId]);
        //     }
        // }

        /// <summary>
        /// 添加一个Product
        /// </summary>
        /// <param name="definition"></param>
        internal void AddProduct(Product product)
        {
            if (products.ContainsKey(product.ProductDefinition.ProductId))
            {
                return;
            }
            
            // Product product = new Product()
            // {
            //     ProductDefinition = definition,
            //     Metadata = productMetadata
            // };
            
            products.Add(product.ProductDefinition.ProductId, product);
        }
        
        /// <summary>
        /// 根据支付平台的storeId，获取Product
        /// </summary>
        /// <param name="storeId"></param>
        /// <returns></returns>
        public Product GetProductByStoreId(string storeId)
        {
            Product targetProduct = null;
            foreach (var product in products)
            {
                if (product.Value.ProductDefinition.StoreSpecificId == storeId)
                {
                    targetProduct = product.Value;
                    break;
                }
            }

            return targetProduct;
        }

        /// <summary>
        /// 根据项目内自定义的productId获取Product
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        public Product GetProduct(string productId)
        {
            if (!products.TryGetValue(productId, out var product))
            {
                return null;
            }

            return product;
        }
        
        IEnumerator IEnumerable.GetEnumerator()
        {
            return products.GetEnumerator();
        }
        
        public IEnumerator<KeyValuePair<string, Product>> GetEnumerator()
        {
            return products.GetEnumerator();
        }
    }
}