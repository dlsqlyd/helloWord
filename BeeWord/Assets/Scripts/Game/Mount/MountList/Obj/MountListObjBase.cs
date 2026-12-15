//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MountListObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public TextMeshProUGUI e_infoTxt; //root/info_bg/mount_info_bg/e_info_txt
		public TextMeshProUGUI e_attrTxt; //root/info_bg/content/e_attr_txt
		public TextMeshProUGUI e_getMountTxt; //root/info_bg/content/e_get_mount_txt
		public RectTransform e_contentRtf; //root/Scroll View/Viewport/e_content_rtf
		public UIClickEvent e_mountBtn; //root/e_mount_btn
		public TextMeshProUGUI e_mountTxt; //root/e_mount_btn/e_mount_txt
		public override void Init()
		{
			e_mountBtn.AddClickListener(OnMountBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnMountBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
