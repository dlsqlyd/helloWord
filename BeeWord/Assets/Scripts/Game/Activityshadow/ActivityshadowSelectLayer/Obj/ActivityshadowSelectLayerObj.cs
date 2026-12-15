using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public class ActivityshadowSelectLayerObj : ActivityshadowSelectLayerObjBase
    {
        private ActivityShadowMapCfg Cfg;
        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;
        private int layer;
        public void Init()
        {
            e_layerBtn.AddClickListener(OnLayerBtn);
            e_itemBtn.AddClickListener(OnItemBtn);
        }

        protected void OnItemBtn()
        {
            CommonPopUIController.Instance.OpenIconTips(transform.position, Cfg.RewardTips[0].Id);
        }

        protected void OnLayerBtn()
        {
            if (layer < data.Floor)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips47));
            }
            else if (layer > data.Floor)
            {
                ActivityShadowController.Instance.OpenNextLevelUI(layer);
            }
        }


        public void RefreshContent(ActivityShadowMapCfg cfg, int curFightlayer)
        {
            Cfg = cfg;
            this.layer = cfg.Id;
            e_LockGo.SetActive(layer > curFightlayer);
            e_finishGo.SetActive(layer < curFightlayer);
            baseUI.SetImageSprite(e_layerImg, GameConst.ShadowLevelPath, cfg.Map3);
            // e_layerTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips6), layer);
            if (cfg.RewardTips != null && cfg.RewardTips.Count >= 1)
            {
                e_rpGo.SetActive(true);
                baseUI.SetImageSprite(e_ItemImg, GameConst.IconItemPath, ConfigCenter.ItemCfgColl.GetDataById(cfg.RewardTips[0].Id).Icon);
            }
            else
            {
                e_rpGo.SetActive(false);
            }
            if (layer == curFightlayer + 1)
            {
                var nextCfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(layer);
                if (nextCfg == null)
                {
                    redpoint.SetActive(false);
                    return;
                }

                var curCfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(curFightlayer);
                if (DataCenter.ActivityShadowData.KillMonsterNum >= curCfg.GoTask[1] || DataCenter.BagData.GetItemNum(ItemConst.ShadowScrollID) >= nextCfg.ExploreCost)
                {
                    redpoint.SetActive(true);
                }
               
            }
            else
                redpoint.SetActive(false);
        }

        public void SetLayerScale(float scale)
        {
            e_layerBtn.transform.localScale = new UnityEngine.Vector3(scale, scale, scale);
            // if (scale < 0.8)
            // {
            //     e_layerTxt.transform.parent.gameObject.SetActive(false);
            // }
            // else
            // { 
            //     e_layerTxt.transform.parent.gameObject.SetActive(true);
            // }
        }
    }
}