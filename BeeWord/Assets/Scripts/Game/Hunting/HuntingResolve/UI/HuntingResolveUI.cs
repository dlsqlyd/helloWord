using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
namespace Slot.Game
{
	public class HuntingResolveUI : HuntingResolveUIBase
	{
        public CommonResObj CommonRes;
        private int id;
        public override void Init()
        {
            base.Init();
            CommonRes.SetBaseUI(this);
            CommonRes.Init();
        }
        public override void Refresh()
        {
            id = (int)this.uiParams[0];
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfHuntText57");
            HuntProductsCfg productsCfg = ConfigCenter.HuntProductsCfgColl.GetDataById(id);
            e_iconImg.gameObject.SetActive(false);
            SetImageSprite(e_iconImg, GameConst.IconHuntingPath, productsCfg.Icon, (img) => 
            {
                img.gameObject.SetActive(true);
                img.SetNativeSize();
            });
            var decoReward = productsCfg.Decompose[0];
            CommonRes.SetData(decoReward.Id,$"+{decoReward.Count}");
            string typeStr = null;
            switch(productsCfg.HuntType)
            {
                case 0:
                    typeStr = ConfigCenter.GetGlobalString("ConfHuntType1");
                    break;
                case 1:
                    typeStr = ConfigCenter.GetGlobalString("ConfHuntText16");
                    break;
                case 2:
                    typeStr = ConfigCenter.GetGlobalString("ConfHuntText15");
                    break;
                case 3:
                    typeStr = ConfigCenter.GetGlobalString("ConfHuntText14");
                    break;
            }
            string qltStr = GameUtils.GetQualityColorTxt(ConfigCenter.GetGlobalString($"ConfQuality{productsCfg.Quality}"), productsCfg.Quality);
            e_typeTxt.text = ConfigCenter.GetGlobalString("ConfHuntText12", typeStr);
            e_qltTxt.text = ConfigCenter.GetGlobalString("ConfHuntText13", qltStr);
            GameUtils.SetLanImage(this, e_newImg, "common_img_new");
            bool isNew = DataCenter.HuntingData.IsHuntingNew(id);
            DataCenter.HuntingData.SaveHunting(id);
            e_resolveTxt.text = ConfigCenter.GetGlobalString("ConfHuntText18");
            e_newImg.gameObject.SetActive(isNew);
        }

        protected override void OnResolveBtn()
        {
            Dictionary<int, int> data = new Dictionary<int, int>();
            data.Add(id, 1);
            HuntingController.Instance.SendReqHuntRecovery(data);
            CloseUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
