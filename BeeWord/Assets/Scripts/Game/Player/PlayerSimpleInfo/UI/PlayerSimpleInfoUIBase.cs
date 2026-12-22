#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PlayerSimpleInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_powerTxt; //root/content/player_info_node/power_node/e_power_txt
		public TextMeshProUGUI e_levelTxt; //root/content/player_info_node/level_node/e_level_txt
		public TextMeshProUGUI e_nameTxt; //root/content/player_info_node/e_name_txt
		public TextMeshProUGUI e_idTxt; //root/content/player_info_node/e_id_txt
		public TextMeshProUGUI e_serverTxt; //root/content/player_info_node/e_server_txt
		public TextMeshProUGUI e_titleTxt; //root/content/player_info_node/e_title_txt
		public TextMeshProUGUI e_guildNameTxt; //root/content/player_info_node/e_guild_name_txt
		public UIClickEvent e_copyBtn; //root/content/player_info_node/e_copy_btn
		public RectTransform e_btnsLayoutRtf; //root/content/e_btns_layout_rtf
		public UIClickEvent e_kickOutBtn; //root/content/e_btns_layout_rtf/e_kick_out_btn
		public TextMeshProUGUI e_kickOutBtnTxt; //root/content/e_btns_layout_rtf/e_kick_out_btn/e_kick_out_btn_txt
		public UIClickEvent e_appointBtn; //root/content/e_btns_layout_rtf/e_appoint_btn
		public TextMeshProUGUI e_appointBtnTxt; //root/content/e_btns_layout_rtf/e_appoint_btn/e_appoint_btn_txt
		public UIClickEvent e_revokeBtn; //root/content/e_btns_layout_rtf/e_revoke_btn
		public TextMeshProUGUI e_revokeBtnTxt; //root/content/e_btns_layout_rtf/e_revoke_btn/e_revoke_btn_txt
		public UIClickEvent e_transferBtn; //root/content/e_btns_layout_rtf/e_transfer_btn
		public TextMeshProUGUI e_transferBtnTxt; //root/content/e_btns_layout_rtf/e_transfer_btn/e_transfer_btn_txt
		public UIClickEvent e_blockBtn; //root/content/e_btns_layout_rtf/e_block_btn
		public TextMeshProUGUI e_blockBtnTxt; //root/content/e_btns_layout_rtf/e_block_btn/e_block_btn_txt
		public UIClickEvent e_unBlockBtn; //root/content/e_btns_layout_rtf/e_un_block_btn
		public TextMeshProUGUI e_unBlockBtnTxt; //root/content/e_btns_layout_rtf/e_un_block_btn/e_un_block_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_copyBtn.AddClickListener(OnCopyBtn);
			e_kickOutBtn.AddClickListener(OnKickOutBtn);
			e_appointBtn.AddClickListener(OnAppointBtn);
			e_revokeBtn.AddClickListener(OnRevokeBtn);
			e_transferBtn.AddClickListener(OnTransferBtn);
			e_blockBtn.AddClickListener(OnBlockBtn);
			e_unBlockBtn.AddClickListener(OnUnBlockBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnCopyBtn()
		{
		}
		protected virtual void OnKickOutBtn()
		{
		}
		protected virtual void OnAppointBtn()
		{
		}
		protected virtual void OnRevokeBtn()
		{
		}
		protected virtual void OnTransferBtn()
		{
		}
		protected virtual void OnBlockBtn()
		{
		}
		protected virtual void OnUnBlockBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
