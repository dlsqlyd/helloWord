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
    public class MainAttrObj : UIObject
    {
        public Image AttrIcon;
        public TextMeshProUGUI AttrNum;
        public AttributeType attrType;
        public bool IsPower = false;
        public override void Init() 
        {
        } 

        public void Refresh(long value = 0)
        {  
            if (value > 0)
            {
                AttrNum.text = GameUtils.Num2Str(value);
            }
            else
            {
                EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
                if(!BattleUtils.IsLifeBody(entity))
                    return;
                string valText = null;
                if(attrType == AttributeType.AdCrit || attrType == AttributeType.Miss)
                {
                    int perVal = (int)BattleCalcUtils.GetAllAttrVal(entity,attrType,false);
                    float num =  perVal / 1000f * 100f;
                    valText =  GameUtils.GetF2(num) +"%";
                }
                else
                {
                    long num =  BattleCalcUtils.GetAllAttrVal(entity,attrType,false);
                    valText = GameUtils.Num2Str(num);
                }
                if(IsPower)
                {
                    long num =  BattleDataManager.Instance.GetBattlePower(entity);
                    valText = GameUtils.Num2Str(num);
                }
		        AttrNum.text = valText;
            }               
        }

        public override void Clear()
        {
        
        }
    }

}

#endif  // [disabled]
