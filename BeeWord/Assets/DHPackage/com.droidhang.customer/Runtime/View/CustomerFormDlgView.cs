using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine.UI;

namespace DH.Customer
{
    public class CustomerFormDlgView : BaseView
    {
        public TextMeshProUGUI customerTipsTxt;
        public TextMeshProUGUI titleTxt;
        public TextMeshProUGUI questionTxt;
        public TextMeshProUGUI timeTxt;
        public TextMeshProUGUI questionDesTxt;
        public TextMeshProUGUI picExplainTxt;
        public TextMeshProUGUI submitBtnTxt;
        public TextMeshProUGUI feedbackTxt;
        public DropdownBinder dropdownBinder;
        public SelectImageControl selectImageBtn;
        public SelectDateControl selectDateControl;
        public TMP_InputField questionInput;
        public Button submitBtn;
        public Button exitBtn;
        
        public override void Create()
        {
            BindingSet<CustomerFormDlgView, CustomerViewModel> bindingSet = this.CreateBindingSet<CustomerFormDlgView, CustomerViewModel>();
            bindingSet.Bind(customerTipsTxt).For(v => v.text).To(vm => vm.CustomerTips);
            bindingSet.Bind(exitBtn).For(v => v.onClick).To(vm => vm.CloseSubmitDlg);
            // bindingSet.Bind(timeTxt).For(v => v.text).To(vm => vm.FormConfig.Time);
            // bindingSet.Bind(titleTxt).For(v => v.text).To(vm => vm.FormConfig.Title);
            // bindingSet.Bind(detailTxt).For(v => v.text).To(vm => vm.FormConfig.Detail);
            // bindingSet.Bind(questionTxt).For(v => v.text).To(vm => vm.FormConfig.Question);
            // bindingSet.Bind(questionDesTxt).For(v => v.text).To(vm => vm.FormConfig.QuestionDes);
            // bindingSet.Bind(picExplainTxt).For(v => v.text).To(vm => vm.FormConfig.PictureExplain);
            bindingSet.Bind(submitBtnTxt).For(v => v.text).To(vm => vm.FormConfig.Button);
            bindingSet.Bind(dropdownBinder).For(v => v.Items).To(vm => vm.FormItemModels);
            bindingSet.Bind(selectImageBtn).For(v => v.Items).To(vm => vm.SubmitFormItemModel.PictureExplain);
            bindingSet.Bind(dropdownBinder).For(v => v.ValueText,v=>v.onValueChanged)
                .To(vm => vm.SubmitFormItemModel.Question).OneWayToSource();
            //bindingSet.Bind(feedbackTxt).For(v => v.text).To(vm => vm.FormConfig.Feedback);
            bindingSet.Bind(selectDateControl).For(v => v.Date,v=>v.onValueChanged)
                .To(vm => vm.SubmitFormItemModel.Time).OneWayToSource();
            bindingSet.Bind(questionInput).For(v => v.text,v=>v.onValueChanged)
                .To(vm => vm.SubmitFormItemModel.QuestionDes).OneWayToSource();
            bindingSet.Bind(submitBtn).For(v => v.onClick).To(vm => vm.SubmitForm);
            bindingSet.Build();
            
            OnLocalized();
        }
        
        private void OnLocalized()
        {
            customerTipsTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.CustomerTips);
            titleTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.WorkFeedbackTitle);
            timeTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.TimeTitle);
            questionTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.QuestionTypeTitle);
            questionDesTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.QuestionDesTitle);
            picExplainTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.PictureTitle);
            
            UCustomer.Instance.UseFontAsset(questionInput.textComponent);
        }
    }
}