using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class WeaponLevelAttrTipsUI : WeaponLevelAttrTipsUIBase
	{
        public override bool FullScreen => false;

        public CommonAttrItem2Obj CurAttrObj1;
        public CommonAttrItem2Obj CurAttrObj2;

        public CommonAttrItem2Obj NextAttrObj1;
        public CommonAttrItem2Obj NextAttrObj2;

        public override void Init()
        {
            base.Init();
            CurAttrObj1.SetBaseUI(this);
            CurAttrObj2.SetBaseUI(this);
            CurAttrObj1.Init();
            CurAttrObj2.Init();

            NextAttrObj1.SetBaseUI(this);
            NextAttrObj2.SetBaseUI(this);
            NextAttrObj1.Init();
            NextAttrObj2.Init();
        }

        public override void Refresh()
        {
            int curCfgId = (int)uiParams[2];
            int nextCfgId = (int)uiParams[3];

            bool isSame = curCfgId == nextCfgId;

            e_curLevelNodeRtf.gameObject.SetActive(curCfgId > 0);
            e_nextLevelNodeRtf.gameObject.SetActive(nextCfgId > 0 && !isSame);

            if (curCfgId > 0)
            {
                RefreshCurNodeInfo(curCfgId);
            }

            if (nextCfgId > 0 && !isSame)
            {
                RefreshNextNodeInfo(nextCfgId);
            }

            e_nodeRtf.anchoredPosition = Vector2.zero;
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_nodeRtf);
            var sizeDelta = e_nodeRtf.sizeDelta;
            Locate((RectTransform)uiParams[0], (TipsAlignType)uiParams[1], sizeDelta, e_nodeRtf);
        }

        private void RefreshCurNodeInfo(int cfgId)
        {
            int level = cfgId % 100;
            e_curTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText33);
            var cfg = ConfigCenter.WeaponLevelCfgColl.GetDataById(cfgId);
            var attrs = cfg.WeaponAttribute;
            CurAttrObj1.gameObject.SetActive(false);
            CurAttrObj2.gameObject.SetActive(false);
            for (int i = 0; i < attrs.Count; i++)
            {
                var attr = attrs[i];
                if (i == 0)
                {
                    CurAttrObj1.gameObject.SetActive(true);
                    CurAttrObj1.Refresh(attr.Id, attr.Count, false, false);
                }

                if (i == 1)
                {
                    CurAttrObj2.gameObject.SetActive(true);
                    CurAttrObj2.Refresh(attr.Id, attr.Count, false, false);
                }
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_curAttrsLayoutRtf);
        }

        private void RefreshNextNodeInfo(int cfgId)
        {
            int level = cfgId % 100;
            e_nextTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText3, level);
            var cfg = ConfigCenter.WeaponLevelCfgColl.GetDataById(cfgId);
            var attrs = cfg.WeaponAttribute;
            NextAttrObj1.gameObject.SetActive(false);
            NextAttrObj2.gameObject.SetActive(false);
            for (int i = 0; i < attrs.Count; i++)
            {
                var attr = attrs[i];
                if (i == 0)
                {
                    NextAttrObj1.gameObject.SetActive(true);
                    NextAttrObj1.Refresh(attr.Id, attr.Count, false, false);
                }

                if (i == 1)
                {
                    NextAttrObj2.gameObject.SetActive(true);
                    NextAttrObj2.Refresh(attr.Id, attr.Count, false, false);
                }
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_nextAttrsLayoutRtf);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
