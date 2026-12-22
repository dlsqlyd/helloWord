#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{ 
    public class BuffIconObj : UIObject
    {
        public Image buffIcon;
        public TextMeshProUGUI buffNum;
        public Image buffMask;
        public int buffInex;
        public UIClickEvent touch;
        private int buffId;
        private long endTime;
        private float buffTime;

        private void Awake()
        {
            touch.AddClickListener(OnTouch);
        }

        private void OnTouch()
        {
            BattleUIController.Instance.OpenBattleBuffTipsUI(buffId, (RectTransform)this.transform, TipsAlignType.TopLeft);
        }

        public void SetProgress(float nowTime)
        {
            if (buffTime <= 0)
                buffMask.fillAmount = 0;    
            else
                buffMask.fillAmount = 1f - (endTime - nowTime)/buffTime;
        } 

        public bool IsFInish()
        {
            return buffMask.fillAmount > 1f;
        }

        public void SetData(int buffId,int index,long endTime)
        {  
            this.buffId = buffId;
            this.buffInex += index;
            this.endTime = endTime;
            SkillStatusCfg statusCfg = ConfigCenter.SkillStatusCfgColl.GetDataById(buffId);
            baseUI.SetImageSprite(buffIcon,GameConst.IconBuffPath,statusCfg.Icon);
            if(buffNum != null)
            {
                buffNum.text = buffInex.ToString(); 
                buffNum.gameObject.SetActive(buffInex > 1); 
            } 
            buffMask.fillAmount = 0;
            gameObject.SetActive(true);
            buffTime = statusCfg.Duration;
        }

        public override void Clear()
        {
            buffInex = 0;
            buffMask.fillAmount = 0;
        }
    }

}

#endif  // [disabled]
