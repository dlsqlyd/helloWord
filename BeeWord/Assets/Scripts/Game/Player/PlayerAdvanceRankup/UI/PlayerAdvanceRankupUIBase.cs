#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PlayerAdvanceRankupUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_tipsTxt; //root/bottom/e_tips_txt
		public Image e_rankUpImg; //root/layout/top/e_rank_up_img
		public TextMeshProUGUI e_stageTxt; //root/layout/top/stage/e_stage_txt
		public GameObject e_middleGo; //root/layout/e_middle_go
		public TextMeshProUGUI e_hangupTxt; //root/layout/bottom/e_hangup_txt
		public TextMeshProUGUI e_boostTitleTxt; //root/layout/bottom/boost_title/e_boost_title_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
