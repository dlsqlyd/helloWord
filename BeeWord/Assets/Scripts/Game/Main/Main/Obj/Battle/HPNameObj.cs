#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using BGame.Battle;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HPNameObj : UIObject
{ 
    public TextMeshProUGUI nameText;
    public Image hp;
    public int EntityId;
    public UIClickEvent btnClick;

    public override void Init()
    {
        btnClick.AddClickListener(BtnClick);
    }

    private void BtnClick()
    {
        var world = BattleDataManager.Instance.GetWorld();
        if(world != null && world.TryGetEntity(EntityId,out var entity))
        {
            CampComponent campComp = entity.CampComponent;
            if(BattleUtils.IsMonster(campComp) || BattleUtils.IsPartner(campComp))
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.ClickMonster,BattleDataManager.Instance.BattleMode,campComp);
            if(BattleUtils.IsHero(campComp))
            {
                if (entity.HeroComponent == null)
                    return;
                int heroMergeId = campComp.CfgId * 100 + entity.HeroComponent.Quality;
                BattleUIController.Instance.OpenBattleHeroDetailUI(heroMergeId, entity.HeroComponent.Star, entity);
            }
        }
    }
    
    public void SetProgress(float val,float all)
    {
        hp.fillAmount = val/all;
    }

    public void SetName(string name)
    {
        nameText.text = name;
    }
}

#endif  // [disabled]
