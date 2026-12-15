using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Spine.Unity;
using System;
namespace Slot.Game
{
	public class MountItemObj : MountItemObjBase
	{
        public SkeletonGraphic skeleton;
        public UIClickEvent click;
        public GameObject effectGo;
        private MountsCfg cfg;
        private Action<int> call;
        public override void Init()
        {
            base.Init();
            click.AddClickListener(OnClick);
        }

        public void SetData(int id)
        {
            cfg = ConfigCenter.MountsCfgColl.GetDataById(id);
            GameUtils.SetTmpTextQltColor(e_nameTxt, cfg.MountsQut);
            e_upGo.SetActive(DataCenter.MountData.MountEntity.Id == id);
            e_lockGo.SetActive(!DataCenter.MountData.IsUnlock(id));
            skeleton.SetSkins(new string[] { $"mount/{cfg.MountsSpine}" });
            int unlockIndex = DataCenter.MountData.IsUnlockCase(id); ;
            bool isUnlock = DataCenter.MountData.IsUnlock(id);
            e_redGo.SetActive(unlockIndex == 0 && !isUnlock);
            GameUtils.SetTmpTextQltColor(e_nameTxt, cfg.MountsQut);
            baseUI.SetImageSprite(e_bgImg, GameConst.ImageMountsPath, $"mounts_bg_down_{cfg.MountsQut}");
        }

        public void SetClick(Action<int> call)
        {
            this.call = call;
        }

        public void Select(bool show)
        {
            e_selectGo.SetActive(show);
        }

        private void OnClick()
        {
            call?.Invoke(cfg.Id);
        }

        public void ShowEffect()
        {
            effectGo.SetActive(false);
            effectGo.SetActive(true);
        }

        public void HideEffect()
        {
            effectGo.SetActive(false);
        }
    }
}
