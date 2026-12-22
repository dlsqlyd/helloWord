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
    public struct HurtFontSize{
        public HurtType hurtType;
        public int fontSize;
    }

    public class BattleHurtTextObj : UIObject
    {
        public TextMeshProUGUI hurtText;
        public Image icon;
        public float OutLineSize = 0.2f;
        public Dictionary<HurtType, int> FontSizeMap = new Dictionary<HurtType, int>();
        [Tooltip("  Hurt：伤害\n Heal：治疗\n Miss：闪避\n Cirt：暴击\n Exp：经验\n Power：能量/怒气\n SKill：用技能 ")]
        public List<HurtFontSize> FontSizeList = new List<HurtFontSize>();
        [SerializeField] private Animator _animator;
        // private Sequence sequence;
        private Vector3 initCameraUIPos;
        private HurtLayerObj HurtLayerObj;
        private Vector3 beginPos;
        public HurtType HurtType;
        private Action<BattleHurtTextObj> finishCall;
        private int moodAnimatorStateHash;
        private bool isAnimatorPlaying;
        private bool hasObservedAnimatorStart;
        public int EntityId{get;private set;}
        void Awake()
        {
            moodAnimatorStateHash = Animator.StringToHash("Base Layer.battle_hurt_text_mood");
            foreach (var item in FontSizeList)
            {
                FontSizeMap.Add(item.hurtType, item.fontSize);
            }
        }

        public void SetTextSize()
        {

        }
        public void PlayAnima(CAMP_TYPE campType, int entityId, string text,string textColor,Action<BattleHurtTextObj> finishCall,HurtType hurtType)
        {
            isAnimatorPlaying = false;
            hasObservedAnimatorStart = false;
            this.finishCall = finishCall;
            this.EntityId = entityId;
            hurtText.gameObject.SetActive(true);
            ColorUtility.TryParseHtmlString(textColor,out var color);
            HurtType = hurtType;
            icon.gameObject.SetActive(hurtType == HurtType.Cirt || hurtType == HurtType.Power
                                      || hurtType == HurtType.PARRY || hurtType == HurtType.BRKL);
            hurtText.enableVertexGradient = false;
            if (hurtType == HurtType.SKill)
            {
                hurtText.enableVertexGradient = true;
                ColorUtility.TryParseHtmlString("#e9b017",out var color2);
                Color topcolor = color2;
                ColorUtility.TryParseHtmlString("#fede34",out color2);
                Color bottomcolor = color2;
                hurtText.colorGradient = new TMPro.VertexGradient(topcolor, topcolor, bottomcolor, bottomcolor);
                hurtText.color = new Color(1f, 1f, 1f);
            }
            switch(hurtType)
            {
                // case HurtType.Miss:
                //     text = "";
                //     GameUtils.SetLanSkillImage(baseUI, icon, "dodge", (image)=>{
                //         image.SetNativeSize();
                //     });
                //     break;
                // case HurtType.ABSORB:
                //     text = "";
                //     GameUtils.SetLanSkillImage(baseUI, icon, "absorb", (image)=>{
                //         image.SetNativeSize();
                //     });
                //     break;
                // case HurtType.PARRY:
                //     text = "";
                //     GameUtils.SetLanSkillImage(baseUI, icon, "block", (image)=>{
                //         image.SetNativeSize();
                //     });
                //     break;
                // case HurtType.BRKL:
                //     text = "";
                //     GameUtils.SetLanSkillImage(baseUI, icon, "breach", (image)=>{
                //         image.SetNativeSize();
                //     });
                //     break;
                // case HurtType.SKill:
                //     GameUtils.SetLanSkillImage(baseUI, icon, text, (image)=>{
                //         image.SetNativeSize();
                //     });
                //     break;
                // case HurtType.Power:
                //     GameUtils.SetLanSkillImage(baseUI, icon, "mp", (image)=>{
                //         image.SetNativeSize();
                //     });
                //     break;
                case HurtType.Cirt:
                    baseUI.SetImageSprite(icon, GameConst.ImageBattlePath, "battle_icon_crit", (image)=>{
                        image.SetNativeSize();
                    });
                    break;
            }
           
            if (FontSizeMap.ContainsKey(hurtType))
                hurtText.fontSize = FontSizeMap[hurtType];
            else
                hurtText.fontSize = 66;
            hurtText.color = color;
            hurtText.text = text;
            float posX = hurtText.transform.localPosition.x;
            hurtText.transform.localScale = Vector3.one;
            hurtText.transform.localPosition = new Vector3(posX, 0, 0);

            if (_animator == null)
            {
                Debug.LogError("BattleHurtTextObj Animator 未绑定", this);
                FinishAnimation();
                return;
            }

            _animator.Play(moodAnimatorStateHash, 0, 0f);
            isAnimatorPlaying = true;

            /*
            sequence = DOTween.Sequence();
            sequence.Append(hurtText.DOFade(1, 0f));
            sequence.SetAutoKill(true);
            sequence.SetLink(hurtText.gameObject); 
            var scaleTween1 = hurtText.transform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), 0.05f).SetEase(Ease.InOutQuad);
            sequence.Append(scaleTween1);
            var scaleTween2 = hurtText.transform.DOScale(Vector3.one, 0.05f).SetEase(Ease.InOutQuad);
            sequence.Append(scaleTween2);
            
            EntityBase entity = BattleDataManager.Instance.GetEntity(BattleDataManager.Instance.GetWorld(), this.EntityId);
            if (hurtType == HurtType.Dot)
                sequence.AppendInterval(0.4f);
            else
            {
                if (entity != null && BattleUtils.IsMonster(entity.CampComponent))
                    sequence.AppendInterval(0.4f);
                else
                    sequence.AppendInterval(0.4f);
            }
            sequence.Append(hurtText.DOFade(0f, 0.1f));
            sequence.OnComplete(() =>
            { 
                sequence.Kill();
                sequence = null; 
                this.finishCall?.Invoke(this);
                this.finishCall = null;
            
            });
            */
        }
 
        public void InitPosition(BaseUI baseUI, CAMP_TYPE campType, HurtLayerObj hurtLayerObj, HurtType hurtType, Vector3 uiPos)
        {
            HurtLayerObj = hurtLayerObj;
            initCameraUIPos = hurtLayerObj.ReferUIPos;
            this.transform.localPosition = uiPos;
            beginPos = uiPos;
            this.baseUI = baseUI;
            // if (CAMP_TYPE.CampAttack == campType)
            //     transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);   
            // else
            //     transform.localScale = Vector3.one;
        } 

        public void Update()
        {
            if (!isAnimatorPlaying)
                return;

            if (_animator == null)
            {
                FinishAnimation();
                return;
            }

            if (HurtLayerObj == null)
                return;

            AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.fullPathHash != moodAnimatorStateHash)
                return;
            if (!hasObservedAnimatorStart)
            {
                hasObservedAnimatorStart = true;
                return;
            }
            if (stateInfo.normalizedTime >= 1f)
            {
                FinishAnimation();
                return;
            }

            Vector3 pos = transform.localPosition;
            pos.x = beginPos.x + (HurtLayerObj.ReferUIPos  - initCameraUIPos).x;
            transform.localPosition = pos;
        }

        private void FinishAnimation()
        {
            isAnimatorPlaying = false;
            hasObservedAnimatorStart = false;
            Action<BattleHurtTextObj> callback = finishCall;
            finishCall = null;
            callback?.Invoke(this);
        }

        public override void Clear()
        {
            isAnimatorPlaying = false;
            hasObservedAnimatorStart = false;
            finishCall = null;
            gameObject.SetActive(false);
            hurtText.gameObject.SetActive(false);
            HurtLayerObj = null;
        } 
    }
} 

#endif  // [disabled]
