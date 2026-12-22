#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using SP.Base;
using System;
using System.Collections.Generic;
using System.Collections;

namespace Slot.Game
{
	public class MainHangUpScoreNumObj : MainHangUpScoreNumObjBase
	{
        public Animator UpAnimator;
        public Animator DownAnimator;
        public MainHangUpScoreNumAnimEvent UpNumberAnimEventObj;
        public MainHangUpScoreNumAnimEvent DownNumberAnimEventObj;

        private readonly int ShowSimpleMaxNumCount = 3; // 显示简单数字，最多显示的数字个数

        private int curIndex;
        private int lastNum;
        private List<int> flipSequence; // 数字队列
        private int targetNum;
        private Action allCompleteCallback;
        private Dictionary<string, Sprite> cacheResDic; // 资源缓存

        private bool isPlaying;

        public override void Init()
        {
            base.Init();
            flipSequence = new List<int>();
            cacheResDic = new Dictionary<string, Sprite>();

            UpNumberAnimEventObj.SetUpFirstAnimEvent(OnUpFirstAnimComplete);
            UpNumberAnimEventObj.SetUpSecondAnimEvent(OnUpSecondAnimComplete);
            UpNumberAnimEventObj.SetUpThirdAnimEvent(OnUpThirdAnimComplete);


            DownNumberAnimEventObj.SetDownOneChangeTargetEvent(OnDownOneChangeTargetEvent);
            DownNumberAnimEventObj.SetDownOneEndEvent(OnDownOneEndEvent);
            DownNumberAnimEventObj.SetDownTwoChangeNextEvent(OnDownTwoChangeNextEvent);
            DownNumberAnimEventObj.SetDownTwoChangeTargetEvent(OnDownTwoChangeTargetEvent);
            DownNumberAnimEventObj.SetDownTwoEndEvent(OnDownTwoEndEvent);

            isPlaying = false;
        }

        public void SetValue(int num, bool simple, Action animComplete)
        {
            if (isPlaying) return;
            isPlaying = true;
            allCompleteCallback = animComplete;
            targetNum = num;
            bool changed = num != lastNum;
            if (!changed)
            {
                OnNumberChangeCompleted();
                return;
            }

            int showNumCount = 0;
            flipSequence.Clear();
            int temp = lastNum;
            while (true)
            {
                flipSequence.Add(temp);
                showNumCount++;
                if (temp == targetNum) break;
                temp = (temp + 1) % 10; // 数字在0-9循环
            }

            if (simple && showNumCount > ShowSimpleMaxNumCount)
            {
                int removeCount = showNumCount - ShowSimpleMaxNumCount;
                flipSequence.RemoveRange(0, removeCount);
            }

            StartShowUpNum(0, animComplete);
        }

        public void SetValueWithoutAnim(int num)
        {
            ClearNumbers();
            SetImage(e_up1Img, $"{num}_up1");
            SetImage(e_down4Img, $"{num}_down4");
        }

        private void ClearNumbers()
        {
            cacheResDic.Clear();
            lastNum = 0;
            curIndex = 0;
            isPlaying = false;

            e_up1Img.gameObject.SetActive(true);
            e_up2Img.gameObject.SetActive(false);
            e_up3Img.gameObject.SetActive(false);
            e_up4Img.gameObject.SetActive(false);
            e_up5Img.gameObject.SetActive(false);

            e_down1Img.gameObject.SetActive(false);
            e_down2Img.gameObject.SetActive(false);
            e_down3Img.gameObject.SetActive(false);
            e_down4Img.gameObject.SetActive(true);
        }

        // 显示上半部分数字
        private void StartShowUpNum(int startIndex, Action onComplete)
        {
            curIndex = startIndex;
            PlayUpFirstAnim();
        }

        #region 上部分动画


        // 第一段动画播放完成
        private void OnUpFirstAnimComplete()
        {
            // 如果只有一个数字，就跳过第二段动画, 否则还是播放第二段动画
            //RELog.LogError($"--->>>>> 第一段动画播放结束   curIndex:{curIndex}");
            if (flipSequence.Count <= 2)// 只有一个数字变化,跳过第二段动画
            {
                PlayUpThirdAnim();
                return;
            }

            // 播放第二段动画
            PlayUpSecondAnim();
        }

        // 第二段动画播放完成
        private void OnUpSecondAnimComplete()
        {
            //RELog.LogError($"--->>>>> 第二段动画播放结束   curIndex:{curIndex}");
            if (curIndex >= flipSequence.Count - 2) // 不足以显示两个数字，直接开始播放第三段动画
            {
                PlayUpThirdAnim();
                return;
            }
            PlayUpSecondAnim();
        }

        // 第三段动画播放完成
        private void OnUpThirdAnimComplete()
        {
            // 播放下部分动画
            //RELog.LogError($"--->>>>> 第三段动画播放结束");
            PlayDownAnim();
        }

        // 播放上半部分第一段动画
        private void PlayUpFirstAnim()
        {
            UpAnimator.Rebind();
            //RELog.LogError($"********>>>>> 开始播放第一段动画  lastNum:{lastNum}");
            SetImage(e_up1Img, $"{lastNum}_up1");
            SetImage(e_up2Img, $"{lastNum}_up2");
            SetImage(e_up3Img, $"{lastNum}_up3");
            UpAnimator.Play("e_up_go_all_a", 0, 0);
        }

        // 播放上半部分第二段动画
        private void PlayUpSecondAnim()
        {
            int num1 = GetNum(curIndex);
            int num2 = GetNum(curIndex + 1);
            //RELog.LogError($"********>>>>> 开始播放第二段动画 curIndex:{curIndex}   num1:{num1}   num2:{num2}");
            SetImage(e_up1Img, $"{targetNum}_up1");
            SetImage(e_up2Img, $"{num1}_up2");
            SetImage(e_up3Img, $"{num1}_up3");
            SetImage(e_up4Img, $"{num2}_up4");
            SetImage(e_up5Img, $"{num2}_up5");
            UpAnimator.Play("e_up_go_all_b", 0, 0);
            curIndex++;
        }

        // 播放上半部分第三段动画
        private void PlayUpThirdAnim()
        {
            // 第三段动画
            int finalNum = GetNum(flipSequence.Count - 2);
            //RELog.LogError($"********>>>>> 开始播放第三段动画   targetNum:{targetNum}  finalNum:{finalNum}");
            SetImage(e_up1Img, $"{targetNum}_up1");
            SetImage(e_up4Img, $"{finalNum}_up2"); // 倒数第一个数字
            SetImage(e_up5Img, $"{finalNum}_up3"); // 倒数第一个数字
            UpAnimator.Play("e_up_go_all_c", 0, 0);
        }

        #endregion


        #region 下部分动画

        // 播放下半部分动画
        private void PlayDownAnim()
        {
            DownAnimator.Rebind();
            if (flipSequence.Count <= 2)
            {
                PlayDownOneAnim();
            }
            else
            {
                PlayDownTwoAnim();
            }
        }

        // 播放
        private void PlayDownOneAnim()
        {
            int endNum = flipSequence[flipSequence.Count - 1];
            //RELog.LogError($"********>>>>> 开始播放下半部分单数字动画  endNum:{endNum}");
            SetImage(e_down4Img, $"{lastNum}_down4");
            SetImage(e_down1Img, $"{endNum}_down1");
            SetImage(e_down2Img, $"{endNum}_down2");
            SetImage(e_down3Img, $"{endNum}_down3");

            DownAnimator.Play("e_down_go_1", 0, 0);
        }

        private void PlayDownTwoAnim()
        {
            int endNum = flipSequence[flipSequence.Count - 2];
            //RELog.LogError($"********>>>>> 开始播放下半部分多数字动画  endNum:{endNum}");
            SetImage(e_down4Img, $"{lastNum}_down4");
            SetImage(e_down1Img, $"{endNum}_down1");
            SetImage(e_down2Img, $"{endNum}_down2");
            SetImage(e_down3Img, $"{endNum}_down3");
            DownAnimator.Play("e_down_go_3", 0, 0);
        }

        private void OnDownOneChangeTargetEvent()
        {
            //RELog.LogError($"********>>>>> 开始播放下半部分单数字动画  切换目标  targetNum:{targetNum}");
            SetImage(e_down4Img, $"{targetNum}_down4"); // 设置目标数字
        }

        private void OnDownOneEndEvent()
        {
            OnNumberChangeCompleted();
        }

        private void OnDownTwoChangeNextEvent()
        {
            int endNum = flipSequence[flipSequence.Count - 1];
            //RELog.LogError($"********>>>>> 开始播放下半部分多数字动画  切换数字  endNum:{endNum}");
            SetImage(e_down4Img, $"{lastNum}_down4");
            SetImage(e_down1Img, $"{endNum}_down1");
            SetImage(e_down2Img, $"{endNum}_down2");
            SetImage(e_down3Img, $"{endNum}_down3");
        }

        private void OnDownTwoChangeTargetEvent()
        {
            //RELog.LogError($"********>>>>> 开始播放下半部分多数字动画  切换目标  targetNum:{targetNum}");
            SetImage(e_down4Img, $"{targetNum}_down4"); // 设置目标数字
        }

        private void OnDownTwoEndEvent()
        {
            OnNumberChangeCompleted();
        }


        private void OnNumberChangeCompleted()
        {
            lastNum = targetNum;
            isPlaying = false;
            allCompleteCallback?.Invoke();
        }

        #endregion

        private void SetImage(Image img, string res)
        {
            if (cacheResDic.ContainsKey(res))
            {
                img.sprite = cacheResDic[res];
            }
            else
            {
                baseUI.SetImageSprite(img, GameConst.ImageNumberPath, res, (img)=>
                {
                    if (cacheResDic.ContainsKey(res)) return;
                    cacheResDic.Add(res, img.sprite);
                });
            }
        }

        private int GetNum(int index)
        {
            if (index >= flipSequence.Count) return -1;
            return flipSequence[index];
        }
    }
}

#endif  // [disabled]
