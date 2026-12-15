using System.Collections.Generic;
using System.Reflection;
using DH.UIFramework.Observables;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.Scripting;

namespace DH.Customer.Model
{
    [Preserve]
    public class SubmitFormItemModel : ObservableObject
    {
        public class FormItem
        {
            public string Field;
            [Preserve]
            public string Name;
            public object Value;
        }

        private List<FormItem> form;
        private string question;
        private string time;
        private string questionDes;
        private List<string> pictureExplain;

        public SubmitFormItemModel()
        {
            pictureExplain = new List<string>();
            form = new List<FormItem>();
        }

        [JsonIgnore]
        [Preserve]
        public string Question
        {
            get => question;
            set => Set(ref question,value);
        }

        [JsonIgnore]
        public string Time
        {
            get => time;
            
            [Preserve]
            set => Set(ref time,value);
        }

        [JsonIgnore]
        public string QuestionDes
        {
            get => questionDes;
            [Preserve]
            set => Set(ref questionDes,value);
        }

        [JsonIgnore]
        public List<string> PictureExplain
        {
            get => pictureExplain;
            set => pictureExplain = value;
        }

        [Preserve]
        public List<FormItem> Form
        {
            get => form;
            set => form = value;
        }

        /// <summary>
        /// 将表单数据转化为对象，方便进行数据展示
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public static SubmitFormItemModel CreateFromJson(string json)
        {
            var model = Newtonsoft.Json.JsonConvert.DeserializeObject<SubmitFormItemModel>(json,SnakeCaseConverterSetting.Default);
            foreach (var item in model.form)
            {
                var field = CamelCaseConvertersSetting.ContractResolver.GetResolvedPropertyName(item.Field);
                var property =
                    typeof(SubmitFormItemModel).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic);
                if (field == nameof(pictureExplain))
                {
                    property?.SetValue(model, (item.Value as JArray).ToObject<List<string>>());
                }
                else
                {
                    property?.SetValue(model, item.Value);
                }
            }

            return model;
        }
        
        public string GetMsgJson(FormConfig formConfig)
        {
            form = new List<FormItem>();
            form.Add(new FormItem()
            {
                Field = nameof(Question),
                Value = Question,
                Name = formConfig.Question,
            });
            form.Add(new FormItem()
            {
                Field = nameof(Time),
                Value = Time,
                Name = formConfig.Time,
            });
            form.Add(new FormItem()
            {
                Field = nameof(QuestionDes),
                Value = QuestionDes,
                Name = formConfig.QuestionDes,
            });
            form.Add(new FormItem()
            {
                Field = nameof(PictureExplain),
                Value = new List<string>(),
                Name = formConfig.PictureExplain,
            });
            foreach (var item in form)
            {
                item.Field = CamelCaseConvertersSetting.ContractResolver.GetResolvedPropertyName(item.Field);
            }
            return Newtonsoft.Json.JsonConvert.SerializeObject(this,SnakeCaseConverterSetting.Default);
        }
    }
}