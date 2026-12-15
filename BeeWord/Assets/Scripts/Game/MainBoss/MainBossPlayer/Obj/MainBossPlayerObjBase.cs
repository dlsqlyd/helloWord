//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainBossPlayerObjBase : UIObject
	{
		public GameObject e_haveRankGo; //root/e_have_rank_go
		public TextMeshProUGUI e_nameTxt; //root/e_have_rank_go/e_name_txt
		public TextMeshProUGUI e_levelTxt; //root/e_have_rank_go/e_level_txt
		public TextMeshProUGUI e_titleTxt; //root/e_have_rank_go/e_title_txt
		public TextMeshProUGUI e_guildTxt; //root/e_have_rank_go/e_guild_txt
		public TextMeshProUGUI e_serverTxt; //root/e_have_rank_go/e_server_txt
		public RectTransform e_scoreNodeLayoutRtf; //root/e_have_rank_go/e_score_node_layout_rtf
		public Image e_itemIconImg; //root/e_have_rank_go/e_score_node_layout_rtf/e_item_icon_img
		public TextMeshProUGUI e_chapterTxt; //root/e_have_rank_go/e_score_node_layout_rtf/e_chapter_txt
		public UIClickEvent e_roleInfoBtn; //root/e_have_rank_go/e_role_info_btn
		public override void Init()
		{
			e_roleInfoBtn.AddClickListener(OnRoleInfoBtn);
		}
		protected virtual void OnRoleInfoBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
