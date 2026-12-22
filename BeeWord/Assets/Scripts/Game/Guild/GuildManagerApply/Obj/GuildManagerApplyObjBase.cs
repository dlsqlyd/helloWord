#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildManagerApplyObjBase : UIObject
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/title_bg/e_title_txt
		public UIClickEvent e_verifyBtn; //root/content/e_verify_btn
		public TextMeshProUGUI e_verifyBtnTxt; //root/content/e_verify_btn/e_verify_btn_txt
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public UIClickEvent e_allRefuseBtn; //root/content/bottome_node/e_all_refuse_btn
		public TextMeshProUGUI e_allRefuseBtnTxt; //root/content/bottome_node/e_all_refuse_btn/e_all_refuse_btn_txt
		public UIClickEvent e_allAgreeBtn; //root/content/bottome_node/e_all_agree_btn
		public TextMeshProUGUI e_allAgreeBtnTxt; //root/content/bottome_node/e_all_agree_btn/e_all_agree_btn_txt
		public GameObject e_noDataGo; //root/content/e_no_data_go
		public TextMeshProUGUI e_noDataTxt; //root/content/e_no_data_go/e_no_data_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_verifyBtn.AddClickListener(OnVerifyBtn);
			e_allRefuseBtn.AddClickListener(OnAllRefuseBtn);
			e_allAgreeBtn.AddClickListener(OnAllAgreeBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnVerifyBtn()
		{
		}
		protected virtual void OnAllRefuseBtn()
		{
		}
		protected virtual void OnAllAgreeBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildManagerApplyObjCellBase : BaseCell
	{
		public TextMeshProUGUI e_levelTxt; //root/guild_manager_apply_obj/content/e_scroll/viewport/content/e_cell/level_node/e_level_txt
		public TextMeshProUGUI e_nameTxt; //root/guild_manager_apply_obj/content/e_scroll/viewport/content/e_cell/e_name_txt
		public TextMeshProUGUI e_powerTxt; //root/guild_manager_apply_obj/content/e_scroll/viewport/content/e_cell/power_node/e_power_txt
		public TextMeshProUGUI e_timeTxt; //root/guild_manager_apply_obj/content/e_scroll/viewport/content/e_cell/e_time_txt
		public UIClickEvent e_refuseBtn; //root/guild_manager_apply_obj/content/e_scroll/viewport/content/e_cell/e_refuse_btn
		public UIClickEvent e_agreeBtn; //root/guild_manager_apply_obj/content/e_scroll/viewport/content/e_cell/e_agree_btn
		public virtual void Init()
		{
			e_refuseBtn.AddClickListener(OnRefuseBtn);
			e_agreeBtn.AddClickListener(OnAgreeBtn);
		}
		protected virtual void OnRefuseBtn()
		{
		}
		protected virtual void OnAgreeBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
