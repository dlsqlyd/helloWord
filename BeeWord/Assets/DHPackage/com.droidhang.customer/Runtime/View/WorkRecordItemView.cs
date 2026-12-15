using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine.UI;

namespace DH.Customer
{
    public class WorkRecordItemView : BaseItemView
    {
        public TextMeshProUGUI timeTxt;
        public Button openDetailBtn;
        
        public override void Create()
        {
            BindingSet<WorkRecordItemView, WorkRecordItemModel> bindingSet = this.CreateBindingSet<WorkRecordItemView, WorkRecordItemModel>();
            bindingSet.Bind(timeTxt).For(v => v.text).To(vm => vm.ResolveTime);
            bindingSet.Bind(openDetailBtn).For(v => v.onClick).To(vm => vm.OpenDetailCmd);
            bindingSet.Build();
        }
    }
}