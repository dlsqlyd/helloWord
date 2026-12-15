using System.Collections.Generic;
using System.Text;
using DH.Customer.Model;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;

namespace DH.Customer
{
    public class WorkRecordItemModel : ObservableObject
    {
        /// <summary>
        /// 用户发起的工单信息
        /// </summary>
        private SubmitFormItemModel questionModel;
        /// <summary>
        /// 客服回复的消息
        /// </summary>
        private string replyComment;
        /// <summary>
        /// 客服解决问题的时间
        /// </summary>
        private string resolveTime;
        
        public string ReplyComment => replyComment;

        /// <summary>
        /// 用户发起的工单信息
        /// </summary>
        public SubmitFormItemModel QuestionModel => questionModel;

        public string ResolveTime => resolveTime;
        
        public RelayCommand OpenDetailCmd { get; set; }

        public WorkRecordItemModel(List<CommentInfo> reply, CommentInfo question)
        {
            questionModel = SubmitFormItemModel.CreateFromJson(question.Content);
            StringBuilder stringBuilder = new StringBuilder();
            int count = reply.Count;
            for (int index = count - 1; index >= 0; index--)
            {
                var item = reply[index];
                long timeValue = long.Parse(item.Time);
                resolveTime = CustomerUtil.ConvertFromUnixTimestamp(timeValue).ToLocalTime().ToString("yyyy-MM-dd HH:mm");
                stringBuilder.AppendLine(item.Content);
            }
            replyComment = stringBuilder.ToString();
        }
    }
}