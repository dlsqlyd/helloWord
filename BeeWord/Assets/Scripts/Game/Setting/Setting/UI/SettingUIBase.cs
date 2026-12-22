#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SettingUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_expProgressImg; //root/bg/player_node/player_info/GameObject/exp_node/exp_progress_bg/e_exp_progress_img
		public TextMeshProUGUI e_expTxt; //root/bg/player_node/player_info/GameObject/exp_node/exp_progress_bg/e_exp_progress_img/e_exp_txt
		public TextMeshProUGUI e_levelTxt; //root/bg/player_node/player_info/GameObject/level_bg/e_level_txt
		public TextMeshProUGUI e_powerTxt; //root/bg/player_node/player_info/power_item/e_power_txt
		public UIClickEvent e_playerNameBtn; //root/bg/player_node/player_name/e_player_name_btn
		public TextMeshProUGUI e_playerNameTxt; //root/bg/player_node/player_name/e_player_name_txt
		public UIClickEvent e_idBtn; //root/bg/player_node/id/e_id_btn
		public TextMeshProUGUI e_idTxt; //root/bg/player_node/id/e_id_txt
		public TextMeshProUGUI e_serverTxt; //root/bg/player_node/server/e_server_txt
		public TextMeshProUGUI e_titleTxt; //root/bg/player_node/title/e_title_txt
		public TextMeshProUGUI e_allianceTxt; //root/bg/player_node/alliance/e_alliance_txt
		public TextMeshProUGUI e_settingTxt; //root/bg/setting_node/e_setting_txt
		public TextMeshProUGUI e_musicTitleTxt; //root/bg/setting_node/music_node/e_music_title_txt
		public TextMeshProUGUI e_musicTxt; //root/bg/setting_node/music_node/e_music_txt
		public TextMeshProUGUI e_soundTitleTxt; //root/bg/setting_node/sound_node/e_sound_title_txt
		public TextMeshProUGUI e_soundTxt; //root/bg/setting_node/sound_node/e_sound_txt
		public TextMeshProUGUI e_noiseTitleTxt; //root/bg/setting_node/noise_node/e_noise_title_txt
		public UIClickEvent e_noiseBtn; //root/bg/setting_node/noise_node/e_noise_btn
		public Image e_noiseBgImg; //root/bg/setting_node/noise_node/e_noise_btn/e_noise_bg_img
		public TextMeshProUGUI e_noiseStatusTxt; //root/bg/setting_node/noise_node/e_noise_btn/e_noise_status_txt
		public TextMeshProUGUI e_langTitleTxt; //root/bg/setting_node/language_bg/e_lang_title_txt
		public UIClickEvent e_languageBtn; //root/bg/setting_node/language_bg/e_language_btn
		public TextMeshProUGUI e_langNameTxt; //root/bg/setting_node/language_bg/e_language_btn/e_langName_txt
		public RectTransform e_langArrowRtf; //root/bg/setting_node/language_bg/e_language_btn/e_langArrow_rtf
		public TextMeshProUGUI e_btnTxt; //root/bg/setting_node/e_btn_txt
		public UIClickEvent e_noticeBtn; //root/bg/setting_node/e_notice_btn
		public TextMeshProUGUI e_noticeTxt; //root/bg/setting_node/e_notice_btn/e_notice_txt
		public UIClickEvent e_mailBtn; //root/bg/setting_node/e_mail_btn
		public TextMeshProUGUI e_mailBtnTxt; //root/bg/setting_node/e_mail_btn/e_mail_btn_txt
		public UIClickEvent e_customerServiceBtn; //root/bg/setting_node/e_customer_service_btn
		public TextMeshProUGUI e_customerServiceBtnTxt; //root/bg/setting_node/e_customer_service_btn/e_customer_service_btn_txt
		public UIClickEvent e_loginOutBtn; //root/bg/setting_node/e_login_out_btn
		public TextMeshProUGUI e_loginOutTxt; //root/bg/setting_node/e_login_out_btn/e_login_out_txt
		public UIClickEvent e_policyBtn; //root/bg/setting_node/e_policy_btn
		public TextMeshProUGUI e_policyTxt; //root/bg/setting_node/e_policy_btn/e_policy_txt
		public UIClickEvent e_agreementBtn; //root/bg/setting_node/e_agreement_btn
		public TextMeshProUGUI e_agreementTxt; //root/bg/setting_node/e_agreement_btn/e_agreement_txt
		public UIClickEvent e_lanCloseBtn; //root/e_lanClose_btn
		public REScrollRectBase e_langScroll; //root/e_lanClose_btn/e_lang_scroll
		public BaseCell e_langCell; //root/e_lanClose_btn/e_lang_scroll/Viewport/Content/e_lang_cell
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_playerNameBtn.AddClickListener(OnPlayerNameBtn);
			e_idBtn.AddClickListener(OnIdBtn);
			e_noiseBtn.AddClickListener(OnNoiseBtn);
			e_languageBtn.AddClickListener(OnLanguageBtn);
			e_noticeBtn.AddClickListener(OnNoticeBtn);
			e_mailBtn.AddClickListener(OnMailBtn);
			e_customerServiceBtn.AddClickListener(OnCustomerServiceBtn);
			e_loginOutBtn.AddClickListener(OnLoginOutBtn);
			e_policyBtn.AddClickListener(OnPolicyBtn);
			e_agreementBtn.AddClickListener(OnAgreementBtn);
			e_lanCloseBtn.AddClickListener(OnLanCloseBtn);
			e_langScroll.SetOnInstantiateCellAction(OnLangScrollInit);
			e_langScroll.SetRefreshAction(OnLangScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnPlayerNameBtn()
		{
		}
		protected virtual void OnIdBtn()
		{
		}
		protected virtual void OnNoiseBtn()
		{
		}
		protected virtual void OnLanguageBtn()
		{
		}
		protected virtual void OnNoticeBtn()
		{
		}
		protected virtual void OnMailBtn()
		{
		}
		protected virtual void OnCustomerServiceBtn()
		{
		}
		protected virtual void OnLoginOutBtn()
		{
		}
		protected virtual void OnPolicyBtn()
		{
		}
		protected virtual void OnAgreementBtn()
		{
		}
		protected virtual void OnLanCloseBtn()
		{
		}
		protected virtual void OnLangScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnLangScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class SettingUILangCellBase : BaseCell
	{
		public UIClickEvent e_langSelectBtn; //root/setting_ui/e_lanClose_btn/e_lang_scroll/Viewport/Content/e_lang_cell/e_langSelect_btn
		public GameObject e_selectedGo; //root/setting_ui/e_lanClose_btn/e_lang_scroll/Viewport/Content/e_lang_cell/e_selected_go
		public TextMeshProUGUI e_langNameTxt; //root/setting_ui/e_lanClose_btn/e_lang_scroll/Viewport/Content/e_lang_cell/e_langName_txt
		public virtual void Init()
		{
			e_langSelectBtn.AddClickListener(OnLangSelectBtn);
		}
		protected virtual void OnLangSelectBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
