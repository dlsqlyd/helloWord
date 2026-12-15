//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ToparenaRecordUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public TextMeshProUGUI e_noRecordTxt; //root/e_no_record_txt
		public TextMeshProUGUI e_tipsTxt;
		public REScrollRectBase e_recordScroll; //root/e_record_scroll
		public BaseCell e_recordCell; //root/e_record_scroll/viewport/content/e_record_cell
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_recordScroll.SetOnInstantiateCellAction(OnRecordScrollInit);
			e_recordScroll.SetRefreshAction(OnRecordScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnRecordScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRecordScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ToparenaRecordUIRecordCellBase : BaseCell
	{
		public CircleImage e_headCimg; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/e_head_cimg
		public TextMeshProUGUI e_levelTxt; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/e_level_txt
		public TextMeshProUGUI e_nameTxt; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/e_name_txt
		public TextMeshProUGUI e_serverTxt; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/detail_node/e_server_txt
		public TextMeshProUGUI e_scoreTxt; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/detail_node/score_img/e_score_txt
		public TextMeshProUGUI e_powerTxt; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/power_icon/e_power_txt
		public TextMeshProUGUI e_addScoreTxt; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/add_score_icon/e_add_score_txt
		public GameObject e_atkGo; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/atk_flag/e_atk_go
		public GameObject e_defGo; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/atk_flag/e_def_go
		public TextMeshProUGUI e_atkTipsTxt; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/atk_flag/e_add_score_txt
		public TextMeshProUGUI e_timeTxt; //root/toparena_record_ui/e_record_scroll/viewport/content/e_record_cell/e_time_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
