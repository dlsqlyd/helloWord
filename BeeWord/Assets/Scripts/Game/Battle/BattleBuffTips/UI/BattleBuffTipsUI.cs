using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
namespace Slot.Game
{
    public class BuffIconTipsData
    {
        public TipsAlignType TipsAlign;
        public RectTransform TargetRtf;
        public int buffId;
    }
	public class BattleBuffTipsUI : BattleBuffTipsUIBase
	{
        public override bool FullScreen => false;
        public Vector2 offeSetPos;
        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void Refresh()
        {
            base.Refresh();
            BuffIconTipsData buffIconTips = (BuffIconTipsData)this.uiParams[0];
            SkillStatusLanguageCfg languageCfg = ConfigCenter.SkillStatusLanguageCfgColl.GetDataById(buffIconTips.buffId);
            if(languageCfg != null)
            {
                e_nameTxt.text = languageCfg.Name;
                e_tipsTxt.text = languageCfg.Describe;
            }
            SkillStatusCfg statusCfg = ConfigCenter.SkillStatusCfgColl.GetDataById(buffIconTips.buffId);
            if(statusCfg != null)
                SetImageSprite(e_buffIconImg, GameConst.IconBuffPath, statusCfg.Icon); 
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_tipsTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_buffBgRtf);
            Vector2 targetSize = buffIconTips.TargetRtf.sizeDelta;
            e_dotRtf.position = buffIconTips.TargetRtf.position;
            e_dotRtf.localPosition = new Vector2(e_dotRtf.localPosition.x, e_dotRtf.localPosition.y);
            //
            float halfWidth = ManagerCenter.UiMgr.GetMainCanvas().rect.width / 2;
            float halfHeight = ManagerCenter.UiMgr.GetMainCanvas().rect.height / 2;
            float xPos;
            if (e_dotRtf.anchoredPosition.x < 0)
                xPos = halfWidth + e_dotRtf.anchoredPosition.x + e_buffBgRtf.anchoredPosition.x;
            else
                xPos = halfWidth + e_dotRtf.anchoredPosition.x - e_buffBgRtf.anchoredPosition.x;
            int localScalX = 1;
            int localScalY = 1;
            Vector2 pos = e_dotRtf.anchoredPosition;
            if (xPos < 0)
            {
                pos.x += Mathf.Abs(xPos);
                localScalX = 1; 
            }
            else if(xPos > Screen.width)
            {
                pos.x -= Mathf.Abs(xPos - Screen.width);
                localScalX = -1; 
            }
            else
            {
                if (e_dotRtf.anchoredPosition.x < 0)
                    localScalX = 1;
                else
                    localScalX = -1;
            }
            //
            float yPos;
            if (e_dotRtf.anchoredPosition.y < 0)
                yPos = halfHeight + e_dotRtf.anchoredPosition.y + e_buffBgRtf.anchoredPosition.y;
            else
                yPos = halfHeight + e_dotRtf.anchoredPosition.y - e_buffBgRtf.anchoredPosition.y;
            //
            if (yPos < 0)
            {
                pos.y += Mathf.Abs(yPos);
                localScalY = 1;
            }
            else if (xPos > Screen.height)
            {
                pos.y -= Mathf.Abs(yPos - Screen.height);
                localScalY = -1;
            }
            else
            {
                if (e_dotRtf.anchoredPosition.y < 0)
                    localScalY = 1;
                else
                    localScalY = -1;
            }
            if (localScalY > 0)
                pos.y += offeSetPos.y;
            else
                pos.y -= offeSetPos.y;
            if (localScalX > 0)
                pos.x += offeSetPos.x;
            else
                pos.x -= offeSetPos.x;
            e_dotRtf.anchoredPosition = pos;
            SetScale(localScalX, localScalY);
        }

        private void SetScale(int x,int y)
        {
            e_buffIconRtf.localScale = new Vector2 (x,y);
            e_tipsTxt.rectTransform.localScale = new Vector2(x, y);
            e_dotRtf.localScale = new Vector2(x, y);
            if(y>0)
            {
                e_buffIconRtf.SetSiblingIndex(0);
                e_tipsTxt.rectTransform.SetSiblingIndex(1);
            }
            else
            {
                e_buffIconRtf.SetSiblingIndex(1);
                e_tipsTxt.rectTransform.SetSiblingIndex(0);
            }
        }
    }
}
