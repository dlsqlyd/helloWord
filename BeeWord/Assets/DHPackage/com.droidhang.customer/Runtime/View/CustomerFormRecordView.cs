using System.Collections;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine.UI;

namespace DH.Customer
{
    public class CustomerFormRecordView : BaseView
    {
        public TextMeshProUGUI titleTxt;
        public TextMeshProUGUI customerTipsTxt;
        public TextMeshProUGUI questionTxt;
        public TextMeshProUGUI timeTxt;
        public TextMeshProUGUI questionDesTxt;
        public TextMeshProUGUI picExplainTxt;
        public TextMeshProUGUI replyTitle;
        public Button exitBtn;

        public TextMeshProUGUI questionInfo;
        public TextMeshProUGUI timeInfo;
        public TextMeshProUGUI questionDetail;
        public TextMeshProUGUI replyDetail;

        private IList pictures;

        public IList Pictures
        {
            get => pictures;
            set => pictures = value;
        }

        public override void Create()
        {
            BindingSet<CustomerFormRecordView, CustomerViewModel> bindingSet = this.CreateBindingSet<CustomerFormRecordView, CustomerViewModel>();
            bindingSet.Bind(exitBtn).For(v => v.onClick).To(vm => vm.CloseSubmitRecordDlg);
            // 不再使用客服系统自动下发多语言
            // bindingSet.Bind(timeTxt).For(v => v.text).To(vm => vm.FormConfig.Time);
            // bindingSet.Bind(titleTxt).For(v => v.text).To(vm => vm.FormConfig.Title);
            // bindingSet.Bind(detailTxt).For(v => v.text).To(vm => vm.FormConfig.Detail);
            // bindingSet.Bind(questionTxt).For(v => v.text).To(vm => vm.FormConfig.Question);
            // bindingSet.Bind(questionDesTxt).For(v => v.text).To(vm => vm.FormConfig.QuestionDes);
            // bindingSet.Bind(picExplainTxt).For(v => v.text).To(vm => vm.FormConfig.PictureExplain);

            bindingSet.Bind(questionInfo).For(v => v.text).To(vm => vm.CurrentWorkRecord.QuestionModel.Question);
            bindingSet.Bind(timeInfo).For(v => v.text).To(vm => vm.CurrentWorkRecord.QuestionModel.Time);
            bindingSet.Bind(questionDetail).For(v => v.text).To(vm => vm.CurrentWorkRecord.QuestionModel.QuestionDes);
            bindingSet.Bind(replyDetail).For(v => v.text).To(vm => vm.CurrentWorkRecord.ReplyComment);
            bindingSet.Build();
            OnLocalized();
        }
        
        private void OnLocalized()
        {
            customerTipsTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.CustomerTips);
            titleTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.WorkFeedbackTitle);
            replyTitle.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.ReplyTitle);
            timeTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.TimeTitle);
            questionTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.QuestionTypeTitle);
            questionDesTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.QuestionDesTitle);
            picExplainTxt.text = UCustomer.Instance.GetLocalized(UCustomer18NConfig.PictureTitle);
            
            UCustomer.Instance.UseFontAsset(replyDetail);
            UCustomer.Instance.UseFontAsset(questionDetail);
        }
    }
}