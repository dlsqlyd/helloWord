#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using DG.Tweening;
using SP.Base;
using UnityEngine.EventSystems;
using Random = UnityEngine.Random;

namespace Slot.Game
{
    public enum PlayerAdvanceBallType
    {
        Black = 1, // 黑色残魂
        Red = 2, // 红色残魂
    }

    public class PlayerAdvanceMainUI : PlayerAdvanceMainUIBase
    {
        public override bool FullScreen => false;

        public PlayerAdvanceExpBallObj BlackSoulTemplateObj; // 黑色残魂模板
        public PlayerAdvanceExpBallObj RedSoulTemplateObj; // 红色残魂模板
        public UISpineRoleObject CharacterSpine;
        public CommonResObj CommonResObj;

        public RectTransform dragEffect;
        public RectTransform useItemEffect;
        public Vector2 controlPoint1Offset = new Vector2(-100, 150); // 控制点1相对起点的偏移
        public Vector2 controlPoint2Offset = new Vector2(100, 150); // 控制点2相对终点的偏移

        private readonly int black_soul_max_num = 7; // 黑色残魂最多显示数量
        private readonly int red_soul_max_num = 5; // 红色残魂最多显示数量
        private readonly float expFlyTime = 1.0f; // 经验飞行时间
        private const float redBallCollisionScale = 0.7f;
        private const float maxCrossBallOverlapRatio = 0.8f;

        private PlayerAdvanceDataHub dataHub => DataCenter.PlayerAdvanceData;
        private PlayerAdvanceCfg advanceCfg;
        private List<PlayerAdvanceExpBallObj> blackSoulObjs;
        private List<PlayerAdvanceExpBallObj> redSoulObjs;
        private long lastBlackSoulNum;
        private long lastRedSoulNum;
        private long flyExpTotalExp;
        private int progressAddExpShowCount;

        private int checkShowFingerTime; // 检测手指显示
        private int checkSoulTimeInterval; // 检查残魂数量时间间隔
        
        // 拖拽状态标记
        private bool isDragging = false;


        public override void Init()
        {
            base.Init();
            BlackSoulTemplateObj.SetBaseUI(this);
            RedSoulTemplateObj.SetBaseUI(this);
            BlackSoulTemplateObj.gameObject.SetActive(false);
            RedSoulTemplateObj.gameObject.SetActive(false);
            CommonResObj.SetBaseUI(this);
            CommonResObj.Init();

            blackSoulObjs = new List<PlayerAdvanceExpBallObj>();
            redSoulObjs = new List<PlayerAdvanceExpBallObj>();
            e_flyExpRtf.gameObject.SetActive(false);
        }

        public override void Refresh()
        {
            checkShowFingerTime = 0;
            checkSoulTimeInterval = 0;
            e_addProgressGo.SetActive(false);
            HideFinger();

            CheckAndShowAddExpUI();
            RefreshCharacter();
            RefreshPanel();
            InitSoulObjs();
        }

        public override void LanguageChange()
        {
            e_useBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips6);
        }

        private void RefreshCharacter()
        {
            // CharacterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(DataCenter.EquipData.GetWearedEquipCfgIds()));
        }

        private void RefreshPanel()
        {
            advanceCfg = dataHub.CurAdvanceCfg;
            e_progressAddExpGo.SetActive(false);
            RefreshBottom();
            CommonResObj.SetData(advanceCfg.ItemId);
        }

        private void RefreshBottom()
        {
            var lanCfg = ConfigCenter.PlayerAdvanceLanguageCfgColl.GetDataById(dataHub.AdvancedId);
            e_advanceTxt.text = lanCfg.ArenaLv;
            RefreshBottomBtn();
            flyExpTotalExp = dataHub.Exp;
            RefreshProgressAndStageBtn(dataHub.Exp);
        }

        private void RefreshProgressAndStageBtn(long totalExp)
        {
            e_stageBtn.gameObject.SetActive(false);

            e_fullProgressGo.SetActive(false);
            long curExp = totalExp;
            int nextAdvanceId = dataHub.AdvancedId + 1;
            var nextCfg = ConfigCenter.PlayerAdvanceCfgColl.GetDataById(nextAdvanceId);
            bool isMax = nextCfg == null;
            long ownExp = curExp - advanceCfg.Exp;
            if (isMax)
            {
                e_progressTxt.text = $"{ownExp}/{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips1)}";
                e_progressImg.fillAmount = 1;
            }
            else
            {
                long nextNeedExp = nextCfg?.Exp ?? 0;
                long needExp = nextNeedExp - advanceCfg.Exp;
                float r = ownExp * 1.0f / needExp;
                r = Mathf.Clamp01(r);
                e_progressImg.fillAmount = r;
                e_progressTxt.text = $"{ownExp}/{needExp}";

                if (r >= 1)
                {
                    e_fullProgressGo.SetActive(true);  // 满经验闪烁状态
                    e_stageBtn.gameObject.SetActive(true);
                    e_stageBtnTxt.text = ConfigCenter.GetGlobalString(nextCfg.Class == 1 ? GlobalLanguageId.ConfPlayerAdvanceTips2 : GlobalLanguageId.ConfPlayerAdvanceTips3);
                }
            }
        }

        // 增加经验， 飞入经验，然后闪烁增加数值，进度条变化
        private void FlyExp(long addExp, UIObject obj = null)
        {
            // dataHub.Exp 会先于飞行动画更新，因此使用 UI 自己的经验游标为本次动画固定目标值。
            flyExpTotalExp += addExp;
            long targetTotalExp = flyExpTotalExp;

            // 每次飞行使用独立实例，避免连续触发时相互覆盖。
            var flyExpRtf = Instantiate(e_flyExpRtf, e_flyExpRtf.parent, false);
            flyExpRtf.gameObject.SetActive(false);

            e_progressAddExpGo.SetActive(false);
            e_addProgressGo.SetActive(false);

            if (obj != null)
            {
                flyExpRtf.position = obj.transform.position;
            }
            else
            {
                var parentRtf = flyExpRtf.parent as RectTransform;
                var uiCamera = ManagerCenter.UiMgr.uiCamera;
                if (RectTransformUtility.ScreenPointToWorldPointInRectangle(parentRtf, new Vector2(Screen.width * 0.5f, Screen.height * 0.5f), uiCamera, out var screenCenter))
                {
                    flyExpRtf.position = screenCenter;
                }
            }

            DOTween.Sequence()
                .AppendCallback(() => flyExpRtf.gameObject.SetActive(true))
                .Append(flyExpRtf.DOMove(e_progressAddExpGo.transform.position, expFlyTime))
                .AppendCallback(() =>
                {
                    flyExpRtf.gameObject.SetActive(false);
                    progressAddExpShowCount++;
                    e_progressAddTxt.text = $"+{addExp}";
                    RefreshProgressAndStageBtn(targetTotalExp);
                    e_progressAddExpGo.SetActive(true);
                    e_addProgressGo.SetActive(true);
                    RETime.Instance.CreateSchedule(() =>
                    {
                        e_addProgressGo.SetActive(false);
                        e_progressAddExpGo.SetActive(false);
                    }, 0.5f);
                })
                //.AppendInterval(1f)
                //.AppendCallback(() =>
                //{
                //    progressAddExpShowCount = Mathf.Max(0, progressAddExpShowCount - 1);
                //    if (progressAddExpShowCount == 0)
                //    {
                //        e_progressAddExpGo.SetActive(false);
                //    }
                //    RefreshProgressAndStageBtn(targetTotalExp);
                //})
                .SetLink(gameObject)
                .OnKill(() =>
                {
                    if (flyExpRtf != null) Destroy(flyExpRtf.gameObject);
                });
        }

        private void RefreshBottomBtn()
        {
            int itemId = advanceCfg.ItemId;
            long ownNum = DataCenter.BagData.GetItemNum(itemId);
            var cfg = ConfigCenter.ItemCfgColl.GetDataById(itemId);
            SetImageSprite(e_consumeImg, GameConst.IconItemPath, cfg.Icon);
            e_consumeNumTxt.text = ownNum == 0 ? $"<color={GameConst.Red1Color}>1</color>" : "1";
            RefreshBtnTime();
        }

        private void RefreshBtnTime()
        {
            int maxTime = dataHub.DailyCoreMaxTimes;
            int useTime = dataHub.DailyCoreTimes;
            int remainTime = maxTime - useTime;
            if (remainTime > 0)
            {
                e_remainTimeTxt.text = string.Empty;
                e_dailyLimitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips4, remainTime, maxTime);
            }
            else
            {
                e_dailyLimitTxt.text = string.Empty;
                e_remainTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips5, GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd));
            }

            bool showGrey = remainTime <= 0;
            GameUtils.SetGrey(e_useBtn.transform, showGrey);
            GameUtils.SetGreyText(e_useBtnTxt, showGrey);
            GameUtils.SetGrey(e_consumeImg.transform, showGrey);
            GameUtils.SetGreyText(e_consumeNumTxt, showGrey);
        }

        private void CheckAndShowAddExpUI()
        {
            int advanceId = dataHub.AdvancedId;
            var curAdvanceCfg = dataHub.CurAdvanceCfg;
            var cfgs = ConfigCenter.PlayerAdvanceCfgColl.DataItems;
            long totalExp = 0;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int id = cfg.Id;
                if (cfg.Grade >= curAdvanceCfg.Grade) break;
                int smallStage = cfg.Class;
                int calItemId = cfg.ItemId;
                if (smallStage != 1) continue;

                long ownNum = DataCenter.BagData.GetItemNum(calItemId);
                if (ownNum == 0) continue;

                dataHub.AddConvertOldItem(calItemId, ownNum);
                GetItemAddExp(calItemId, ownNum, ref totalExp);
            }

            if (totalExp == 0) return;
            var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
            tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips13, GameUtils.Num2Str(totalExp));
            tipsData.TipsType = CommonTipsType.NormalTip;
            tipsData.ShowBtnState = 1;
            CommonPopUIController.Instance.OpenSecondTips(tipsData);
            tipsData.OkCallBack = () =>
            {
                PlayerAdvanceController.Instance.SendPlayerAdvanceConvert();
            };
        }

        private void GetItemAddExp(int itemId, long num, ref long totalExp)
        {
            if (itemId == ItemConst.PlayerAdvanceExp) return;

            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(itemId);
            var useItem = itemCfg.Use[0];
            int useItemId = useItem.Id;
            long count = useItem.Count * num;
            if (useItemId == ItemConst.PlayerAdvanceExp)
            {
                totalExp += count;
                return;
            }

            GetItemAddExp(useItemId, count, ref totalExp);
        }


        #region 生成、管理残魂球

        private void InitSoulObjs()
        {
            InitBlackSoulObjs();
            InitRedSoulObjs();
        }

        private List<int> GetAverageBallNums(int num, int maxCount)
        {
            if (num < 0) return null;

            if (num < maxCount)
            {
                var result = new List<int>(num);
                for (int i = 0; i < num; i++) result.Add(1);
                return result;
            }

            int baseVal = num / maxCount;
            int remainder = num % maxCount;
            var list = new List<int>(maxCount);
            for (int i = 0; i < maxCount; i++)
            {
                list.Add(baseVal + (i < remainder ? 1 : 0));
            }
            return list;
        }

        // 黑色残魂球
        private void InitBlackSoulObjs()
        {
            lastBlackSoulNum = dataHub.BlackSoul; // 当前黑色残魂总数
            var nums = GetAverageBallNums((int)lastBlackSoulNum, black_soul_max_num);
            for (int i = 0; i < blackSoulObjs.Count; i++)
            {
                var obj = blackSoulObjs[i];
                obj.ResetBall();
            }

            for (int i = 0; i < nums.Count; i++)
            {
                int num = nums[i];
                var obj = GetBallObj(PlayerAdvanceBallType.Black);
                obj.SetData(num);
            }

            var showObjs = blackSoulObjs.FindAll(r => r.InUsing);
            var extraShowObjs = redSoulObjs.FindAll(r => r.InUsing);
            // 设置随机位置
            RefreshBallPosition(showObjs, extraShowObjs, null, PlayerAdvanceBallType.Black);
        }

        // 黑色残魂球
        private void InitRedSoulObjs()
        {
            lastRedSoulNum = dataHub.RedSoul; // 当前红色残魂总数
            var nums = GetAverageBallNums((int)lastRedSoulNum, red_soul_max_num);
            for (int i = 0; i < redSoulObjs.Count; i++)
            {
                var obj = redSoulObjs[i];
                obj.ResetBall();
            }

            for (int i = 0; i < nums.Count; i++)
            {
                int num = nums[i];
                var obj = GetBallObj(PlayerAdvanceBallType.Red);
                obj.SetData(num);
            }

            var showObjs = redSoulObjs.FindAll(r => r.InUsing);
            var extraShowObjs = blackSoulObjs.FindAll(r => r.InUsing);
            // 设置随机位置
            RefreshBallPosition(showObjs, extraShowObjs, null, PlayerAdvanceBallType.Red);
        }

        private void CheckAndAddSoulNum()
        {
            long blackSoul = dataHub.BlackSoul;
            long redSoul = dataHub.RedSoul;

            long blackNum = blackSoul - lastBlackSoulNum;
            long redNum = redSoul - lastRedSoulNum;

            if (redNum > 0)
            {
                AddBallNum(PlayerAdvanceBallType.Red, redNum);
            }

            if (blackNum > 0)
            {
                AddBallNum(PlayerAdvanceBallType.Black, blackNum);
            }

            lastBlackSoulNum = blackSoul;
            lastRedSoulNum = redSoul;
        }

        // 添加残魂数量
        private void AddBallNum(PlayerAdvanceBallType typ, long addNum)
        {
            var allBallObjs = typ == PlayerAdvanceBallType.Black ? blackSoulObjs : redSoulObjs;
            var extraBallObjs = typ == PlayerAdvanceBallType.Black ? redSoulObjs : blackSoulObjs;
            var showObjs = allBallObjs.FindAll(r => r.InUsing);
            var extraShowObjs = extraBallObjs.FindAll(r => r.InUsing);

            int maxNum = typ == PlayerAdvanceBallType.Black ? black_soul_max_num : red_soul_max_num;
            if (showObjs.Count < maxNum)
            {
                // 创建一个残魂球
                var obj = GetBallObj(typ);
                obj.SetData(addNum);
                // 更新球的位置
                RefreshBallPosition(showObjs, extraShowObjs, obj, typ);
                obj.gameObject.SetActive(typ == PlayerAdvanceBallType.Black);
                if (typ == PlayerAdvanceBallType.Red)
                {
                    PlayUseEffect(obj.transform, () =>
                    {
                        obj.gameObject.SetActive(true);
                        if (obj.getEffectGo != null)
                            obj.getEffectGo.SetActive(true); 
                        RETime.Instance.CreateSchedule(() =>
                        {
                            if (obj.getEffectGo != null)
                                obj.getEffectGo.SetActive(false);
                        }, 0.5f);
                    });
                }
                return;
            }

            // 随机找一个数量最少的球叠加
            List<PlayerAdvanceExpBallObj> canAddObjs = new List<PlayerAdvanceExpBallObj>();
            int min = int.MaxValue;
            for (int i = 0; i < showObjs.Count; i++)
            {
                var obj = showObjs[i];
                int addCount = obj.AddCount;
                if (addCount < min)
                {
                    min = addCount;
                    canAddObjs.Clear();
                    canAddObjs.Add(obj);
                }
                else if (addCount == min)
                {
                    canAddObjs.Add(obj);
                }
            }

            int randomIndex = Random.Range(0, canAddObjs.Count);
            var addObj = canAddObjs[randomIndex];
            if (typ == PlayerAdvanceBallType.Red)
            {
                PlayUseEffect(addObj.transform, () =>
                {
                    addObj.AddNum(addNum);
                    if (addObj.getEffectGo != null)
                        addObj.getEffectGo.SetActive(true);
                    RETime.Instance.CreateSchedule(() =>
                    {
                        if (addObj.getEffectGo != null)
                            addObj.getEffectGo.SetActive(false);
                    }, 0.5f);
                });
            }
            else
            {
                addObj.AddNum(addNum);
            }
        }

        private void PlayUseEffect(Transform target,Action callback = null)
        {
            Vector3 startWorldPos = e_useBtn.transform.position;
            Vector3 endWorldPos = target.position;
            //判断球在屏幕的左边还是右边
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, target.position);
            bool isOnRight = screenPoint.x >= 0;
            
            Vector3 cp1 = startWorldPos + new Vector3((isOnRight?1:-1) * controlPoint1Offset.x, controlPoint1Offset.y, 0);
            Vector3 cp2 = endWorldPos + new Vector3((isOnRight?1:-1) *controlPoint2Offset.x, controlPoint2Offset.y, 0);
            Sequence moveSequence = DOTween.Sequence();
            Vector3 previousPosition = startWorldPos;
            float elapsedTime = 0f;
            var duration = 0.5f;
            //使用实例，避免多次连续使用问题
            var useItemEffectRtf = Instantiate(useItemEffect, useItemEffect.parent, false);
            useItemEffectRtf.position = startWorldPos;
            useItemEffectRtf.gameObject.SetActive(true);
            moveSequence.Append(
                DOTween.To(() => elapsedTime, x => {
                        elapsedTime = x;
                
                        // 计算贝塞尔曲线上的位置
                        float t = elapsedTime / duration;
                
                        Vector3 currentPosition = CalculateCubicBezierPoint(t, startWorldPos, cp1, cp2, endWorldPos);
                
                        useItemEffectRtf.position = currentPosition;
                
                        Vector3 direction = (currentPosition - previousPosition).normalized;
                        if (direction != Vector3.zero)
                        {
                            float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
                            useItemEffectRtf.rotation = Quaternion.Euler(0, 0, -angle);
                        }
                
                        previousPosition = currentPosition;
                
                    }, duration, duration)
                    .SetEase(Ease.Linear)
            );
        
            moveSequence.OnComplete(() => {
                if(useItemEffectRtf != null) Destroy(useItemEffectRtf.gameObject);
                // useItemEffectRtf.gameObject.SetActive(false);
                callback?.Invoke();
            });
        }
    
        // 三次贝塞尔曲线计算
        private Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
        {
            float u = 1 - t;
            float tt = t * t;
            float uu = u * u;
            float uuu = uu * u;
            float ttt = tt * t;
        
            Vector3 point = uuu * p0; // (1-t)^3 * P0
            point += 3 * uu * t * p1; // 3(1-t)^2 * t * P1
            point += 3 * u * tt * p2; // 3(1-t) * t^2 * P2
            point += ttt * p3; // t^3 * P3
        
            return point;
        }

        private void RefreshBallPosition(List<PlayerAdvanceExpBallObj> showBallObjs, List<PlayerAdvanceExpBallObj> extraBallObjs, PlayerAdvanceExpBallObj insertBallObj, PlayerAdvanceBallType typ)
        {
            if (showBallObjs == null) return;
            float collisionScale = typ == PlayerAdvanceBallType.Red ? redBallCollisionScale : 1f;

            if (insertBallObj != null)
            {
                var occupiedRects = new List<Rect>();
                var extraRects = GetBallRects(extraBallObjs, insertBallObj);
                for (int i = 0; i < showBallObjs.Count; i++)
                {
                    var ballObj = showBallObjs[i];
                    if (ballObj == null || ballObj == insertBallObj) continue;
                    var ballObjRtf = ballObj.GetComponent<RectTransform>();
                    occupiedRects.Add(GetBallRect(ballObjRtf, ballObjRtf.anchoredPosition, collisionScale));
                }

                var insertRtf = insertBallObj.GetComponent<RectTransform>();
                if (TryGetRandomBallPosition(insertRtf, occupiedRects, extraRects, collisionScale, out var position))
                {
                    insertRtf.anchoredPosition = position;
                }
                else
                {
                    RELog.LogWarning("PlayerAdvance: 未找到可放置新增残魂球的位置。");
                }
            }
            else
            {
                const int layoutTryCount = 30;
                var extraRects = GetBallRects(extraBallObjs, null);
                for (int layoutTry = 0; layoutTry < layoutTryCount; layoutTry++)
                {
                    var placedRects = new List<Rect>();
                    var positions = new List<Vector2>();
                    bool success = true;

                    for (int i = 0; i < showBallObjs.Count; i++)
                    {
                        var ballObj = showBallObjs[i];
                        if (ballObj == null) continue;

                        var ballRtf = ballObj.GetComponent<RectTransform>();
                        if (!TryGetRandomBallPosition(ballRtf, placedRects, extraRects, collisionScale, out var position))
                        {
                            success = false;
                            break;
                        }

                        positions.Add(position);
                        placedRects.Add(GetBallRect(ballRtf, position, collisionScale));
                    }

                    if (!success) continue;

                    int positionIndex = 0;
                    for (int i = 0; i < showBallObjs.Count; i++)
                    {
                        var ballObj = showBallObjs[i];
                        if (ballObj == null) continue;
                        ballObj.GetComponent<RectTransform>().anchoredPosition = positions[positionIndex++];
                    }
                    return;
                }

                RELog.LogWarning("PlayerAdvance: 未找到满足边界、角色区域和覆盖限制的残魂球布局。");
            }
        }

        private List<Rect> GetBallRects(List<PlayerAdvanceExpBallObj> ballObjs, PlayerAdvanceExpBallObj ignoreBallObj)
        {
            var ballRects = new List<Rect>();
            if (ballObjs == null) return ballRects;

            for (int i = 0; i < ballObjs.Count; i++)
            {
                var ballObj = ballObjs[i];
                if (ballObj == null || ballObj == ignoreBallObj) continue;

                var ballRtf = ballObj.GetComponent<RectTransform>();
                ballRects.Add(GetBallRect(ballRtf, ballRtf.anchoredPosition));
            }

            return ballRects;
        }

        private bool TryGetRandomBallPosition(RectTransform ballRtf, List<Rect> occupiedRects, List<Rect> extraRects, float collisionScale, out Vector2 position)
        {
            Rect soulArea = e_soulNodeRtf.rect;
            float halfWidth = ballRtf.rect.width * Mathf.Abs(ballRtf.localScale.x) * 0.5f;
            float halfHeight = ballRtf.rect.height * Mathf.Abs(ballRtf.localScale.y) * 0.5f;
            float minX = soulArea.xMin + halfWidth;
            float maxX = soulArea.xMax - halfWidth;
            float minY = soulArea.yMin + halfHeight;
            float maxY = soulArea.yMax - halfHeight;
            Rect roleRect = GetRoleRectInSoulNode();

            position = Vector2.zero;
            if (minX > maxX || minY > maxY) return false;

            const int positionTryCount = 500;
            bool hasOverlapCandidate = false;
            float minOverlapArea = float.MaxValue;
            Vector2 minOverlapPosition = Vector2.zero;
            for (int i = 0; i < positionTryCount; i++)
            {
                var candidate = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));
                Rect candidateRect = GetBallRect(ballRtf, candidate, collisionScale);
                Rect visualRect = GetBallRect(ballRtf, candidate);
                if (visualRect.Overlaps(roleRect)) continue;

                bool isOverlap = false;
                for (int j = 0; j < occupiedRects.Count; j++)
                {
                    if (!candidateRect.Overlaps(occupiedRects[j])) continue;
                    isOverlap = true;
                    break;
                }

                if (isOverlap) continue;

                if (!TryGetTotalOverlapArea(visualRect, extraRects, out float overlapArea)) continue;
                if (overlapArea > 0)
                {
                    if (overlapArea >= minOverlapArea) continue;
                    hasOverlapCandidate = true;
                    minOverlapArea = overlapArea;
                    minOverlapPosition = candidate;
                    continue;
                }

                position = candidate;
                return true;
            }

            if (!hasOverlapCandidate) return false;
            position = minOverlapPosition;
            return true;
        }

        private bool TryGetTotalOverlapArea(Rect targetRect, List<Rect> extraRects, out float totalArea)
        {
            totalArea = 0;
            if (extraRects == null || extraRects.Count == 0) return true;

            for (int i = 0; i < extraRects.Count; i++)
            {
                Rect extraRect = extraRects[i];
                if (!targetRect.Overlaps(extraRect)) continue;

                float overlapWidth = Mathf.Min(targetRect.xMax, extraRect.xMax) - Mathf.Max(targetRect.xMin, extraRect.xMin);
                float overlapHeight = Mathf.Min(targetRect.yMax, extraRect.yMax) - Mathf.Max(targetRect.yMin, extraRect.yMin);
                float overlapArea = overlapWidth * overlapHeight;
                float minArea = Mathf.Min(targetRect.width * targetRect.height, extraRect.width * extraRect.height);
                if (overlapArea / minArea > maxCrossBallOverlapRatio) return false;
                totalArea += overlapArea;
            }

            return true;
        }

        private Rect GetBallRect(RectTransform ballRtf, Vector2 position, float scale = 1f)
        {
            float width = ballRtf.rect.width * Mathf.Abs(ballRtf.localScale.x) * scale;
            float height = ballRtf.rect.height * Mathf.Abs(ballRtf.localScale.y) * scale;
            return new Rect(position.x - width * 0.5f, position.y - height * 0.5f, width, height);
        }

        private PlayerAdvanceExpBallObj GetBallObj(PlayerAdvanceBallType typ)
        {
            if (typ == PlayerAdvanceBallType.Black)
            {
                var cacheObj = blackSoulObjs.Find(r => !r.InUsing);
                if (cacheObj != null) return cacheObj;

                // 黑色球
                var soulObj = Instantiate(BlackSoulTemplateObj, e_soulNodeRtf, false);
                soulObj.transform.localScale = Vector3.one;
                soulObj.transform.localPosition = Vector3.zero;
                soulObj.transform.SetAsFirstSibling();
                soulObj.SetBaseUI(this);
                soulObj.Init(HandleSoulObjUsed);
                //soulObj.InitEventListener();
                blackSoulObjs.Add(soulObj);
                return soulObj;
            }

            if (typ == PlayerAdvanceBallType.Red)
            {
                var cacheObj = redSoulObjs.Find(r => !r.InUsing);
                if (cacheObj != null) return cacheObj;

                // 红色球
                var soulObj = Instantiate(RedSoulTemplateObj, e_soulNodeRtf, false);
                soulObj.transform.localScale = Vector3.one;
                soulObj.transform.localPosition = Vector3.zero;
                soulObj.transform.SetAsLastSibling();
                soulObj.SetBaseUI(this);
                soulObj.Init(HandleSoulObjUsed);
                soulObj.InitEventListener();
                redSoulObjs.Add(soulObj);
                return soulObj;
            }

            return null;
        }

        private void HandleSoulObjUsed(PlayerAdvanceExpBallObj soulObj)
        {
            HideFinger();
            // soulObj.gameObject.SetActive(false);
            FlyExp(soulObj.Num, soulObj);
        }

        private Rect GetRoleRectInSoulNode()
        {
            var corners = new Vector3[4];
            e_roleNodeRtf.GetWorldCorners(corners);
            Vector3 bottomLeft = e_soulNodeRtf.InverseTransformPoint(corners[0]);
            Vector3 topRight = e_soulNodeRtf.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(bottomLeft.x, bottomLeft.y, topRight.x, topRight.y);
        }

        #endregion

        #region 随机手指显示

        private void CheckAndShowFinger()
        {
            var blackObjs = blackSoulObjs.FindAll(r => r.InUsing);
            var redObjs = redSoulObjs.FindAll(r => r.InUsing);

            List<PlayerAdvanceExpBallObj> ballObjs = new List<PlayerAdvanceExpBallObj>();
            if (blackObjs.Count >= black_soul_max_num)
            {
                ballObjs.AddRange(blackObjs);
            }

            if (redObjs.Count >= red_soul_max_num)
            {
                ballObjs.AddRange(redObjs);
            }

            if (ballObjs.Count == 0)
            {
                HideFinger();
                return;
            }

            if (e_fingerRtf.gameObject.activeSelf) return;

            int randomIndex = Random.Range(0, ballObjs.Count);
            var ballObj = ballObjs[randomIndex];
            ShowFinger(ballObj);
        }

        private void ShowFinger(UIObject obj)
        {
            //少于特定关卡不弹手指
            var guideFunction = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.playerAdvanceGuideFunction).Value;
            if (DataCenter.AdventureData.PassLevel < guideFunction)
            {
                return;
            }
            if (obj == null)
            {
                HideFinger();
                return;
            }

            e_fingerRtf.position = obj.transform.position;
            e_fingerRtf.gameObject.SetActive(true);
        }

        private void HideFinger()
        {
            e_fingerRtf.gameObject.SetActive(false);
        }

        #endregion



        protected override void OnInfoBtn()
        {
            // 打开挂机详情界面
            PlayerAdvanceController.Instance.OpenPlayerAdvanceHangUpInfoUI();
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        protected override void OnUseBtn()
        {
            int maxTime = dataHub.DailyCoreMaxTimes;
            int useTime = dataHub.DailyCoreTimes;
            int remainTime = maxTime - useTime;
            if (remainTime <= 0)
            {
                return;
            }

            int itemId = advanceCfg.ItemId;
            long ownNum = DataCenter.BagData.GetItemNum(itemId);
            if (ownNum < 1)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPlayerAdvanceTips7));
                return;
            }

            PlayerAdvanceController.Instance.SendPlayerAdvanceCore();
        }

        protected override void OnStageBtn()
        {
            PlayerAdvanceController.Instance.SendPlayerAdvanceLvUp();
        }

        public override void InitEventListener()
        {
            CommonResObj.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceSync, HandleRspPlayerAdvanceSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceUse, HandleRspPlayerAdvanceUse);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceCore, HandleRspPlayerAdvanceCore);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceLvUp, HandleRspPlayerAdvanceLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceConvert, HandleRspPlayerAdvanceConvert);
            DataEvent.GMContainer.AddListener<GmSkinEntity>(GMEventDataType.UseLocalSkin, UseLocalSkin);
        }

        public override void RemoveEventListener()
        {
            CommonResObj.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceSync, HandleRspPlayerAdvanceSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceUse, HandleRspPlayerAdvanceUse);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceCore, HandleRspPlayerAdvanceCore);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceLvUp, HandleRspPlayerAdvanceLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceConvert, HandleRspPlayerAdvanceConvert);
            DataEvent.GMContainer.RemoveListener<GmSkinEntity>(GMEventDataType.UseLocalSkin, UseLocalSkin);

        }
        
        private void UseLocalSkin(GmSkinEntity data)
        {
            if (data.animation != "")
                CharacterSpine.SetAnimation(0, data.animation, true);
            if (data.skins.Length >= 6)
                CharacterSpine.ChangeSkin(data.skins);

        }


        private void HandleTimeTick()
        {
            RefreshBtnTime();
            checkShowFingerTime++;
            if (checkShowFingerTime == 5)
            {
                checkShowFingerTime = 0;
                CheckAndShowFinger();
            }

            checkSoulTimeInterval++;
            if (checkSoulTimeInterval == 1)
            {
                checkSoulTimeInterval = 0;
                CheckAndAddSoulNum();
            }
        }

        private void HandleRspPlayerAdvanceSync(IMessage message)
        {
            //var data = message as RspPlayerAdvanceSync;
            //SetData(data.Data);
            RefreshPanel();
        }

        private void HandleRspPlayerAdvanceUse(IMessage message)
        {
            var data = message as RspPlayerAdvanceUse;
            if (data.Status != 0) return;
            int typ = data.Typ;
            long num = data.Num;
 
            var blackShowObjs = blackSoulObjs.FindAll(r => r.InUsing);
            var redShowObjs = redSoulObjs.FindAll(r => r.InUsing);
            for (int i = 0; i < blackShowObjs.Count; i++)
            {
                var obj = blackShowObjs[i];
                obj.OnReceiveUseMsg(typ);
            }

            for (int i = 0; i < redShowObjs.Count; i++)
            {
                var obj = redShowObjs[i];
                obj.OnReceiveUseMsg(typ);
            }

            lastRedSoulNum = dataHub.RedSoul;
            lastBlackSoulNum = dataHub.BlackSoul;
        }

        private void HandleRspPlayerAdvanceCore(IMessage message)
        {
            var data = message as RspPlayerAdvanceCore;
            if (data.Status != 0) return;

            RefreshBottomBtn();
            CheckAndAddSoulNum();
        }

        private void HandleRspPlayerAdvanceLvUp(IMessage message)
        {
            var data = message as RspPlayerAdvanceLvUp;
            if (data.Status != 0) return;
            RefreshPanel();
            if (ConfigCenter.PlayerAdvanceCfgColl.GetDataById(data.Data.AdvanceId).Class == 1)
            {
                PlayerAdvanceController.Instance.OpenStageSuccessUI(false, ()=>
                {
                    CheckAndShowAddExpUI();
                });
            }
            else
            {
                PlayerAdvanceController.Instance.OpenStageSuccessUI(true);
            }
        }

        private void HandleRspPlayerAdvanceConvert(IMessage message)
        {
            var data = message as RspPlayerAdvanceConvert;
            if (data.Status != 0) return;

            FlyExp(data.AddExp);
        }

        private void Update()
        {
            Vector2 screenPos;
            bool pressed = false;
            bool down = false;
            bool up = false;

            // 优先判断触摸
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                screenPos = touch.position;
                pressed = touch.phase is TouchPhase.Began or TouchPhase.Moved or TouchPhase.Stationary;
                down = touch.phase == TouchPhase.Began;
                up = touch.phase is TouchPhase.Ended or TouchPhase.Canceled;
            }
            else
            {
                // 编辑器鼠标模拟触摸
                screenPos = Input.mousePosition;
                pressed = Input.GetMouseButton(0);
                down = Input.GetMouseButtonDown(0);
                up = Input.GetMouseButtonUp(0);
            }

            if (down)
            {
                dragEffect.gameObject.SetActive(false);
                isDragging = true;
                // UpdateDragPos(screenPos);
            }
            if (pressed && isDragging)
            {
                UpdateDragPos(screenPos);
                dragEffect.gameObject.SetActive(true);
            }
            if (up)
            {
                isDragging = false;
                dragEffect.gameObject.SetActive(false);
            }
        }
        private void UpdateDragPos(Vector2 screenPos)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                dragEffect.transform.parent as RectTransform,
                screenPos,
                ManagerCenter.UiMgr.uiCamera,
                out var localPos);
            dragEffect.anchoredPosition = localPos;
        }
    }
}

#endif  // [disabled]
