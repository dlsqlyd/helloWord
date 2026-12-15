//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildFlagObjBase : UIObject
	{
		public Image e_flagImg; //root/e_flag_img
		public Image e_patternImg; //root/e_pattern_img
		public GameObject e_levelGo; //root/e_level_go
		public TextMeshProUGUI e_levelTxt; //root/e_level_go/e_level_txt
		public UIClickEvent e_changeBtn; //root/e_change_btn
		public override void Init()
		{
			e_changeBtn.AddClickListener(OnChangeBtn);
		}
		protected virtual void OnChangeBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
