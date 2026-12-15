using UnityEngine;
using TMPro;
using SP.Framework;
using UnityEngine.UI;
using DG.Tweening;
using System;
using Random = UnityEngine.Random;
using Slot.Config;

namespace Slot.Game
{

    public class BoxResFlyObj : UIObject
    {
        public Image icon;
        public TextMeshProUGUI num;

        public FlyIconType flyIconType;
        
        public override void Init()
        {
            icon.transform.localPosition = new Vector3(0, 0, 0);
            num.transform.localPosition = new Vector3(0, 0, 0);
            this.transform.localPosition = new Vector3(0, 0, 0);
            this.transform.localScale = new Vector3(1, 1, 1);
            this.gameObject.SetActive(true);
        }
        
        public override void Refresh()
        {
        }

        /// <summary>
        /// 分三段
        /// 第一段：从一点喷出，从下往上飞，并且伴随往右或则往左不动的位移（可能是一个自由落地），【喷出时间随机，落地的高度随机，左右位移递增】
        /// 第二段：落地后回弹两下（小抛物线）
        /// 第三段：icon渐变消失，数字渐变出现并往上飞出来
        /// 最后释放自己
        /// </summary>
        public void ShowFly(int showNum, int index, int total, Action<BoxResFlyObj> onComplete = null)
        {
            index = index - total / 2;
            num.text = "+" + showNum;
            //控制icon的Y轴动画
            Sequence sequence = DOTween.Sequence();
            sequence.SetAutoKill(true);
            Random.seed = (int)System.DateTime.Now.Ticks + index + showNum * 10000;
            float delay = Random.Range(1, 5) / 10f;
            int lineY = Random.Range(10, 60);
            sequence.Append(icon.DOFade(0, 0f));
            sequence.AppendInterval(delay);
            sequence.Append(icon.DOFade(1, 0f));
            sequence.Append(icon.transform.DOLocalMove(new Vector3(0, 220 + lineY, 0), 0.4f).SetEase(Ease.OutSine));    
            sequence.Append(icon.transform.DOLocalMove(new Vector3(0, lineY, 0), 0.4f).SetEase(Ease.InSine)); 
            sequence.Append(icon.transform.DOLocalMove(new Vector3(0, 100 + lineY / 2, 0), 0.2f).SetEase(Ease.OutSine));    
            sequence.Append(icon.transform.DOLocalMove(new Vector3(0, lineY, 0), 0.2f).SetEase(Ease.InSine));  
            sequence.Append(icon.transform.DOLocalMove(new Vector3(0, 50 + lineY / 4, 0), 0.1f).SetEase(Ease.OutSine));    
            sequence.Append(icon.transform.DOLocalMove(new Vector3(0, lineY, 0), 0.1f).SetEase(Ease.InSine));  
            sequence.AppendInterval(0.1f);
            sequence.Append(icon.DOFade(0, 0.1f));
            sequence.Play();

            //控制整个节点的X轴动画
            Sequence sequence2 = DOTween.Sequence();
            sequence2.SetAutoKill(true);
            sequence2.AppendInterval(delay);
            int offsetX = 60;
            if (total <= 5)
                offsetX = 80;
            else if (total <= 10)
                offsetX = 60;
            else if (total <= 15)
                offsetX = 50;
            else
                offsetX = 40;
            sequence2.Append(this.transform.DOLocalMove(new Vector3(-offsetX * index, 0, 0), 1.5f).SetEase(Ease.Linear));    
            sequence2.Play();  

            //控制文本的上飘动画
            Sequence sequence3 = DOTween.Sequence();
            sequence3.SetAutoKill(true);
            sequence3.Append(num.DOFade(0, 0f));
            sequence3.AppendInterval(delay + 1.4f);
            sequence3.Append(num.DOFade(1, 0f));
            sequence3.Append(num.transform.DOLocalMove(new Vector3(0, 200, 0), 1f).SetEase(Ease.Linear));    
            sequence3.Append(num.DOFade(0, 0.3f));
            sequence3.Play();  

            sequence3.OnComplete(() =>
            {
                ReleaseSelf();
                sequence3 = null;
                onComplete?.Invoke(this);
                onComplete = null;
            });     
        }    

        public void ReleaseSelf(bool destroy = false)
        {
            ManagerCenter.ResMgr.ReleaseInstance(this.gameObject);
            if (destroy)
            {
                UnityEngine.Object.Destroy(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
