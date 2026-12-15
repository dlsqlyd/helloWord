//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemAmuletItemObjBase : UIObject
	{
		public Image e_qualityImg; //root/e_quality_img
		public Image e_iconImg; //root/e_icon_img
		public TextMeshProUGUI e_levelTxt; //root/e_level_txt
		public TextMeshProUGUI e_stageTxt; //root/e_stage_txt
		public TextMeshProUGUI e_nameTxt; //root/e_name_txt
		public GameObject e_weardGo; //root/e_weard_go
		public GameObject e_lockGo; //root/e_lock_go
		public TextMeshProUGUI e_lockTxt; //root/e_lock_go/e_lock_txt
		public GameObject e_redpointGo; //root/e_redpoint_go
		public UIClickEvent e_btn; //root/e_btn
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
