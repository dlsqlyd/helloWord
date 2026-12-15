//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityTurkeyGiftObjBase : UIObject
	{
		public Image e_titleImg; //root/e_title_img
		public TextMeshProUGUI e_timeTxt; //root/time_node/e_time_txt
		public GameObject e_safeGo; //root/e_safe_go
		public RectTransform e_paperBgRtf; //root/content/e_paper_bg_rtf
		public REScrollRectBase e_giftScroll; //root/content/e_gift_scroll
		public BaseCell e_giftCell; //root/content/e_gift_scroll/Viewport/Content/e_gift_cell
		public override void Init()
		{
			e_giftScroll.SetOnInstantiateCellAction(OnGiftScrollInit);
			e_giftScroll.SetRefreshAction(OnGiftScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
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
	public class ActivityTurkeyGiftObjGiftCellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
