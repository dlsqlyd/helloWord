using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using UnityEngine;
using Slot.Data;
using DG.Tweening;

public class BattleToastLayer : MonoBehaviour
{
    public SpriteRenderer LevelUpSprite;
    private Sequence levelUpSeq;
    private Vector3 levelUpOriginPos;
    void Start()
    {
        levelUpOriginPos = LevelUpSprite.transform.localPosition;
        LevelUpSprite.gameObject.SetActive(false);
        DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, OnPlayerUP);
    }

    void OnDestroy()
    {
        DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, OnPlayerUP);
    }

    //英雄升级
    private void OnPlayerUP(int nowLv)
    {
        var world = BattleDataManager.Instance.GetWorld();
        var heroObj = world.HeroEntity;
        if (BattleUtils.IsLifeBody(heroObj))
        {
            ShowLevelUp();
        }
    }

    private void ShowLevelUp()
    {
        if (!ReferenceEquals(null, levelUpSeq))
        {
            levelUpSeq.Kill();
            levelUpSeq = null;
        }

        var world = BattleDataManager.Instance.GetWorld();
        var heroMoveComponent = world.HeroEntity.MoveComponent;
        if (heroMoveComponent != null)
        {
            levelUpOriginPos.x = heroMoveComponent.PosX.AsFloat();
        }
        levelUpOriginPos.z = 0;

        LevelUpSprite.gameObject.SetActive(true);
        LevelUpSprite.transform.localPosition = levelUpOriginPos;
        Color color = LevelUpSprite.color;
        color.a = 1f;
        LevelUpSprite.color = color;

        float targetY = levelUpOriginPos.y + 2.0f;
        levelUpSeq = DOTween.Sequence();
        levelUpSeq.SetAutoKill(true);
        levelUpSeq.SetLink(LevelUpSprite.gameObject);
        var moveTween = LevelUpSprite.transform.DOLocalMoveY(targetY, 0.8f);
        levelUpSeq.Append(moveTween);
        var fadeTween = LevelUpSprite.DOFade(0, 0.7f);
        levelUpSeq.Append(fadeTween);
        levelUpSeq.OnComplete(() =>
        {
            Color color = LevelUpSprite.color;
            color.a = 0f;
            LevelUpSprite.color = color;
            levelUpSeq = null;
            LevelUpSprite.gameObject.SetActive(false);
        });
    }
}
