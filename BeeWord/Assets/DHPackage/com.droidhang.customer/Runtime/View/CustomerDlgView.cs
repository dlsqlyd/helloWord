using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine.UI;

namespace DH.Customer
{
    public class CustomerDlgView : BaseView
    {
        private const string prefabPath = "Customer/Items/FormResultItem";
        public TextMeshProUGUI customerTipsTxt;
        public TextMeshProUGUI titleTxt;
        public ScrollRectExtend scrollRect;
        public Button openSubmitBtn;

        public TextMeshProUGUI wechatTitle;
        public TextMeshProUGUI wechatInfo;
        
        public Button exitBtn;
        
        public override void Create()
        {
            scrollRect.PrefabPath = prefabPath;
            BindingSet<CustomerDlgView, CustomerViewModel> bindingSet = this.CreateBindingSet<CustomerDlgView, CustomerViewModel>();
            bindingSet.Bind(scrollRect).For(v => v.Items).To(vm => vm.WorkRecordItemModels);
            bindingSet.Bind(openSubmitBtn).For(v => v.onClick).To(vm => vm.OpenSubmitForm);
            bindingSet.Bind(customerTipsTxt).For(v => v.text).To(vm => vm.CustomerTips);
            bindingSet.Bind(exitBtn).For(v => v.onClick).To(vm => vm.CloseCustomerDlg);
            bindingSet.Build();
            
            OnLocalized();
        }

        private void OnLocalized()
        {
            customerTipsTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.CustomerTips);
            titleTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.ContactTitle);
            wechatTitle.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.WeChatOfficial);
            wechatInfo.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.WeChatOfficialName);
        }
    }
}
