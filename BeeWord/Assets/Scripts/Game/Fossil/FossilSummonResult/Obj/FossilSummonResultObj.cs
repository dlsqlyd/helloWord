using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
namespace Slot.Game
{
	public class FossilSummonResultObj : FossilSummonResultObjBase
	{
        public UIEffect[] QualityEffects;
        private FossilDataHub dataHub => DataCenter.FossilData;
        private int baseQuality = 3; // 显示特效最低品质
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int itemId, long itemValue)
        {
            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(itemId);
            var itemLanCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(itemId);
            bool isShadow = itemCfg.ShowType == (int)ItemShowType.FossilShadow;
            e_itemGo.SetActive(!isShadow);
            e_fossilShadowGo.SetActive(isShadow);
            int quality = itemCfg.Qlt;

            if (isShadow)
            {
                GameUtils.SetTmpTextQltColor(e_fossilNameTxt, quality);
                e_fossilNameTxt.text = itemLanCfg.Name;
                GameUtils.SetIconQuality(baseUI, e_fossilQulityImg, quality);
                e_shadowNumTxt.text = $"x{itemValue}";
                baseUI.SetImageSprite(e_fossilIconImg, GameConst.IconItemPath, itemCfg.Icon);
            }
            else
            {
                GameUtils.SetTmpTextQltColor(e_itemNameTxt, quality);
                e_itemNameTxt.text = itemLanCfg.Name;
                e_itemNumTxt.text = $"x{itemValue}";
                GameUtils.SetIconQuality(baseUI, e_itemQulityImg, quality);
                baseUI.SetImageSprite(e_itemIconImg, GameConst.IconItemPath, itemCfg.Icon);
            }

            int idx = quality - baseQuality;
            for (int i = 0; i < QualityEffects.Length; i++)
            { 
                var effect = QualityEffects[i];
                effect.gameObject.SetActive(idx == i);
                effect.Play();
            }

            bool isNew = IsNew(itemId);
            e_newMarkGo.SetActive(isNew);
        }

        private bool IsNew(int itemId)
        {
            var fossil = DataCenter.FossilData.GetFossil(itemId);
            if (fossil != null && !fossil.IsUnLock)
            {
                long ownNum = DataCenter.BagData.GetItemNum(itemId);
                return ownNum == 1;
            }

            return false;
        }

    }
}
