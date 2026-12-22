#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using DG.Tweening;
using SP.Base;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;

namespace Slot.Game
{
    public class CommonFloorHpObj : CommonFloorHpObjBase
    {
        private LifeComponent lifeComp;

        [HideInInspector]
        public float delayTime = 0.3f;
        [HideInInspector]
        public float tweenDuration = 0.15f;

        // 总层数
        private int totalLayers = 10;
        // 每层血条代表的血量
        private long healthPerLayer;

        // 当前所在血条层数
        private int currentLayer;

        private string[] sortColorArr; // 最终使用的颜色数据

        private string[] baseLayerColors = new string[]
        {
            "#26afef",
            "#b834b0",
            "#f0962c",
            "#cc0000",
        };

        private bool isInit;
        private BattleMode battleMode;

        public override void Init()
        {
            base.Init();
            isInit = false;
        }

        public void InitData(BattleMode battleMode, int layer) 
        {
            this.battleMode = battleMode;
            currentLayer = 0;
            healthPerLayer = 0;
            totalLayers = layer;

            e_hpImg.fillAmount = 1;
            e_hpDelayImg.fillAmount = 1;


            sortColorArr = new string[totalLayers];
            int baseColorCount = baseLayerColors.Length;
            for (int i = 0; i < totalLayers;)
            {
                for (int j = baseColorCount - 1; j >= 0; j--)
                {
                    string color = baseLayerColors[j];
                    sortColorArr[i] = color;
                    i++;
                    if (i >= totalLayers) break;
                }
            }

      
            SetHpColor(1);
            SetFloorText();
            SetHpText("100%");
            isInit = true;
        }

        public void UpdateHp(EntityBase entity)
        {
            if (!isInit) return;

            if (entity == null) return;

            lifeComp = entity.LifeComponent;
            if (lifeComp == null) return;

            long curHp = lifeComp.LifeHP;
            long totalHp = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);//lifeComp.LifeMaxHP;
            bool isDead = !BattleUtils.IsLifeBody(entity);
          
            {
                UpdateNormalHp(curHp, totalHp, isDead);
            }
        }

        private void UpdateNormalHp(long curHp, long totalHp, bool isDead)
        {
            if (isDead || curHp <= 0) // 角色已经死亡
            {
                e_hpImg.fillAmount = 0;
                e_hpDelayImg.fillAmount = 0;
                e_hpBottomImg.fillAmount = 0;
                SetHpText("0%");
                e_floorTxt.text = null;
                return;
            }

            if (healthPerLayer == 0)
            {
                // 计算每层血条代表的血量
                healthPerLayer = totalHp / totalLayers;
                return;
            }

            // 计算当前是第几层血量
            long remainHp = totalHp - curHp;
            int costLayer = (int)(remainHp / healthPerLayer);
            int lastLayer = currentLayer;
            currentLayer = totalLayers - costLayer;

            long curSliderCostHp = currentLayer * healthPerLayer - curHp;
            long sliderRemainHp = healthPerLayer - curSliderCostHp;
            double r = (double)sliderRemainHp / healthPerLayer;
            float fillAmount = (float)r;
            if (fillAmount <= 0) fillAmount = 0;
            else if (fillAmount > 1) fillAmount = 1;
            e_hpImg.fillAmount = fillAmount;

            if (lastLayer != currentLayer)
            {
                e_hpDelayImg.fillAmount = 0;
                SetHpColor(currentLayer);
            }
            else
            {
                // 使用 DOTween 延迟更新中间血条填充量
                DOVirtual.DelayedCall(delayTime, () =>
                {
                    if (curHp <= 0) return;
                    e_hpDelayImg.DOFillAmount(fillAmount, tweenDuration);
                });
            }

            SetFloorText();

            double totalR = (double)curHp / totalHp;
            string percentStr = GameUtils.GetPercentStr((float)totalR);
            SetHpText(percentStr);

            //RELog.LogWarning($"===>>多层血条  curHp = {curHp}   totalHp = {totalHp}  isDead = {isDead}   currentLayer = {currentLayer}");
        }

        private void UpdateInvasionHp(long curHp, long totalHp, bool isDead)
        {
            if (isDead || curHp <= 0) // 角色已经死亡
            {
                e_hpImg.fillAmount = 0;
                e_hpDelayImg.fillAmount = 0;
                e_hpBottomImg.fillAmount = 0;
                SetHpText("0%");
                e_floorTxt.text = null;
                return;
            }

            int lastLayer = currentLayer;
            long dmgHp = totalHp - curHp;
           
            if (dmgHp <= 0) dmgHp = 1;
            long minHp = 0;
            long maxHp = 0;
            var cfgs = ConfigCenter.BossInvasionDmgRewardCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                minHp = cfg.Num[0];
                maxHp = cfg.Num[1];
                if (dmgHp >= minHp && dmgHp <= maxHp)
                {
                    currentLayer = cfg.Id;
                    break;
                }
            }

         
            // 计算进度 fillamount
            long curRemainHp = maxHp - dmgHp;
            double sliderFullHp = maxHp - minHp;
            double r = curRemainHp / sliderFullHp;
            float fillAmount = (float)r;
            if (fillAmount < 0) fillAmount = 0;
            if(fillAmount > 1) fillAmount = 1;

            e_hpImg.fillAmount = fillAmount;

            // 刷新进度值
            string percent = $"{GameUtils.Num2Str(curRemainHp)}/{GameUtils.Num2Str((long)sliderFullHp)}";
            SetHpText(percent);

            if (lastLayer != currentLayer)
            {
                e_hpDelayImg.fillAmount = 0;
                SetHpColor(totalLayers - currentLayer); // 反向使用血条，避免一开始出现底层血条为空的情况
            }
            else
            {
                DOVirtual.DelayedCall(delayTime, () =>
                {
                    e_hpDelayImg.DOFillAmount(fillAmount, tweenDuration);
                });
            }
        }

        private void SetHpColor(int layer)
        {
            int topColorIndex = layer - 1;
            int bottomColorLayer = layer - 2;

            var topHpColor = GetHpColor(topColorIndex);
            e_hpImg.color = topHpColor;
            if (bottomColorLayer >= 0)
            {
                var bottomHpColor = GetHpColor(bottomColorLayer);
                e_hpBottomImg.color = bottomHpColor;
                e_hpBottomImg.fillAmount = 1;
            }
            else
            {
                e_hpBottomImg.fillAmount = 0;
            }
        }

        private void SetHpText(string percent)
        {
            e_remainHpTxt.text = percent;
        }

        private void SetFloorText()
        {
            if (currentLayer > 1)
            {
                e_floorTxt.text = $"x{currentLayer}";
            }
            else
            {
                e_floorTxt.text = string.Empty;
            }
        }

        private Color GetHpColor(int idx)
        {
            int len = sortColorArr.Length;
            if (idx >= len) idx = len - 1;
            if (idx < 0) idx = 0;
            string colorStr = sortColorArr[idx];
            ColorUtility.TryParseHtmlString(colorStr, out Color color);
            return color;
        }
    }

}

#endif  // [disabled]
