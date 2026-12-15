//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityNewPlayerObjBase : UIObject
	{
		public TextMeshProUGUI e_msgTxt; //root/bg2/msg_bg/e_msg_txt
		public REScrollRectBase e_giftScroll; //root/bg2/e_gift_scroll
		public GameObject e_safeGo; //root/centerBg/e_safe_go
		public RectTransform e_timeNodeRtf; //root/centerBg/e_safe_go/e_timeNode_rtf
		public TextMeshProUGUI e_timeTxt; //root/centerBg/e_safe_go/e_timeNode_rtf/e_time_txt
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
}
