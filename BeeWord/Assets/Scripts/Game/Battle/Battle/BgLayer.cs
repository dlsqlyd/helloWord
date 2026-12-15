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
using DG.Tweening.Plugins.Core.PathCore;


public class BgLayer : MonoBehaviour
{ 
    public Transform bgLayer; 
    public Transform ChildLayer;  //用于震动动画
    public SpriteRenderer mainBgSp;     
    public Transform []distantViewTr;   //远景
    private const float bgWidth = 14.43f;
    private float moveBg1offset;
    private const string bgPath = "newbgs/level_battle/"; 
    private const string bgPathShadow = "newbgs/ui/act_shadow/";
    private Sequence selfSequence;
    private bool isBeginMove = false;
    public Transform distantViewTr1;
    public Transform distantViewTr2;
    private int lastChapter = -1;
    void Start()
    { 
        // closeShotTr1 = closeShotTr[0];
        // closeShotTr2 = closeShotTr[1];
        // distantViewTr1 = distantViewTr[0];
        // distantViewTr2 = distantViewTr[1];
        moveBg1offset = -bgWidth;//1.865f;
        // mainBgSp.transform.localPosition = new Vector3(BattleConst.ROLE_CAMERA_POSX,mainBgSp.transform.localPosition.y,mainBgSp.transform.localPosition.z);
        GameEvent.BattleContainer.AddListener<bool>(BattleEventType.BattleBgMove,OnBattleBgMove); 
        GameEvent.BattleContainer.AddListener<int>(BattleEventType.ShakeScreen,DoShakeAnimation);
        GameEvent.BattleContainer.AddListener(BattleEventType.PauseFrame, PauseFrame);
        GameEvent.BattleContainer.AddListener(BattleEventType.RecoverFrame, RecoverFrame);
        GameUtils.SetBattleObjectAdapt(bgLayer.transform);
        ResetBgPos();
        RefreshBgImg();
    }

    private void Update()
    {
        if (!isBeginMove)
            return;
        OnBgMove(distantViewTr, 0.11f);
    }

    void OnDestroy()
    {
        GameEvent.BattleContainer.RemoveListener<bool>(BattleEventType.BattleBgMove, OnBattleBgMove);
        GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.ShakeScreen, DoShakeAnimation);
        GameEvent.BattleContainer.RemoveListener(BattleEventType.PauseFrame, PauseFrame);
        GameEvent.BattleContainer.RemoveListener(BattleEventType.RecoverFrame, RecoverFrame);
        // ManagerCenter.ResMgr.ReleaseInstance(distantViewTr1.gameObject);
        // ManagerCenter.ResMgr.ReleaseInstance(distantViewTr2.gameObject);
        ManagerCenter.ResMgr.ReleaseInstance(mainBgSp.gameObject);

    } 

    public void ResetBgPos()
    {
        bgLayer.transform.localPosition = new Vector3(0,bgLayer.transform.localPosition.y,bgLayer.transform.localPosition.z);
        distantViewTr1.transform.localPosition = new Vector3(0,distantViewTr1.transform.localPosition.y,distantViewTr1.transform.localPosition.z);
        distantViewTr2.transform.localPosition = new Vector3(Math.Abs(moveBg1offset),distantViewTr2.transform.localPosition.y,distantViewTr2.transform.localPosition.z);
        //GameUtils.SetBattleObjectAdapt(bgLayer.transform);
    }
    
    public void RefreshBgImg()
    {
        int chapter = DataCenter.AdventureData.CurLevel;
        if (lastChapter == chapter)
        {
            return;
        }
        lastChapter = chapter;
        MainChapterCfg cfg = ConfigCenter.MainChapterCfgColl.GetDataById(chapter);
        string path = string.Format("bgs/adventure/bg_battle_map{0}.png", cfg.Map);
        ManagerCenter.ResMgr.LoadAssetAsync<Sprite>(path, (Sprite _sprite)=> {
            distantViewTr1.GetComponent<SpriteRenderer>().sprite = _sprite;
            distantViewTr2.GetComponent<SpriteRenderer>().sprite = _sprite;
        });
    }

    private void OnBattleBgMove(bool isBegin)
    {
        isBeginMove = isBegin;
        RefreshBgImg();
    }

    private void OnBgMove(Transform[] trs,float x)
    { 
        // Debug.Log("------------ OnBgMove = " + BattleController.Instance.BattleLogic.LogicFrame); 
        Transform tr1 = trs[0];
        Transform tr2 = trs[1];
        Vector3 bgPos = tr1.localPosition;
        bgPos.x -= x;
        tr1.localPosition = bgPos; 
        //计算第二个背景位置
        bgPos = tr2.localPosition;
        bgPos.x -= x;
        tr2.localPosition = bgPos;
        //替换背景位置
        bgPos = tr1.localPosition;
        if(bgPos.x <= moveBg1offset)
        {
            trs[0] = tr2;
            trs[1] = tr1;
            bgPos.x = tr2.localPosition.x - moveBg1offset;
            tr1.localPosition = bgPos;
        }
    } 

    public void DoShakeAnimation(int force)
    {
        var actTran = transform.parent;
        var pos = actTran.localPosition;
        pos.x = 0;
        pos.y = 0;
        actTran.localPosition = pos;
         //控制icon的Y轴动画
        Sequence sequence = DOTween.Sequence();
        sequence.SetAutoKill(true);
        sequence.SetLink(actTran.gameObject); 
        sequence.Append(actTran.DOLocalMove(new Vector3(pos.x - 0.03f * force, pos.y, pos.z), 0.04f).SetEase(Ease.OutSine));    
        sequence.Append(actTran.DOLocalMove(new Vector3(pos.x + 0.06f * force, pos.y, pos.z), 0.08f).SetEase(Ease.InSine)); 
        sequence.Append(actTran.DOLocalMove(new Vector3(pos.x - 0.02f * force, pos.y, pos.z), 0.05f).SetEase(Ease.OutSine));    
        sequence.Append(actTran.DOLocalMove(new Vector3(pos.x + 0.02f * force, pos.y, pos.z), 0.05f).SetEase(Ease.InSine));  
        sequence.Append(actTran.DOLocalMove(new Vector3(pos.x - 0.01f * force, pos.y, pos.z), 0.03f).SetEase(Ease.OutSine));    
        sequence.Append(actTran.DOLocalMove(new Vector3(pos.x, pos.y, pos.z), 0.03f).SetEase(Ease.InSine));  
        sequence.Play();
        sequence.OnComplete(() =>
        {
            selfSequence = null;
        });
        selfSequence = sequence;
       
    }

    private void PauseFrame()
    {
        if (selfSequence != null) 
            selfSequence.Pause();
    }

    private void RecoverFrame()
    {
        if (selfSequence != null) 
            selfSequence.Play();
    }
}
