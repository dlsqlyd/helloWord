#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildManagerLogObjBase : UIObject
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/title_bg/e_title_txt
		public ScrollRect e_uscroll; //root/content/e_uscroll
		public BaseCell e_cell; //root/content/e_uscroll/viewport/content/e_cell
		public GameObject e_noneDataGo; //root/content/e_none_data_go
		public TextMeshProUGUI e_noneDataTxt; //root/content/e_none_data_go/e_none_data_txt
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
	public class GuildManagerLogObjCellBase : BaseCell
	{
		public TextMeshProUGUI e_titlteTimeTxt; //root/guild_manager_log_obj/content/e_uscroll/viewport/content/e_cell/time_img/e_titlte_time_txt
		public RectTransform e_logContentLayoutRtf; //root/guild_manager_log_obj/content/e_uscroll/viewport/content/e_cell/e_log_content_layout_rtf
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
