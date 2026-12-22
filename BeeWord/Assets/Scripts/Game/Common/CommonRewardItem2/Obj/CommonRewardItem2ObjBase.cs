#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonRewardItem2ObjBase : UIObject
	{
		public UIClickEvent e_btn; //root/e_btn
		public Image e_qualityImg; //root/e_btn/e_quality_img
		public Image e_iconImg; //root/e_btn/e_icon_img
		public TextMeshProUGUI e_numTxt; //root/e_btn/e_num_txt
		public Image e_jobImg; //root/e_btn/e_job_img
		public GameObject e_effectGo; //root/e_btn/e_effect_go
		public override void Init()
		{
			e_btn.AddClickListener(OnBtn);
		}
		protected virtual void OnBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
