using System.Collections.Generic;
using System.Linq;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ShopPassTabObj : ShopPassTabObjBase
    {
        public BattlePassType passType;

        private Color color;
        private Color selctColor;

        public void Refresh(List<BattlePassType> passTypes)
        {
            gameObject.SetActive(passTypes.Contains(passType));

            e_txt.text = passType switch
            {
                BattlePassType.Level => ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken2),
                BattlePassType.Chapter => ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken4),
                BattlePassType.Machine => ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken6),
                BattlePassType.Arena => ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken8),
                _ => ""
            };
            if (passTypes[0] == passType)
            {
                e_normalLeftImg.gameObject.SetActive(true);
                e_normalMiddleImg.gameObject.SetActive(false);
                e_normalRightImg.gameObject.SetActive(false);
                e_selectLeftImg.gameObject.SetActive(true);
                e_selectMiddleImg.gameObject.SetActive(false);
                e_selectRightImg.gameObject.SetActive(false);
            }
            else if (passTypes[^1] == passType)
            {
                e_normalLeftImg.gameObject.SetActive(false);
                e_normalMiddleImg.gameObject.SetActive(false);
                e_normalRightImg.gameObject.SetActive(true);
                e_selectLeftImg.gameObject.SetActive(false);
                e_selectMiddleImg.gameObject.SetActive(false);
                e_selectRightImg.gameObject.SetActive(true);
            }
            else
            {
                e_normalLeftImg.gameObject.SetActive(false);
                e_normalMiddleImg.gameObject.SetActive(true);
                e_normalRightImg.gameObject.SetActive(false);
                e_selectLeftImg.gameObject.SetActive(false);
                e_selectMiddleImg.gameObject.SetActive(true);
                e_selectRightImg.gameObject.SetActive(false);
            }
        }

        public void BtnStatus(BattlePassType selectType)
        {
            bool isShow = selectType == passType;
            if (color== default || selctColor == default)
            {
                ColorUtility.TryParseHtmlString("#b5968b", out color);
                ColorUtility.TryParseHtmlString("#fff6d6", out selctColor);
            }
            e_selectRtf.gameObject.SetActive(isShow);
            e_txt.color = isShow ? selctColor : color;
        }
    }
}