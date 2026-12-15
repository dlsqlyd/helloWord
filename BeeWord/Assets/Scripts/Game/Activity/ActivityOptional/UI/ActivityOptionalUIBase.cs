//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityOptionalUIBase : BaseUI
	{
		public TextMeshProUGUI e_tagTxt; //root/halloween/tag/e_tag_txt
		public GameObject e_safeGo; //root/e_safe_go
		public Image e_lanTitleImg; //root/e_safe_go/e_lan_title_img
		public TextMeshProUGUI e_refreshTimeTxt; //root/e_safe_go/time_node/bg/e_refresh_time_txt
		public TextMeshProUGUI e_descTxt; //root/e_safe_go/e_desc_txt
		public REScrollRectBase e_giftScroll; //root/e_gift_scroll
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_giftScroll.SetOnInstantiateCellAction(OnGiftScrollInit);
			e_giftScroll.SetRefreshAction(OnGiftScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnGiftScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGiftScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
