#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MailContentUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_contentTitleTxt; //root/bg/e_contentTitle_txt
		public RectTransform e_infoRtf; //root/e_info_rtf
		public TextMeshProUGUI e_contentTxt; //root/e_info_rtf/Scroll View/Viewport/Content/e_content_txt
		public TextMeshProUGUI e_authorTxt; //root/e_info_rtf/e_author_txt
		public GameObject e_rewardNodeGo; //root/bottom_layout/e_rewardNode_go
		public TextMeshProUGUI e_rewardTitleTxt; //root/bottom_layout/e_rewardNode_go/title/e_rewardTitle_txt
		public UIClickEvent e_claimAllBtn; //root/claimAll_btn/e_claimAll_btn
		public TextMeshProUGUI e_claimAllTxt; //root/claimAll_btn/e_claimAll_btn/e_claimAll_txt
		public UIClickEvent e_deleteReadBtn; //root/deleteRead_btn/e_deleteRead_btn
		public TextMeshProUGUI e_deleteReadTxt; //root/deleteRead_btn/e_deleteRead_btn/e_deleteRead_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_claimAllBtn.AddClickListener(OnClaimAllBtn);
			e_deleteReadBtn.AddClickListener(OnDeleteReadBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnClaimAllBtn()
		{
		}
		protected virtual void OnDeleteReadBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
