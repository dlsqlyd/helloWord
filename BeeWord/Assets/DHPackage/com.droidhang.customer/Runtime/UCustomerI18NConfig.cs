using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DH.Customer
{
    public class UCustomer18NConfig
    {
        public static readonly string SubmitSuccess = nameof(SubmitSuccess);
        public static readonly string AlreadySubmit = nameof(AlreadySubmit);
        public static readonly string LoadHistoryFailed = nameof(LoadHistoryFailed);
        public static readonly string CustomerTips = nameof(CustomerTips);
        public static readonly string ReplyTitle = nameof(ReplyTitle);
        public static readonly string WeChatOfficial = nameof(WeChatOfficial);
        public static readonly string WeChatOfficialName = nameof(WeChatOfficialName);
        public static readonly string ViewReplyTitle = nameof(ViewReplyTitle);
        public static readonly string QuestionTypeTitle = nameof(QuestionTypeTitle);
        public static readonly string TimeTitle = nameof(TimeTitle);
        public static readonly string QuestionDesTitle = nameof(QuestionDesTitle);
        public static readonly string PictureTitle = nameof(PictureTitle);
        public static readonly string WorkFeedbackTitle = nameof(WorkFeedbackTitle);
        public static readonly string ConfirmTitle = nameof(ConfirmTitle);
        public static readonly string SubmitTitle = nameof(SubmitTitle);
        public static readonly string ContactTitle = nameof(ContactTitle);
        public static readonly string CancelTitle = nameof(CancelTitle);
        public static readonly string RetryTitle = nameof(RetryTitle);
        public static readonly string ConnectFailed = nameof(ConnectFailed);
        public static readonly string SendMsgFailed = nameof(SendMsgFailed);
        
        public static readonly Dictionary<string, UCustomerI18NItem> KeyMap = new () 
        {
            {SubmitSuccess, new UCustomerI18NItem() {I18NKey = "customer_toast_1", Default = "提交客服工单成功"}},
            {AlreadySubmit, new UCustomerI18NItem() {I18NKey = "customer_toast_2", Default = "客服工单处理中，暂时无法提交新的工单"}},
            {LoadHistoryFailed, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "工单数据获取失败，请尝试重新进入客服界面"}},
            {WeChatOfficial, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "公众号:"}},
            {WeChatOfficialName, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "放置奇兵极速版"}},
            {ViewReplyTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "【点击查看处理结果】"}},
            {QuestionTypeTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "问题类型:"}},
            {TimeTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "发生时间:"}},
            {QuestionDesTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "问题描述:"}},
            {PictureTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "截图说明:"}},
            {ReplyTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "处理回复:"}},
            {WorkFeedbackTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "表单反馈"}},
            {ConfirmTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "确定"}},
            {SubmitTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "提交客服表单"}},
            {ContactTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "联系我们"}},
            {CancelTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "取消"}},
            {RetryTitle, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "重试"}},
            {ConnectFailed, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "网络连接失败，请稍后重试"}},
            {SendMsgFailed, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "网络状况不佳，请稍后重试"}},
            {CustomerTips, new UCustomerI18NItem() {I18NKey = string.Empty, Default = "\t亲爱的玩家您好，请您按照以下方式填写问题表单，我们会有专人为您核查处理，问题解决后您可以在提交表单下方查看处理结果。"}},
        };
    }

    public class UCustomerI18NItem
    {
        public string I18NKey;
        public string Default = string.Empty;
    }
}