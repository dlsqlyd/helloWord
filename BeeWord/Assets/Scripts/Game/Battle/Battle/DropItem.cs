using System.Collections;
using System.Collections.Generic;
using SP.Framework;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using Slot.Battle;
using Slot.Game;
using Slot.Config;
using BGame.Battle;
using SP.Base;
using Slot.Data;
using BGame.Battle.Client;
using System;

public class DropItem : UIObject
{
    // public Animator animator;

    public SpriteRenderer icon;
    [HideInInspector]
    public float liftTime = 0;
    private Transform UINode;
    private float waitTime = 0f;
    private float runTime = 0f;
    private Vector3 targetPos;
    private Vector3 initCameraPos;
    private Vector3 beginPos;
    private bool IsFollow = false;
    private Vector3 Speed = new Vector3(0.5f, 1, 0);
    public RewardData RewardData;
    private bool IsFollowRole = false;
    private Action<DropItem> PutCallback;
    private bool isReturning;

    public override void Clear()
    {
        base.Clear();
        ResetRuntimeState();
    }

    private void ResetRuntimeState()
    {
        isReturning = true;
        IsFollow = false;
        IsFollowRole = false;
        waitTime = 0;
        runTime = 0;
        liftTime = 0;
        RewardData = null;
        DOTween.Kill(this);
        DOTween.Kill(transform);
        if (icon != null)
        {
            DOTween.Kill(icon);
            DOTween.Kill(icon.transform);
            icon.enabled = true;
            icon.sprite = null;
            Color color = icon.color;
            color.a = 1f;
            icon.color = color;
            icon.transform.localScale = Vector3.one;
        }
    }

    private void ReturnToPool()
    {
        if (isReturning)
            return;

        isReturning = true;
        IsFollow = false;
        IsFollowRole = false;
        // 入池会清空实例数据，拾取通知使用本次租用的奖励
        var reward = RewardData;
        if (PutCallback != null)
            PutCallback(this);
        if (reward != null)
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.PickUpItem, reward.Id);
    }


    public void ShowPickUpAction()
    {
        if (BattleController.Instance.GetCameraLayer() != null)
            initCameraPos = BattleController.Instance.GetCameraLayer().transform.position;
        targetPos = new Vector3(initCameraPos.x - 2.1f, initCameraPos.y + 9, 0);
        IsFollow = true;
        if (RewardData != null && RewardData.Type == RewardType.Item)
        {
            if(ConfigCenter.ItemCfgColl != null)
            {
                ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(RewardData.Id);
                if (itemCfg.Id != ItemConst.GoldId)
                    IsFollowRole = true;
            }
        }

        if (RewardData == null)
        {
            IsFollowRole = true;
        }

        Sequence sequence = DOTween.Sequence().SetTarget(this);
        Vector3 pos = icon.transform.localPosition;
        sequence.SetAutoKill(true);
        sequence.Append(icon.transform.DOLocalMove(new Vector3(0, pos.y - 2, 0), 0.1f).SetEase(Ease.OutSine));   
        sequence.AppendInterval(0.1f); 
        sequence.Append(icon.transform.DOLocalMove(new Vector3(0, pos.y, 0), 0.1f).SetEase(Ease.InSine)); 
        sequence.Insert(0, icon.transform.DOScale(new Vector3(1.3f, 1.3f, 1.3f), 0.1f).SetEase(Ease.OutSine));  
        sequence.Insert(0.2f, icon.transform.DOScale(new Vector3(1f, 1f, 1f), 0.5f).SetEase(Ease.InSine)); 
        sequence.Play(); 
        sequence.OnComplete(ReturnToPool);
   
        waitTime = 0.3f;  
        runTime = 0; 
    }

    public void SetPutCallback(Action<DropItem> callback)
    {
        PutCallback = callback;
        isReturning = false;
    }

    /// <summary>
    /// 播放普通道具的落地动画
    /// </summary>
    public void ShowDropAction(RewardData data, ItemCfg cfg, int index, int total)
    {
        RewardData = data;
        string spritePath = string.Format(GameConst.IconItemPath, cfg.Icon);
        ManagerCenter.ResMgr.LoadSpriteAsync(spritePath, sp =>
        {
            if (icon != null && sp != null && ReferenceEquals(RewardData, data))
                icon.sprite = sp;
        });
        icon.transform.localScale = Vector3.one;
        ShowDropAction(index, total);
    }

    public void ShowWorldBossDropAction(int index, int total)
    {
        string spritePath = string.Format(GameConst.ImageMainPath, "main_box3");
        ManagerCenter.ResMgr.LoadSpriteAsync(spritePath, (sp) =>
        {
            if (icon != null && sp != null && !isReturning && RewardData == null)
                icon.sprite = sp;
        });
        icon.transform.localScale = Vector3.one * 1.3f;
        ShowDropAction(index, total);
    }

    public void ShowDropAction(int index, int total)
    {
        liftTime = 0;
        index = index - total / 2;
        //控制icon的Y轴动画
        Sequence sequence = DOTween.Sequence().SetTarget(this);
        icon.transform.localPosition = new Vector3(0, 1.6f, 0);
        icon.enabled = true;
        sequence.SetAutoKill(true);
        float delay = UnityEngine.Random.Range(1, 5) / 50f;
        float lineY = 0.1f;
        sequence.Append(icon.DOFade(0, 0f));
        sequence.AppendInterval(delay);
        sequence.Append(icon.DOFade(1, 0f));
        sequence.Append(icon.transform.DOLocalMove(new Vector3(0, 3.6f + lineY, 0), 0.08f).SetEase(Ease.OutSine));
        sequence.Append(icon.transform.DOLocalMove(new Vector3(0, lineY, 0), 0.3f).SetEase(Ease.InSine));
        sequence.Append(icon.transform.DOLocalMove(new Vector3(0, 1f + lineY / 2, 0), 0.12f).SetEase(Ease.OutSine));
        sequence.Append(icon.transform.DOLocalMove(new Vector3(0, lineY, 0), 0.1f).SetEase(Ease.InSine));
        sequence.Append(icon.transform.DOLocalMove(new Vector3(0, 0.3f + lineY / 4, 0), 0.06f).SetEase(Ease.OutSine));
        sequence.Append(icon.transform.DOLocalMove(new Vector3(0, lineY, 0), 0.05f).SetEase(Ease.InSine));
        sequence.Play();

        //控制整个节点的X轴动画
        Sequence sequence2 = DOTween.Sequence().SetTarget(this);
        sequence2.SetAutoKill(true);
        sequence2.AppendInterval(delay);
        float offsetX = 6;
        if (total <= 5)
            offsetX = 6;
        else if (total <= 10)
            offsetX = 4;
        else if (total <= 15)
            offsetX = 2;
        else
            offsetX = 1;
        offsetX = offsetX / 5f;
        Vector2 pos = this.transform.localPosition;
        sequence2.Append(this.transform.DOLocalMove(new Vector3(-offsetX * index + pos.x, pos.y, 0), 0.76f).SetEase(Ease.Linear));
        sequence2.Play();
    }

    //拾取后 飞到顶部道具栏的位置 需要实时获取
    public void Update()
    {
        liftTime = liftTime + Time.deltaTime;
        if (!IsFollow)
            return;    
        if (waitTime > 0)
        {
            waitTime = waitTime - Time.deltaTime;
            beginPos = transform.position;
            runTime = 0;
            return;
        }
        runTime += Time.deltaTime;
        if (IsFollowRole)
        {
            var pos = transform.position;
            EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
            if (entity == null)
                return;
            PrefabComponent prefabComp = entity.PrefabComponent;
            if (prefabComp == null || prefabComp.BattleObj == null)
                return;
            Vector3 realTargetPos = prefabComp.BattleObj.transform.position;
            pos.x = Mathf.Lerp (beginPos.x, realTargetPos.x, runTime / 0.4f);
            pos.y = Mathf.Lerp (beginPos.y, realTargetPos.y + 0.5f, runTime / 0.4f);
            transform.position = pos;
            // if (Vector3.Distance(transform.position, realTargetPos) < 0.4f)
            if (runTime >= 0.4f)
            {
                // GameObject.Destroy(gameObject);
                ReturnToPool();
            }
        }
        else
        {
            Vector3 realTargetPos = targetPos + (BattleController.Instance.GetCameraLayer().transform.position  - initCameraPos);
            var pos = transform.position;
            pos.x = Mathf.Lerp (beginPos.x, realTargetPos.x, runTime / 0.4f);
            pos.y = Mathf.Lerp (beginPos.y, realTargetPos.y, runTime / 0.4f);
            transform.position = pos;
            // if (Vector3.Distance(transform.position, realTargetPos) < 0.4f)
            if (runTime >= 0.4f)
            {
                // GameObject.Destroy(gameObject);
                ReturnToPool();
            }
        }
    }

}
