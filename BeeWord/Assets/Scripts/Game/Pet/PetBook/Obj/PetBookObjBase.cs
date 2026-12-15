//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetBookObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public Image e_topBgImg; //root/e_safe_go/bg/e_top_bg_img
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public REScrollRectBase e_scroll; //root/e_safe_go/e_scroll
		public BaseCell e_cell; //root/e_safe_go/e_scroll/viewport/content/e_cell
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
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
	public class PetBookObjCellBase : BaseCell
	{
		public GameObject e_gotBgMaskGo; //root/pet_book_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_got_bg_mask_go
		public RectTransform e_petNodeRtf; //root/pet_book_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_pet_node_rtf
		public TextMeshProUGUI e_titleTxt; //root/pet_book_obj/e_safe_go/e_scroll/viewport/content/e_cell/e_title_txt
		public GameObject e_gotGo; //root/pet_book_obj/e_safe_go/e_scroll/viewport/content/e_cell/reward_node/e_got_go
		public TextMeshProUGUI e_gotRewardTxt; //root/pet_book_obj/e_safe_go/e_scroll/viewport/content/e_cell/reward_node/e_got_go/e_got_reward_txt
		public UIClickEvent e_rewardBtn; //root/pet_book_obj/e_safe_go/e_scroll/viewport/content/e_cell/reward_node/e_reward_btn
		public TextMeshProUGUI e_rewardBtnTxt; //root/pet_book_obj/e_safe_go/e_scroll/viewport/content/e_cell/reward_node/e_reward_btn/e_reward_btn_txt
		public GameObject e_redPointGo; //root/pet_book_obj/e_safe_go/e_scroll/viewport/content/e_cell/reward_node/e_reward_btn/e_red_point_go
		public virtual void Init()
		{
			e_rewardBtn.AddClickListener(OnRewardBtn);
		}
		protected virtual void OnRewardBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
