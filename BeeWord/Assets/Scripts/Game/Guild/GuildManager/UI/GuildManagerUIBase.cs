#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildManagerUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public override void Init()
		{
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
