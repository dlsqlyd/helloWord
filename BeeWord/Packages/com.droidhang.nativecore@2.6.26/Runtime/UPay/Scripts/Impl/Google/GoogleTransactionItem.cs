using System.Collections;
using System.Collections.Generic;

namespace DH.NativeCore.Google
{
    internal sealed class GPTransactionItem
    {
        public string OrderId { get; set; }
        public string PlatformOrderId { get; set; }
        public string StoreProductId { get; set; }
        public long PurchaseTime { get; set; }
        public string PurchaseToken { get; set; }
        public bool Acknowledged { get; set; }
        public int PurchaseState { get; set; }
    }

    internal sealed class GPTransactionCollection: IEnumerable<KeyValuePair<string, GPTransactionItem>>, IEnumerable
    {
        private readonly Dictionary<string, GPTransactionItem> transactionItems;

        public GPTransactionCollection()
        {
            transactionItems = new Dictionary<string, GPTransactionItem>();
        }

        public bool Contains(GPTransactionItem item)
        {
            return transactionItems.ContainsKey(item.PurchaseToken);
        }

        public void Add(GPTransactionItem item)
        {
            if (transactionItems.ContainsKey(item.PurchaseToken))
            {
                return;
            }
            
            transactionItems.Add(item.PurchaseToken, item);
        }

        public void Remove(string purchaseToken)
        {
            if (!transactionItems.ContainsKey(purchaseToken))
            {
                return;
            }
            
            transactionItems.Remove(purchaseToken);
        }

        public bool TryGetValue(string purchaseToken, out GPTransactionItem item)
        {
            return transactionItems.TryGetValue(purchaseToken, out item);
        }
        
        IEnumerator IEnumerable.GetEnumerator()
        {
            return transactionItems.GetEnumerator();
        }
        
        public IEnumerator<KeyValuePair<string, GPTransactionItem>> GetEnumerator()
        {
            return transactionItems.GetEnumerator();
        }
        
    }
}