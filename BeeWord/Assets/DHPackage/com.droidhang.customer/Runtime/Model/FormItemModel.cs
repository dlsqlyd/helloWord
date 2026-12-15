using DH.UIFramework.Observables;
using UnityEngine.Scripting;

[assembly: Preserve]

namespace DH.Customer.Model
{
    public class FormConfig
    {
        [Preserve]
        public string Title;
        [Preserve]
        public string Detail;
        public string Question;
        public string Time;
        public string QuestionDes;
        public string PictureExplain;
        public string Button;
        [Preserve]
        public string Feedback;
    }

    public class FormItemModel : ObservableObject,IDropdownItem
    {
        private string title;
        private long key;

        public string Title
        {
            get => title;
            [Preserve]
            set => Set(ref title,value);
        }

        [Preserve]
        public long Key
        {
            get => key;
            set => Set(ref key,value);
        }

        public string Name => Title;
    }
}