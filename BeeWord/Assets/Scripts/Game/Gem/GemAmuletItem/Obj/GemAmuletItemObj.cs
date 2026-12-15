using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class GemAmuletItemObj : GemAmuletItemObjBase
	{
        private GemAmuletEntity entity;
        private bool canClick;

        public override void Init()
        {
            base.Init();
        }

        public void Refresh(GemAmuletEntity entity, bool showName, bool needRefreshRedPoint, bool click)
        {
            this.entity = entity;
            canClick = click;

            bool isWeard = entity.IsWear;
            bool isUnLock = entity.IsUnLock;
            e_weardGo.SetActive(isWeard);
            e_lockGo.SetActive(!isUnLock);
            if (!isUnLock)
            {
                // e_lockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText27, entity.Cfg.UnlockCondi);
            }

            e_levelTxt.text = entity.Level > 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, entity.Level) : null;
            e_stageTxt.text = entity.Stage > 0 ? $"+{entity.Stage}" : null;

            if (showName)
            {
            }
            else
            {
                e_nameTxt.text = null;
            }

            if (needRefreshRedPoint)
            {
                long ownStageNum = DataCenter.BagData.GetItemNum(ItemConst.GemAmuletUpStageID);
                long ownLevelNum = DataCenter.BagData.GetItemNum(ItemConst.GemAmuletUpLevelID);
                bool showRedPoint = DataCenter.GemData.GetGemAmuletHaveRedPoint(entity, ownStageNum, ownLevelNum);
                e_redpointGo.SetActive(showRedPoint);
            }
            else
            {
                e_redpointGo.SetActive(false);
            }

            baseUI.SetImageSprite(e_iconImg, GameConst.IconAmuletPath, entity.Cfg.AmuletPic);
            GameUtils.SetIconQuality(baseUI, e_qualityImg, entity.Quality);
        }

        protected override void OnBtn()
        {
            if (!canClick) return;

            bool checkCanUnLock = entity.CheckCanUnLock();
            if (checkCanUnLock)
            {
                GemController.Instance.SendGemAmuletUnLock(entity.Id);
                return;
            }

            if (entity.IsUnLock)
            {
                GemController.Instance.OpenGemAmuletDetailUI(entity);
            }
            else
            {
                // string name = string.Empty;
                // if (entity.GemType == GemType.Sun) name = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem3);
                // else if (entity.GemType == GemType.Moon) name = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem4);
                // else if (entity.GemType == GemType.Star) name = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem5);
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfAmuletText25, name, entity.Cfg.UnlockCondi));
            }
        }
    }
}
