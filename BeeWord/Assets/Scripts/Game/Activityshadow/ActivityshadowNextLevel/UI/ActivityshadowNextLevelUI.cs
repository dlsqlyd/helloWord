using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class ActivityshadowNextLevelUI : ActivityshadowNextLevelUIBase
    {
        public override bool FullScreen => false;


        private int curLayer;
        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;

        public override void Init()
        {
            base.Init();
        }

        protected override void OnSearchBtn()
        {
            ActivityShadowController.Instance.OpenAwardPreviewUI(curLayer);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnConditionBtn()
        {
            var cfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(data.Floor);
            if (data.KillMonsterNum < cfg.GoTask[1])
            {
                CloseUI();
            }
            else
            {
                ActivityShadowController.Instance.SendNextFloorShadow(data.ActId, false);
                CloseUI();
            }
        }

        public override void Refresh()
        {
            curLayer = (int)uiParams[0];
            RefreshCurLayer();
            RefreshLock();
            RefreshEnterGo();
        }

        public void RefreshCurLayer()
        {
            // var cfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(curLayer);
            // e_curLayerNameTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips6), curLayer);
            // SetImageSprite(e_levelBgImg, GameConst.ShadowLevelPath, cfg.Map2);
        }

        public void RefreshLock()
        {
            // e_GoTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips8);
            // e_lockDesTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips12, data.Floor + 1);
            if (data.Floor + 1 == curLayer)
            {
                e_lockGo.SetActive(false);
            }
            else
            {
                e_lockGo.SetActive(true);
            }
        }

        public void RefreshEnterGo()
        {
            if (data.Floor + 1 != curLayer)
            {
                e_enterGo.SetActive(false);
                return;
            }

            e_enterGo.SetActive(true);
            var cfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(data.Floor);
            // e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips11);
            RefreshCondition();

            void RefreshCondition()
            {
                ActivityShadowEventMonsterCfg shadowEventMonsterCfg = ConfigCenter.ActivityShadowEventMonsterCfgColl.GetDataById(cfg.GoTask[0]);
                string monsterModel = ConfigCenter.MonsterCfgColl.GetDataById(shadowEventMonsterCfg.Monster).Model;
                float scale = shadowEventMonsterCfg.MonsterShow / 1000f;
                string path = string.Format(GameConst.MonsterUISpinesPath, monsterModel);
                GameUtils.ShowSpineAndDestroyChild(e_monsterGo.transform, path);
                // e_conditionTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips9, cfg.GoTask[1],
                //     ConfigCenter.ActivityShadowEventLanguageCfgColl.GetDataById(ConfigCenter.ActivityShadowEventMonsterCfgColl.GetDataById(cfg.GoTask[0]).Type).Name,
                //     $"{data.KillMonsterNum}/{cfg.GoTask[1]}");
                if (data.KillMonsterNum >= cfg.GoTask[1])
                {
                    // e_conditionBtnTxt.text = string.Format($"<color=#edffd5>{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain18)}</color>");
                    SetImageSprite(e_conditionBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_green");
                }
                else
                {
                    // e_conditionBtnTxt.text = string.Format($"<color=#87e8e3>{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips36)}</color>");
                    SetImageSprite(e_conditionBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_bule");
                }

            }

          
        }
    }
}