#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections.Generic;
using BGame.Battle;
using DG.Tweening;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Battle
{ 
    [Serializable]

    public class BattleSkillNameTextObj : UIObject
    {
        public TextMeshProUGUI hurtText;
        public Image bg;
        public float OutLineSize = 0.2f;

        private Sequence sequence;
      
        public HurtType HurtType;
        public int EntityId{get;private set;}
        void Awake()
        {
        }

        public void SetTextSize()
        {

        }
        public void PlayAnima(int entityId, string text,HurtType hurtType)
        {
            bg.gameObject.SetActive(true);
            this.EntityId = entityId;
            HurtType = hurtType;
            hurtText.text = text;
            float posX = hurtText.transform.localPosition.x;
            bg.transform.localScale = Vector3.one;
            bg.transform.localPosition = new Vector3(posX, 0, 0);
            
            sequence = DOTween.Sequence();
            sequence.Append(bg.DOFade(1, 0f));
            sequence.SetAutoKill(true);
            sequence.SetLink(bg.gameObject); 
            var scaleTween1 = bg.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.1f).SetEase(Ease.InOutQuad);
            sequence.Append(scaleTween1);
            var scaleTween2 = bg.transform.DOScale(Vector3.one, 0.1f).SetEase(Ease.InOutQuad);
            sequence.Append(scaleTween2);
            sequence.AppendInterval(0.6f);
            
            sequence.Append(hurtText.DOFade(0f, 0.1f));
            sequence.OnComplete(() =>
            { 
                sequence.Kill();
                sequence = null;
                GameObject.Destroy(gameObject);
            });
        }
        
        public void InitPosition(Vector3 uiPos)
        {
            this.transform.localPosition = uiPos;
            this.baseUI = baseUI;
        } 
        public override void Clear()
        {
            gameObject.SetActive(false);
            hurtText.gameObject.SetActive(false);
        } 
    }
} 

#endif  // [disabled]
