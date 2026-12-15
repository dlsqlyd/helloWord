using Cysharp.Threading.Tasks;
using DH.ComponentUI;
using DH.UIFramework;
using DH.UIFramework.Builder;
using TMPro;
using UnityEngine.UI;

public class AnnouncementDlgView : BaseView
{
    public TextMeshProUGUI TitleText;
    public ScrollRectExtend TabScrollView;
    public TextMeshProUGUI ContentText;
    public Button CloseBtn;
    public Button BgBtn;
    public Button NextNoticeBtn;
    public ScrollRectExtend ContentScrollView;
    
    public override void Create()
    {
        ContentText.text = "";
#if UNITY_WEBGL || WECHAT_MINI
         TitleText.text = "公告";
#else
        TitleText.text = UComponentUI.Instance.Adapter.GetTipContent("AnnounceTitle");
#endif

        
        BindingSet<AnnouncementDlgView, AnnouncementViewModel> bindingSet = this.CreateBindingSet<AnnouncementDlgView, AnnouncementViewModel>();
        
        if(TabScrollView)
        {
            TabScrollView.PrefabPath = "Announcement/Items/AnnouncementTabItem";
            bindingSet.Bind(this.TabScrollView).For(v => v.Items).To(vm => vm.AnnouncementList);
        }
                
        bindingSet.Bind(ContentText).For(v => v.text).ToExpression(vm => GetContent(vm.CurrentAnnouncementItem.Content));
        
        if (CloseBtn)
        {
            bindingSet.Bind(CloseBtn).For(v => v.onClick).To(vm => vm.CloseDlgCmd);
        }
        
        bindingSet.Bind(BgBtn).For(v => v.onClick).To(vm => vm.CloseDlgCmd);

        if (NextNoticeBtn)
        {
            bindingSet.Bind(NextNoticeBtn).For(v => v.onClick).To(vm => vm.NextNoticeCmd);
        }
        
        bindingSet.Build();
    }

    private string GetContent(string content)
    {
        DelayContentScroll().Forget();
        return content;
    }

    private async UniTaskVoid DelayContentScroll()
    {
        await UniTask.Delay(200);
        ContentScrollView.verticalNormalizedPosition = 1;
    }
}
