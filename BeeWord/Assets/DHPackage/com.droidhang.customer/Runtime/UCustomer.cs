using System;
using Cysharp.Threading.Tasks;
using DHFramework;
using TMPro;

namespace DH.Customer
{
    public class UCustomer : Singleton<UCustomer>,IGameFrameworkComponent
    {
        public ICustomerAdapter CustomerAdapter;

        private bool envInitialized;
        private CustomerViewModel customerViewModel;

        public CustomerViewModel ViewModel => customerViewModel;

        public bool RedDotStatus = false;

        public async UniTask Init(ICustomerAdapter chatAdapter)
        {
            if (!envInitialized)
            {
                envInitialized = true;
            }

            if (customerViewModel != null)
            {
                return;
            }

            customerViewModel = new CustomerViewModel();
            CustomerAdapter = chatAdapter;
            
            await customerViewModel.Init(chatAdapter);
            GameFramework.Instance.GetModule<UCustomer>();
            CheckRedPoint();
        }

        public void CheckRedPoint()
        {
            CheckRedPoint((b) => RedDotStatus = b);
        }
        
        public void CheckRedPoint(Action<bool> callback)
        {
            CheckRedPointWrap(callback).Forget();
        }
        
        public async UniTask<bool> CheckRedPointAsync()
        {
            return await customerViewModel.CheckRedPoint();
        }

        private async UniTaskVoid CheckRedPointWrap(Action<bool> callback)
        {
            var result = await customerViewModel.CheckRedPoint();
            callback?.Invoke(result);
        }

        public void OpenCustomer()
        {
            ViewModel?.OpenCustomer();
            RedDotStatus = false;
        }

        public string GetLocalized(string key)
        {
            return CustomerAdapter?.GetTipContent(key);
        }

        public void UseFontAsset(TMP_Text text)
        {
            CustomerAdapter?.UseFontAsset(text);
        }

        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (!envInitialized)
            {
                return;
            }
            
            ViewModel?.Update(elapseSeconds, realElapseSeconds);
        }

        public void Shutdown()
        {
            if (!envInitialized)
            {
                return;
            }

            ViewModel.Shutdown();
        }
    }
}
