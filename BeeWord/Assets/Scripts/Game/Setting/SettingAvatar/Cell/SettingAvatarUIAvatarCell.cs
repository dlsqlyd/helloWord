#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SettingAvatarUIAvatarCell : SettingAvatarUIAvatarCellBase
	{
		public AvatarObj avatarObj;
		public GameObject newGo;

		public override void Init()
		{
			base.Init();
			
			avatarObj.Init();
			avatarObj.SetBaseUI(baseUI);
		}

		public void Refresh(AvatarDataEntity entity)
		{
			avatarObj.Refresh(entity.Cfg.Id);
			e_selectedGo.gameObject.SetActive(false);
			e_lockGo.gameObject.SetActive(!entity.IsUnLock());
			newGo.gameObject.SetActive(entity.IsNew);
		}
	}
}

#endif  // [disabled]
