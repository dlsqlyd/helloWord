using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine.UI;

namespace Slot.Game
{
	public class GemSummonItemObj : GemSummonItemObjBase
	{
        private GemSummonCfg summonCfg;
        private int index;
        public void SetData(int id,int index)
        {
            this.index = index;
            summonCfg = ConfigCenter.GemSummonCfgColl.GetDataById(id);
            Reward reward = summonCfg.Reward[0];
            e_summonNumTxt.text = "x" + reward.Count;
            e_summonNameTxt.text = ConfigCenter.ItemLanguageCfgColl.GetDataById(reward.Id).Name;

            var gemItemCfg = ConfigCenter.ItemCfgColl.GetDataById(summonCfg.GemId>0? summonCfg.GemId: reward.Id);

            //GameUtils.SetTmpTextQltColor(e_summonNameTxt, gemItemCfg.Qlt);
            GameUtils.SetGrey(e_summonBtn.GetComponent<Image>(), false);
            GameUtils.SetGreyText(e_summonTxt, false);

            bool isSummon = DataCenter.GemData.IsSummonGem(index);
            e_summinIconImg.gameObject.SetActive(!isSummon);
            if (isSummon)
            {
                e_summonTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText56");
                GameUtils.SetGrey(e_summonBtn.GetComponent<Image>(), true);
                GameUtils.SetGreyText(e_summonTxt, true);
            }
            else
            {
                Consume consume = summonCfg.Cost[0];
                ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(consume.Id);
                baseUI.SetImageSprite(e_summinIconImg, GameConst.IconItemPath, itemCfg.Icon);
                ///
                long num = DataCenter.BagData.GetItemNum(consume.Id);
                if (num >= consume.Count)
                {
                    e_summonTxt.text = $"<color={GameConst.Green3Golor}>{GameUtils.Num2Str(consume.Count)}</color>";
                }
                else
                {
                    e_summonTxt.text = $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(consume.Count)}</color>";
                } 
            }
            //
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_summonNumTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_summonTxt.rectTransform);

            if (baseUI != null)
            {
                baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, gemItemCfg.Icon);
                GameUtils.SetIconQuality(baseUI, e_qualityImg, gemItemCfg.Qlt);

                var gemCfg = ConfigCenter.GemCfgColl.GetDataById(reward.Id);
                if (gemCfg != null)
                {
                    e_typeIconGo.SetActive(true);
                    baseUI.SetImageSprite(e_typeIconImg, GameConst.ImageGemPath, "gem_type_" + gemCfg.GemType);
                }
                else
                    e_typeIconGo.SetActive(false);
            }
            //ÉèÖÃÌØÐ§
            e_gemAppearEffectGo.SetActive(DataCenter.GemData.HopeGemCfgId > 0 && summonCfg.GemId == DataCenter.GemData.HopeGemCfgId);
        }

        protected override void OnSummonBtn()
        {
            Consume consume = summonCfg.Cost[0];
            long num = DataCenter.BagData.GetItemNum(consume.Id);
            if(num < consume.Count)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfSkill20"));
                return;
            }
            bool isSummon = DataCenter.GemData.IsSummonGem(this.index);
            if (isSummon)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfAmuletText9"));
            }
            else
            {
                GemController.Instance.SendReqGaChaGem(summonCfg.Id, index);
            }
        }

        protected override void OnGemItemBtn()
        {
            int item_id = summonCfg.GemId>0? summonCfg.GemId: summonCfg.Reward[0].Id;
            CommonPopUIController.Instance.OpenIconTips(e_iconImg.transform.position, item_id);
        }
    }
}
