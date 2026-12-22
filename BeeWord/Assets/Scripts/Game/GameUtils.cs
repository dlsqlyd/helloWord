#if false  // [disabled] Config/Proto/Data 已删除，模板工具类整体注解
using UnityEngine;
using DG.Tweening;
using Qd.Proto;
using Slot.Config;
using SP.Framework;
using SP.Base;
using System.Collections.Generic;
using UnityEngine.UI;
using Slot.Data;
using System;
using TMPro;
using Spine.Unity;
using BGame.Battle;
using Google.Protobuf.Collections;
using E7.NotchSolution;
using System.Diagnostics;

namespace Slot.Game
{
    public static class GameUtils
    {
        private static Dictionary<TextMeshProUGUI, Color> textColorDic = new Dictionary<TextMeshProUGUI, Color>();
        private static List<string> numStr = new List<string>() { "", "K", "M", "B", "T", "aa", "bb" };


        /// <summary>
        /// 格式化数字显示
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static string Num2Str(long num)
        {
            int index = 0;
            long temp = num;
            while (temp > 10000 && index < 6)
            {
                temp = temp / 1000;
                index++;
            }

            return temp + numStr[index];
        }

        /// <summary>
        /// 展示服务器发放奖励接口
        /// </summary>
        public static void ShowServerRewards(Rewards rewards, Action closeCallback = null, bool isSyncBag = false, bool showIvasionRewards = false, string strTitle = null)
        {
            if (IsNull(rewards))
            {
                closeCallback?.Invoke();
                return;
            }
            var list = DataUtils.ServerRewardsConvertReward(rewards);
            if (isSyncBag)
            {
                DataUtils.AddReward(rewards);
            }

            if (list.Count == 1)
            {
                //如果只有单纯的经验不弹奖励窗口
                if (list[0].Id == ItemConst.PlayerAdvanceExp)
                    return;
                ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(list[0].Id);
                //贝壳在自己的页面处理
                if (itemCfg?.ShowType == 8)
                {
                    SeashellController.Instance.OpenSeashellReward(itemCfg.Id);
                    return;
                }
            }
            CommonPopUIController.Instance.OpenRewards(list, closeCallback, strTitle);
        }

        public static void ShowRewards(List<RewardData> rewardsData, Action closeCallback = null)
        {
            CommonPopUIController.Instance.OpenRewards(rewardsData, closeCallback);
        }

        /// <summary>
        /// 检查一组奖励能否领取
        /// </summary>
        public static bool CanGetReward(List<RewardData> rewards, bool showTips = true)
        {
            return true;
        }

        /// <summary>
        /// 检查单项奖励能否领取
        /// </summary>
        public static bool CanGetReward(RewardData reward, int rewardNum = 0, bool showTips = true)
        {
            return true;
        }

        public static long GetShopConsumeOwnCount(int shopBuyType)
        {
            var buyType = (ShopPaymentMode)shopBuyType;
            switch (buyType)
            {
                case ShopPaymentMode.Gold:
                    return DataCenter.BagData.GetItemNum(ItemConst.GoldId);
                case ShopPaymentMode.Diamond:
                    return DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
                case ShopPaymentMode.RelicBadge:
                    return DataCenter.BagData.GetItemNum(ItemConst.Experiment);
                case ShopPaymentMode.DungeonItem:
                    return DataCenter.BagData.GetItemNum(ItemConst.ForgeUpTimeItemId);
                case ShopPaymentMode.GuildContribId:
                    return DataCenter.BagData.GetItemNum(ItemConst.GuildContribId);
                case ShopPaymentMode.ArenaCoin:
                    return DataCenter.BagData.GetItemNum(ItemConst.ArenaCoin);
                default:
                    return 0;
            }
        }

        /// <summary>
        /// 展示飘字提示
        /// </summary>
        public static void ShowToast(string value)
        {
            ManagerCenter.UiMgr.ShowToast(value);
        }

        /// <summary>
        /// 展示后端提示码信息
        /// </summary>
        public static void ShowServerCode(RspGameMsg rspType, int status, Action cancleBack = null, Action okBack = null)
        {
            var cfg = GetServerCodeCfg(rspType, status);
            if (ReferenceEquals(null, cfg))
            {
                var param = new MessageBoxParam(string.Format("{0} error code {1}", rspType.ToString(), status));
                param.cancelAction = cancleBack;
                param.okAction = okBack;
                ManagerCenter.UiMgr.ShowMessageBox(param);
                RELog.LogWarning($"丢失ServerCode配置，{rspType} status {status} ");
            }
            else
            {
                string globalId = cfg.GlobalId;
                string str = ConfigCenter.GetGlobalString(globalId);
                if (string.IsNullOrEmpty(str))
                {
                    var param = new MessageBoxParam(string.Format("{0} error code {1}", rspType.ToString(), status));
                    param.cancelAction = cancleBack;
                    param.okAction = okBack;
                    ManagerCenter.UiMgr.ShowMessageBox(param);
                    RELog.LogWarning("丢失Global配置，id " + globalId);
                }
                else
                {
                    // int type = cfg.ShowType;
                    // if (type == (int)ServerCodeType.Toast)
                    // {
                    ManagerCenter.UiMgr.ShowToast(str);
                    cancleBack?.Invoke();
                    // }
                    // else
                    // {
                    //     var param = new MessageBoxParam(str);
                    //     ManagerCenter.UiMgr.ShowMessageBox(param);
                    // }
                }
            }
        }

        /// <summary>
        /// 获取后端提示码配置
        /// </summary>
        /// <returns></returns>
        public static ServerCodeCfg GetServerCodeCfg(RspGameMsg rspType, int status)
        {
            int id = (int)rspType - 1;
            byte group = (byte)(id / 100000);
            byte cmd = (byte)(id % 100000 / 10);
            int serverCodeId = group * 100000 + cmd * 1000 + status;
            var cfg = ConfigCenter.ServerCodeCfgColl.GetDataById(serverCodeId);
            return cfg;
        }

        /// <summary>
        /// System.Object判空
        /// </summary>
        public static bool IsNull(System.Object obj)
        {
            if (obj == null)
                return true;
            return ReferenceEquals(null, obj);
        }

        /// <summary>
        /// UnityEngine.Object判空
        /// </summary>
        public static bool IsNull(UnityEngine.Object obj)
        {
            if (obj == null)
                return true;
            return ReferenceEquals(null, obj);
        }

        /// <summary>
        /// 设置gameObject layer
        /// </summary>
        public static void SetGameObjectLayer(GameObject gameObject, string layerName)
        {
            var layer = LayerMask.NameToLayer(layerName);
            gameObject.layer = layer;
            var trans = gameObject.GetComponentsInChildren<Transform>(true);
            foreach (var t in trans)
            {
                t.gameObject.layer = layer;
            }
        }

        /// <summary>
        /// 设置gameObject layer
        /// </summary>
        public static void SetGameObjectLayer(GameObject gameObject, int layer)
        {
            gameObject.layer = layer;
            var trans = gameObject.GetComponentsInChildren<Transform>(true);
            foreach (var t in trans)
            {
                t.gameObject.layer = layer;
            }
        }

        /// <summary>
        /// 单个置灰
        /// </summary>
        /// <param name="mg"></param>
        /// <param name="greyLv">灰度等级1-10，0无灰度效果</param>
        public static void SetGrey(MaskableGraphic mg, byte greyLv = 10)
        {
            bool isGrey = greyLv > 0;
            if (isGrey)
            {
                var greyColor = new Color32((byte)(11 - greyLv), 0, 255, 255);
                mg.color = greyColor;
            }
            else
            {
                mg.color = Color.white;
            }
        }

        /// <summary>
        /// 单个置灰
        /// </summary>
        public static void SetGrey(MaskableGraphic mg, bool isGrey)
        {
            byte greyLv = isGrey ? (byte)10 : (byte)0;
            SetGrey(mg, greyLv);
        }

        /// <summary>
        /// 单个置灰
        /// </summary>
        /// <param name="mg"></param>
        /// <param name="greyLv">灰度等级1-10，0无灰度效果</param>
        public static void SetGrey(Transform transform, bool isGrey)
        {
            if (isGrey)
                SetGreyRecursive(transform, (byte)10);
            else
                SetGreyRecursive(transform, (byte)0);
        }

        /// <summary>
        /// 节点下全部置灰
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="greyLv">灰度等级1-10，0无灰度效果</param>
        public static void SetGreyRecursive(Transform transform, byte greyLv = 10)
        {
            var imgs = transform.GetComponentsInChildren<Image>(true);
            foreach (var img in imgs)
            {
                SetGrey(img, greyLv);
            }

            var rawImgs = transform.GetComponentsInChildren<RawImage>(true);
            foreach (var rawImg in rawImgs)
            {
                SetGrey(rawImg, greyLv);
            }

            var circleImages = transform.GetComponentsInChildren<CircleImage>(true);
            foreach (var circleImage in circleImages)
            {
                SetGrey(circleImage, greyLv);
            }
        }

        public static void SetGreyRecursiveText(Transform transform, bool isGrey)
        {
            var texts = transform.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (var text in texts)
            {
                SetGreyText(text, isGrey);
            }
        }

        public static void SetGreyText(TextMeshProUGUI text, bool isGrey)
        {
            if (!textColorDic.TryGetValue(text, out var color))
            {
                color = text.color;
                textColorDic.Add(text, color);
            }

            if (isGrey)
            {
                ColorUtility.TryParseHtmlString("#bcbcbc", out var grey);
                text.color = grey;
            }
            else
            {
                text.color = color;
            }
        }

        public static void ClearGreyText()
        {
            textColorDic.Clear();
        }
        /// <summary>
        /// 获取品质color值
        /// </summary>
        /// <param name="quality"></param>
        /// <returns></returns>
        public static string GetQltColor(int quality)
        {
            if (quality == 0)
                quality = 1;
            string[] colorList = GameConst.QualityColors;
            return colorList[quality - 1];
        }

        public static void SetTmpTextQltColor(TextMeshProUGUI text, int quality)
        {
            if (quality == (int)EquipQulity.Origin)
            {
                text.enableVertexGradient = true;
                Color topcolor = new Color(254 / 255f, 178 / 255f, 190 / 255f, 1f);
                Color bottomcolor = new Color(202 / 255f, 253 / 255f, 191 / 255f);
                text.colorGradient = new TMPro.VertexGradient(topcolor, topcolor, bottomcolor, bottomcolor);
                text.color = new Color(1f, 1f, 1f);
            }
            else if (quality > (int)EquipQulity.Origin)
            {
                text.enableVertexGradient = true;

                Color topcolor = new Color(255 / 255f, 62 / 255f, 100 / 255f);
                Color bottomcolor = new Color(255 / 255f, 220 / 255f, 27 / 255f);
                text.colorGradient = new TMPro.VertexGradient(topcolor, topcolor, bottomcolor, bottomcolor);
                text.color = new Color(1f, 1f, 1f);
            }
            else
            {
                ColorUtility.TryParseHtmlString(GetQltColor(quality), out Color color);
                text.enableVertexGradient = false;
                Color tempcolor = color;
                text.color = tempcolor;
            }
        }

        /// <summary>
        /// 格式化时间
        /// </summary>
        /// <param name="seconds">秒</param>
        /// <returns></returns>
        public static string FormatTime(float seconds, bool isShowHours = true)
        {
            if (seconds <= 0)
            {
                if (!isShowHours)
                    return "00:00";
                return "00:" + "00:" + "00";
            }

            TimeSpan ts = new TimeSpan(0, 0, Convert.ToInt32(seconds));
            string str = string.Empty;
            if (ts.Days >= 1)
            {
                str = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTime1), ts.Days, ts.Hours, ts.Minutes);
            }
            else
            {
                if (!isShowHours)
                    str = string.Format("{0:00}:{1:00}", ts.Minutes, ts.Seconds);
                else
                    str = string.Format("{0:00}:{1:00}:{2:00}", ts.Hours, ts.Minutes, ts.Seconds);
            }

            return str;
        }

        public static string FormatSimpleTime(float seconds)
        {
            string result = string.Empty;
            double days = Math.Floor(seconds / (3600 * 24) + 0.0000001f);
            string str = "";
            if (days >= 1)
            {
                string model = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTimeDay);
                seconds = seconds - (float)days * (3600 * 24);
                str = str + String.Format(model, days);
            }

            double hours = Math.Floor(seconds / 3600 + 0.0000001f);
            if (hours >= 1)
            {
                string model = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTimeHour);
                seconds = seconds - (float)hours * 3600;
                str = str + String.Format(model, hours);
            }

            double min = Math.Floor(seconds / 60 + 0.0000001f);
            if (min >= 1)
            {
                string model = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTimeMin);
                seconds = seconds - (float)min * 60;
                str = str + String.Format(model, min);
            }

            if (seconds > 0)
            {
                string model = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTimeSec);
                str = str + String.Format(model, seconds);
            }

            return str;
        }


        /// <summary>
        /// 格式化时间按照整天、小时、分钟，返回string，例如 7天前,7小时前,8分钟前
        /// </summary>
        /// <param name="seconds">秒</param>
        /// <returns></returns>
        public static string FormatTimeNow(long seconds)
        {
            string result = string.Empty;
            double days = Math.Floor(seconds / (3600 * 24) + 0.0000001f);
            if (days >= 1)
            {
                string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips10);
                return String.Format(str, days);
            }

            double hours = Math.Floor(seconds / 3600 + 0.0000001f);
            if (hours >= 1)
            {
                string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips9);
                return String.Format(str, hours);
            }

            double min = Math.Floor(seconds / 60 + 0.0000001f);
            if (min >= 1)
            {
                string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips8);
                return String.Format(str, min);
            }
            else
            {
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips7);
            }
        }

        /// <summary>
        /// 查看玩家信息,本项目暂时不适用
        /// </summary>
        /// <param name="roleId"></param>
        public static void OpenPlayerInfo(int roleId, bool showPrivateChat = true)
        {
            RoleInfoController.Instance.OpenPlayerInfoUI(roleId);
        }

        /// <summary>
        /// 查看玩家名片
        /// </summary>
        /// <param name="roleId"></param>
        public static void OpenPlayerSimpleInfo(int roleId, PlayerInfoType playerInfoType = PlayerInfoType.Normal)
        {
            RoleInfoController.Instance.OpenPlayerSimpleInfoUI(roleId, playerInfoType);
        }

        public static long GetClientUTCTime()
        {
            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds);
        }

        /// <summary>
        /// 获取客户端UTC 0点的时间戳
        /// </summary>
        /// <returns></returns>
        public static long GetClientNowDayUTCTime()
        {
            var dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day);
            var ts = dateTime - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds);
        }

        public static long GetUTCTime(DateTime dateTime)
        {
            var ts = dateTime - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds);
        }

        public static void ClearAllChild(Transform transform)
        {
            if (transform == null)
            {
                return;
            }

            for (int i = 0; i < transform.childCount; i++)
            {
                UnityEngine.Object.Destroy(transform.GetChild(i).gameObject);
            }

            transform.DetachChildren();
        }

        public static string FormatItemConsume(int consumeId, long consumeNum)
        {
            var itemNum = DataCenter.BagData.GetItemNum(consumeId);
            if (consumeNum > itemNum)
            {
                string formName = "<color=" + GameConst.Red1Color + ">{0}</color>/{1}";
                //红色
                return string.Format(formName, GameUtils.Num2Str(itemNum), GameUtils.Num2Str(consumeNum));
            }
            else
            {
                string formName = "<color=" + GameConst.Green3Golor + ">{0}</color>/{1}";
                //绿色
                return string.Format(formName, GameUtils.Num2Str(itemNum), GameUtils.Num2Str(consumeNum));
            }
        }

        public static string FormatItemConsumeWithoutCur2(int consumeId, long consumeNum)
        {
            var itemNum = DataCenter.BagData.GetItemNum(consumeId);
            if (consumeNum > itemNum)
            {
                return string.Format("<color=" + GameConst.Red1Color + ">{0}</color>", GameUtils.Num2Str(consumeNum));
            }
            else
            {
                return string.Format("<color=" + GameConst.Green3Golor + ">{0}</color>", GameUtils.Num2Str(consumeNum));
            }
        }

        public static string FormatConsume(long num, long maxNum)
        {
            if (num >= maxNum)
            {
                return string.Format("<color=" + GameConst.Red1Color + ">{0}</color>", GameUtils.Num2Str(num));
            }
            else
            {
                return string.Format("<color=" + GameConst.Green3Golor + ">{0}</color>", GameUtils.Num2Str(num));
            }
        }

        public static int GetRewardQlt(RewardData reward)
        {
            if (reward.Type == RewardType.Item)
            {
                return ConfigCenter.ItemCfgColl.GetDataById(reward.Id).Qlt;
            }
            if (reward.Type == RewardType.Equip)
            {
                return GetRewardQlt(reward.Id, (int)reward.Type);
            }

            return 0;
        }


        public static bool CheckModuleIsOpen(int id, bool isShowTip = false)
        {
            return FunctionOpenController.Instance.IsUnlock(id, isShowTip);
        }

        public static bool CheckModuleIsOpen(FunctionType id, bool isShowTip = false)
        {
            return CheckModuleIsOpen((int)id, isShowTip);
        }

        /// <summary>
        /// 对原来的高度进行缩放转换
        /// </summary> 
        public static float GetAdaptHeight(float height)
        {
            float scale = Screen.width / 1080f;
            float y = height * Screen.height / 1920f / scale; //1920 设计分辨率
            y = Mathf.Clamp(y, height, y);
            return y;
        }

        /// <summary>
        /// 判断是否是全面屏手机 （宽高比大于2.0）
        /// </summary>
        /// <returns></returns>
        public static bool IsFullScreen()
        {
            float scale = Screen.height / (Screen.width * 1.0f);
            return scale > 2.0f;
        }

        public static bool IsSmallScreen()
        {
            float scale = Screen.height / (Screen.width * 1.0f);
            return scale < 1.8f;
        }

        public static float GetWechatCapsualOffsetHeight(float height)
        {
            int screenWidth = Screen.width;
            float screenHeight = Screen.height;
            float r = screenHeight / screenWidth;
            float offset = 0;
            if (r > 2.15f)
            {
                offset = 25;
            }
            return height + offset;
        }

        public static float GetSafeHeight()
        {
#if UNITY_WEBGL && WECHAT_MINI
            var newRect = NotchSolutionUtility.GetSafeArea();
            float offset = newRect.y * 2;
            if (GameUtils.IsSmallScreen())
                offset = 0;
            SP.Base.RELog.Log("===GetSafeHeight==" + offset);
            return offset;
#else
            float offset = 0;
            var rect = Screen.safeArea;
            if (rect.y <= 0)
            {
                offset = Screen.height - rect.height;
                if (offset <= 0 && GameUtils.IsFullScreen())
                    offset = 81;
            }
            else
                offset = rect.y;
            return offset;
#endif
        }

        // 获取全面屏底部大R角的安全区域宽度
        public static float GetSafeBottomInset()
        {
            Rect safeArea = Screen.safeArea;
            //float leftInset = safeArea.xMin;               // 左侧边距（像素）
            //float rightInset = Screen.width - safeArea.xMax; // 右侧边距（像素）
            float bottomInset = Screen.height - safeArea.yMax; // ⭐️ 底部边距（像素）
            //float topInset = safeArea.yMin;                // 顶部边距（主要是刘海/挖孔区域）
            return bottomInset;
        }


        /// <summary>
        /// 设置图片多语言
        /// </summary>
        /// <param name="baseUI"></param>
        /// <param name="node"></param>
        /// <param name="imageName"></param>
        /// <returns></returns>
        public static void SetLanImage(BaseUI baseUI, Image node, string imageName, Action<Image> callback = null)
        {
            string languageName = ManagerCenter.I18NMgr.CurLanguageName;
            string lanPath = GameConst.LanCNImagePath;
            switch (languageName)
            {
                case "en":
                    lanPath = GameConst.LanENImagePath;
                    break;
                case "zh":
                    lanPath = GameConst.LanZHImagePath;
                    break;
                case "ja":
                    lanPath = GameConst.LanJAImagePath;
                    break;
                case "ko":
                    lanPath = GameConst.LanKOImagePath;
                    break;
                case "th":
                    lanPath = GameConst.LanTHImagePath;
                    break;
                case "pt":
                    lanPath = GameConst.LanPTImagePath;
                    break;
                case "es":
                    lanPath = GameConst.LanESImagePath;
                    break;
                case "cn":
                    lanPath = GameConst.LanCNImagePath;
                    break;
                default:
                    lanPath = GameConst.LanENImagePath;
                    break;
            }
#if UNITY_WEBGL && Mr_MiNi
            lanPath = GameConst.LanCNImagePath;
#endif

            baseUI.SetImageSprite(node, lanPath, imageName, callback);
        }

        public static void SetLanSkillImage(BaseUI baseUI, Image node, string imageName, Action<Image> callback = null)
        {
            string languageName = ManagerCenter.I18NMgr.CurLanguageName;
            string lanPath = GameConst.LanENImagePath;
            switch (languageName)
            {
                case "en":
                    lanPath = GameConst.LanSkillENImagePath;
                    break;
                case "zh":
                    lanPath = GameConst.LanSkillZHImagePath;
                    break;
                case "ja":
                    lanPath = GameConst.LanSkillJAImagePath;
                    break;
                case "ko":
                    lanPath = GameConst.LanSkillKOImagePath;
                    break;
                case "th":
                    lanPath = GameConst.LanSkillTHImagePath;
                    break;
                case "pt":
                    lanPath = GameConst.LanSkillPTImagePath;
                    break;
                case "es":
                    lanPath = GameConst.LanSkillESImagePath;
                    break;
                case "cn":
                    lanPath = GameConst.LanSkillCNImagePath;
                    break;
                default:
                    lanPath = GameConst.LanENImagePath;
                    break;
            }
#if UNITY_WEBGL && Mr_MiNi
            lanPath = GameConst.LanSkillCNImagePath;
#endif

            baseUI.SetImageSprite(node, lanPath, imageName, callback);
        }

        //判断是否含有 textmeshpro支持的富文本标签
        public static bool IsRichText(string str)
        {
            IReadOnlyList<RichTextTagCfg> list = ConfigCenter.RichTextTagCfgColl.DataItems;
            foreach (var data in list)
            {
                if (str.Contains(data.Des))
                {
                    return true;
                }
            }

            return false;
        }

        public static void SetSpineAnimation(GameObject obj, int trackIndex, string animName, bool loop, bool reset = false)
        {
            if (IsNull(obj)) return;
            SkeletonGraphic sg = obj.GetComponent<SkeletonGraphic>();
            SetSpineAnimation(sg, trackIndex, animName, loop, reset);
        }

        public static void SetSpineAnimation(SkeletonGraphic skeletonGraphic, int trackIndex, string animName, bool loop, bool reset = false)
        {
            if (IsNull(skeletonGraphic) || skeletonGraphic.AnimationState == null) return;
            var state = skeletonGraphic.AnimationState;
            if (reset)
            {
                var skeleton = skeletonGraphic.Skeleton;
                state.ClearTracks();
                skeleton.SetToSetupPose();
                //skeleton.UpdateWorldTransform();
            }

            state.SetAnimation(trackIndex, animName, loop);

            if (reset)
            {
                var current = state.GetCurrent(0);
                if (current != null) current.TrackTime = 0f;
                // 强制刷新渲染（如果需要立即生效）
                skeletonGraphic.Update(0f);
            }
        }

        public static void ChangeSpineSkin(SkeletonGraphic skeletonGraphic, string[] skinNames)
        {
            string[] skinDatas = new string[skinNames.Length + 1];
            Array.Copy(skinNames, skinDatas, skinNames.Length);
            skeletonGraphic.SetSkins(skinDatas);
        }

        // 切换到指定皮肤名称
        public static void ChangeSpineSkin(SkeletonGraphic skeletonGraphic, string skinName)
        {
            var skeleton = skeletonGraphic.Skeleton;
            var newSkin = skeleton.Data.FindSkin(skinName);
            if (newSkin == null)
            {
                RELog.LogError("皮肤不存在: " + skinName);
                return;
            }

            // 设置皮肤
            skeleton.SetSkin(newSkin);

            // 将骨架重置到设置姿势，防止旧皮肤残留
            skeleton.SetSlotsToSetupPose();
            skeletonGraphic.Update(0);
        }

        /// <summary>
        /// 设置icon的品质图标
        /// </summary> 
        public static void SetIconQuality(BaseUI baseUI, Image iconBg, int qlt, bool square = false)
        {
            // baseUI.SetImageSprite(iconBg, GameConst.ImageCommonQualityPath, square ? $"common_quality_{qlt}" : $"equip_quality_{qlt}");
            baseUI.SetImageSprite(iconBg, GameConst.ImageCommonQualityPath, $"common_quality_{qlt}");
        }

        /// <summary>
        /// 设置技能的品质图标
        /// </summary> 
        public static void SetSkillQuality(BaseUI baseUI, Image iconBg, int qlt)
        {
            baseUI.SetImageSprite(iconBg, GameConst.ImageCommonQualityPath, $"skill_quality_{qlt}");
        }

        /// <summary>
        /// 设置随从品质背景
        /// </summary> 
        public static void SetPartnerQuality(BaseUI baseUI, Image iconBg, int qlt)
        {
            baseUI.SetImageSprite(iconBg, GameConst.ImagePartnerPath, $"follow_bg_down_{qlt}");
        }

        /// <summary>
        /// 设置随从底板品质
        /// </summary> 
        public static void SetPartnerBaseQuality(BaseUI baseUI, Image iconBg, int qlt)
        {
            baseUI.SetImageSprite(iconBg, GameConst.ImagePartnerPath, $"partner_base{qlt}");
        }

        public static string GetColorText1(string color, string txt)
        {
            return $"<color={color}>" + txt + "</color>";
        }

        /// <summary>
        /// 获取当前品质的颜色
        /// </summary> 
        public static string GetQualityColorTxt(string txt, int qlt)
        {
            if (qlt == 0)
                qlt = 1;
            var color = GameConst.QualityColors[qlt - 1];
            return $"<color={color}>{txt}</color>";
        }

        public static string GetQualityName(int quality, bool applyColor = false)
        {
            var name = ConfigCenter.GetGlobalString($"ConfQuality{quality}");
            return applyColor ? GetQualityColorTxt(name, quality) : name;
        }

        /// <summary>
        /// 带品质和品阶的装备名
        /// </summary>
        public static string GetHeroEquipDisplayName(EquipCfg cfg)
        {
            string name = GetRewardName(cfg.Id, (int)RewardType.Equip);
            string quality = GetQualityName(DataUtils.GetHeroEquipColor(cfg));
            int stage = cfg.Qlt % 10;
            if (stage > 0)
                quality = $"{quality}+{stage}";
            string format = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip7);
            return string.IsNullOrEmpty(format) ? name : string.Format(format, quality, name);
        }

        /// <summary>
        /// 装备推荐职业名
        /// </summary>
        public static string GetHeroEquipProfessionName(int profession)
        {
            switch ((PROFESSION_TYPE)profession)
            {
                case PROFESSION_TYPE.Warrior: return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHeroClass1);
                case PROFESSION_TYPE.Mage: return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHeroClass2);
                case PROFESSION_TYPE.Shooter: return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHeroClass3);
                case PROFESSION_TYPE.Summon: return "TODO " + "召唤";
                case PROFESSION_TYPE.Control: return "TODO " + "控制";
                default: return "TODO " + $"职业 {profession}";
            }
        }

        public static string GetRewardName(int rewardId, int rewardType)
        {
            return GetRewardNameAndDesc(rewardId, rewardType, out string desc);
        }

        public static string GetRewardNameAndDesc(int rewardId, int rewardType, out string desc)
        {
            string name = string.Empty;
            desc = string.Empty;
            switch ((RewardType)rewardType)
            {
                case RewardType.Item:
                    var itemLanguageCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(rewardId);
                    name = itemLanguageCfg.Name;
                    desc = itemLanguageCfg.Explain;
                    break;
                case RewardType.Equip:
                    name = ConfigCenter.EquipLanguageCfgColl.GetDataById(rewardId).Name;
                    break;
            }
            return name;
        }

        public static int GetRewardQlt(int rewardId, int rewardType)
        {
            switch ((RewardType)rewardType)
            {
                case RewardType.Item:
                    var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(rewardId);
                    return itemCfg.Qlt;
                case RewardType.Equip:
                    return DataUtils.GetHeroEquipColor(ConfigCenter.EquipCfgColl.GetDataById(rewardId));
            }
            return 1;
        }

        //奖励转换
        public static List<RewardData> GetRewards(List<List<int>> rewards, List<int> rewardsUnlock, IDictionary<int, long> itemData)
        {
            if (rewards == null)
                return null;
            List<RewardData> rewardData = new List<RewardData>();
            for (int i = 0; i < rewards.Count; i++)
            {
                List<int> reward = rewards[i];
                int rewardUnlock = rewardsUnlock[i];
                itemData.TryGetValue(reward[0], out long itemNum);
                RewardData randomReward;
                if (reward[1] == 0)
                    randomReward = new RewardData(RewardType.Item, reward[0], itemNum, reward[1], rewardUnlock);
                else
                    randomReward = new RewardData(RewardType.Item, reward[0], itemNum, reward[1], 0);
                rewardData.Add(randomReward);
            }
            return rewardData;
        }

        public static List<RewardData> GetMonsterReward(List<List<int>> randomRewardL, List<Reward> anchorRewardL)
        {
            List<RewardData> rewardData = new List<RewardData>();
            if (randomRewardL != null)
            {
                foreach (var reward in randomRewardL)
                {
                    var randomReward = new RewardData(reward[0], reward[1], reward[2]);
                    randomReward.rate = reward[3] / 100f;
                    rewardData.Add(randomReward);
                }
            }

            if (anchorRewardL != null)
            {
                foreach (var reward in anchorRewardL)
                {
                    var randomReward = new RewardData(reward.Type, reward.Id, reward.Count);
                    randomReward.rate = 100;
                    rewardData.Add(randomReward);
                }
            }
            return rewardData;
        }

        // 根据主线关卡配置获取怪物预览和Boss怪物ID
        public static bool GetMainChapterLevelPreviewMonsterIds(int levelId, int previewCount, out List<int> previewMonsterIds, out List<int> bossMonsterIds)
        {
            previewMonsterIds = new List<int>(Mathf.Max(0, previewCount));
            bossMonsterIds = new List<int>();

            if (levelId <= 0 || previewCount <= 0)
                return false;

            MainChapterCfg chapterCfg = ConfigCenter.MainChapterCfgColl?.GetDataById(levelId);
            if (chapterCfg?.WaveType == null || chapterCfg.Monster == null || chapterCfg.WaveType.Count != chapterCfg.Monster.Count)
                return false;

            var eliteMonsterIds = new List<int>();
            var normalMonsterIds = new List<int>();
            for (int i = 0; i < chapterCfg.WaveType.Count; i++)
            {
                List<int> monsterIds = chapterCfg.Monster[i];
                if (monsterIds == null)
                    continue;

                switch ((MONSTER_TYPE)chapterCfg.WaveType[i])
                {
                    case MONSTER_TYPE.Boss:
                        AddDistinctAdventureMonsterIds(bossMonsterIds, monsterIds);
                        break;
                    case MONSTER_TYPE.Elite:
                        AddDistinctAdventureMonsterIds(eliteMonsterIds, monsterIds);
                        break;
                    case MONSTER_TYPE.Normal:
                        AddDistinctAdventureMonsterIds(normalMonsterIds, monsterIds);
                        break;
                }
            }

            if (bossMonsterIds.Count > 0)
            {
                AddAdventurePreviewMonsterIds(previewMonsterIds, bossMonsterIds, 1);
                AddAdventurePreviewMonsterIds(previewMonsterIds, eliteMonsterIds, Math.Min(2, previewCount - previewMonsterIds.Count));
            }
            else if (eliteMonsterIds.Count > 0)
            {
                AddAdventurePreviewMonsterIds(previewMonsterIds, eliteMonsterIds, 1);
            }

            AddAdventurePreviewMonsterIds(previewMonsterIds, normalMonsterIds, previewCount - previewMonsterIds.Count);
            return true;
        }

        // 按配置顺序收集不重复的冒险怪物ID
        private static void AddDistinctAdventureMonsterIds(List<int> target, List<int> source)
        {
            for (int i = 0; i < source.Count; i++)
            {
                int monsterId = source[i];
                if (!target.Contains(monsterId))
                    target.Add(monsterId);
            }
        }

        // 按配置顺序补充指定数量的冒险预览怪物ID
        private static void AddAdventurePreviewMonsterIds(List<int> target, List<int> source, int count)
        {
            for (int i = 0; i < source.Count && count > 0; i++)
            {
                target.Add(source[i]);
                count--;
            }
        }

        public static bool CheckCanUseSkill(int skillId)
        {
            SkillData skillData = SkillUtils.GetMainSkillData(BattleDataManager.Instance.GetWorld().HeroEntity, skillId);
            var skillComp = BattleDataManager.Instance.GetWorld().HeroEntity.SkillComponent;
            float skillCd = skillData.SkillUseCD - skillComp.World.CurTime;
            var commonCd = skillComp.PublicCD - skillComp.World.CurTime;
            if (skillCd > 0 || commonCd > 0)
            {
                // ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBattle2));
                return false;
            }
            return true;
        }


        public static string GetGemTypeName(GemType gemType)
        {
            // if (gemType == GemType.Sun)
            //     return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem3);
            // else if (gemType == GemType.Moon)
            //     return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem4);
            // else
            //     return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem5);
            return "";
        }

        public static string GetReputationNameWithLevel(int level)
        {
            return ConfigCenter.GetGlobalString($"ConfReputationLevel" + level);
        }

        public static void RefreshCellCenterPos(REScrollRectCommon scroll, BaseCell baseCell, int cellCount)
        {
            float cellWidth = baseCell.Width + scroll.spacing;
            float viewportWidth = scroll.GetComponent<ScrollRect>().viewport.sizeDelta.x + scroll.spacing;
            int maxNum = (int)(viewportWidth / cellWidth);
            if (cellCount > maxNum)
                return;

            float posXOffest = (viewportWidth - maxNum * cellWidth) / 2;
            float posX = 0;
            if ((cellCount % 2 == 0 && maxNum % 2 == 0) || (cellCount % 2 == 1 && maxNum % 2 == 1))
                posX = (maxNum - cellCount) / 2 * cellWidth + baseCell.dataIndex * cellWidth;
            else
                posX = cellWidth / 2 + (maxNum - cellCount) / 2 * cellWidth + baseCell.dataIndex * cellWidth;

            baseCell.GetComponent<RectTransform>().anchoredPosition = new Vector3(posXOffest + posX, 0, 0);
        }


        public static void TryStartBattle(FunctionType battleType, int battleId)
        {
            GameEvent.GeneralContainer.TriggerEvent(GeneralType.MapChange, FunctionType.Title, battleId);
        }

        public static float GetF2(long num)
        {
            float tmp = (float)((num * 100f) / 100.00f);
            return tmp;
        }

        public static float GetF2(float num)
        {
            float tmp = (float)((num * 100f) / 100.00f);
            return tmp;
        }

        /// <summary>
        /// 格式化属性显示
        /// </summary>
        /// <param name="type">显示类型</param>
        /// <param name="value">属性值</param>
        /// <returns></returns>
        public static string FormatAttrValue(int type, long value, bool plusSign = true)
        {
            if (type == (int)AttrValueType.Thousandths)
                return plusSign ? $"+{GetF2(value / 10f)}%" : $"{GetF2(value / 10f)}%";
            else
                return plusSign ? $"+{Num2Str(value)}" : Num2Str(value);
        }

        /// <summary>
        /// 按 AttributesSpecial 词条 ID 和原始数值生成本地化描述
        /// </summary>
        public static string FormatAttributeSpecial(int id, long value)
        {
            var special = ConfigCenter.AttributesSpecialCfgColl.GetDataById(id);
            if (special.SpecialType == 1)
            {
                // 基础属性词条由 Param1 指定名称和显示单位
                var attr = ConfigCenter.AttributesCfgColl.GetDataById(special.Param1);
                string name = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attr.Id).AttribName;
                return $"{name} {FormatAttrValue(attr.AttribType, value)}";
            }

            string format = ConfigCenter.AttributesSpecialLanguageCfgColl.GetDataById(id).Name;
            if (special.AttribType == (int)AttrValueType.Thousandths)
                return string.Format(format, value / 10m);
            return string.Format(format, Num2Str(value));
        }

        public static void SetRankNum(BaseUI baseUI, int rank, Image rankNumImg, TextMeshProUGUI rankNumTxt, GameObject rankNumBg = null, int showOutRankMark = 1000)
        {
            if (rank == 0)
            {
                if (rankNumImg != null)
                    rankNumImg.gameObject.SetActive(false);
                rankNumTxt.gameObject.SetActive(true);
                rankNumBg?.SetActive(true);
                // rankNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS100);
            }
            // else if (rank <= 3)
            // {
            //     rankNumImg.gameObject.SetActive(true);
            //     rankNumTxt.gameObject.SetActive(false);
            //     rankNumBg?.SetActive(false);
            //     string spriteName = rank == 1 ? "common_rank_1st" : rank == 2 ? "common_rank_2nd" : "common_rank_3rd";
            //     if (rankNumImg != null)
            //         baseUI.SetImageSprite(rankNumImg, GameConst.ImageCommonPath, spriteName);
            // }
            else
            {
                if (rankNumImg != null)
                    rankNumImg.gameObject.SetActive(false);
                rankNumTxt.gameObject.SetActive(true);
                rankNumBg?.SetActive(true);
                rankNumTxt.text = rank <= showOutRankMark ? rank.ToString() : $"{showOutRankMark}+";
            }
        }

        public static string[] GetSkinsByEquip(int[] equipCfgIds)
        {
            Dictionary<EquipParts, int> allParts = new Dictionary<EquipParts, int>();
            allParts.Add(EquipParts.Clothing, 1);
            allParts.Add(EquipParts.Gloves, 1);
            allParts.Add(EquipParts.Helmet, 1);
            allParts.Add(EquipParts.Weapon, 1);
            allParts.Add(EquipParts.Pants, 1);
            allParts.Add(EquipParts.Shoes, 1);
                
            List<string> skinNames = new List<string>();
            foreach (var equipId in equipCfgIds)
            {
               EquipmentFnCfg cfgdata = ConfigCenter.EquipmentFnCfgColl.GetDataById(equipId);
               if (cfgdata != null)
               {
                   string skinName = GameUtils.GetSkinByEquipData((int)cfgdata.Type, cfgdata);
                   if (skinName != "")
                       skinNames.Add(skinName);
               }
               else
               {
                   string skinName = GameUtils.GetSkinByEquipData((int)cfgdata.Type, cfgdata);
                   if (skinName != "")
                       skinNames.Add(skinName);
               }
               allParts.Remove((EquipParts)cfgdata.Type);
            }

            foreach (var part in allParts)
            {
                string skinName = GameUtils.GetSkinByEquipData((int)part.Key, null);
                if (skinName != "")
                    skinNames.Add(skinName);
            }
            return skinNames.ToArray();
        }
        
        public static string GetSkinByEquipData(int part, EquipmentFnCfg equip)
        {
            EquipParts partType = (EquipParts)part;
            string partName = "";
            switch (partType)
            {
                case EquipParts.Weapon: // 武器
                    partName = "weapon";
                    break;
                case EquipParts.Helmet: // 头盔
                    partName = "head";
                    break;
                case EquipParts.Clothing: // 衣服
                    partName = "torso";
                    break;
                case EquipParts.Gloves: // 护手
                    partName = "arm";
                    break;
                case EquipParts.Pants: // 裤子
                    partName = "waist";
                    break;
                case EquipParts.Shoes: // 鞋子
                    partName = "foot";
                    break;
                default:
                    return "";
                    break;
            }

            if (equip == null)
                return string.Format("{0}/eqt_default", partName);
            return string.Format("{0}/{1}", partName, equip.Spine);
        }

        public static string GetChapter(int chapterId)
        {
            int chapter = chapterId / 100;
            int level = chapterId % 100;
            return $"{chapter}-{level}";
        }

        public static string FormatItemConsumeWithoutCur(int consumeId, long consumeNum)
        {
            var itemNum = DataCenter.BagData.GetItemNum(consumeId);
            if (consumeNum > itemNum)
            {
                return string.Format("<color=#ff0000>{0}</color>", GameUtils.Num2Str(consumeNum));
            }
            else
            {
                return string.Format("<color=#61f150>{0}</color>", GameUtils.Num2Str(consumeNum));
            }
        }

        // 获取自己身上穿戴的时装
        public static int[] GetSelfDressSkinIdsArray()
        {
            //var equips = DataCenter.EquipData.GetSlotEquips();
            //var wears = DataCenter.FashionData.GetAllPartWear();
            //return GetDressSkinArray(equips, wears);
            return new int[] { };
        }

        // 获取自己身上穿戴的时装
        public static string[] GetSelfDressSkinNamesArray()
        {
            var skinIds = GetSelfDressSkinIdsArray();
            var skinNames = GetSkinsByEquip(skinIds);
            return skinNames;
        }

        // 获取时装数据
        public static int[] GetDressSkinArray(IDictionary<int, Equip> equips, IDictionary<int, int> wears)
        {
            Dictionary<int, int> dressDic = new Dictionary<int, int>();

            foreach (var equip in equips)
            {
                dressDic.Add(equip.Key, equip.Value.CfgId);
            }

            foreach (var item in wears)
            {
                if (item.Value <= 0)
                    continue;
                dressDic[item.Key] = item.Value;
            }

            List<int> dressList = new List<int>();
            dressList.AddRange(dressDic.Values);
            return dressList.ToArray();
        }

        public static void SetTitle(BaseUI baseUI, int title, TextMeshProUGUI titleTxt, bool useColor = true, bool showNoneTitleDefaultName = false, bool useTitle = false, bool useBracket = false)
        {
            titleTxt.text = GetTitleName(title, useColor, showNoneTitleDefaultName, useTitle, useBracket);
        }

        public static string GetTitleName(int title, bool useColor = true, bool showNoneTitleDefaultName = false, bool useTitle = false, bool useBracket = false)
        {
            var cfg = ConfigCenter.TitleMainLanguageCfgColl.GetDataById(title);
            if (cfg != null)
            {
                string titleName = cfg.Name;
                if (useBracket) titleName = $"<{titleName}> ";

                if (useColor)
                {
                    TitleMainCfg mainCfg = ConfigCenter.TitleMainCfgColl.GetDataById(title);
                    titleName = $"<color={GetQltColor(mainCfg.TitleQlt)}>{titleName}</color>";
                }

                if (useTitle) titleName = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText4, titleName);

                return titleName;
            }

            if (showNoneTitleDefaultName)
            {
                string noName = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText25);
                if (useTitle) noName = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText4, noName);
                return noName;
            }

            return string.Empty;
        }

        public static string GetTitleTime(long cd)
        {
            if (cd == 0)
            {
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle7);
            }

            if (cd < 0)
            {
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle13);
            }

            return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle10, FormatSimpleTime(cd));
        }

        public static void RemoveAllChildren(Transform parent)
        {
            if (IsNull(parent))
                return;
            Transform transform;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                transform = parent.GetChild(i);
                GameObject.Destroy(transform.gameObject);
            }
        }

        public static void DisableAllChildren(Transform parent)
        {
            Transform transform;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                transform = parent.GetChild(i);
                transform.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 获取带有精度的百分比
        /// </summary>
        /// <param name="r">比值 0-1</param>
        /// <param name="digits">保留位数， 默认是1位</param>
        /// <param name="ignoreAccuracy">是否忽略精度，如果忽略将使用四舍五入的方式</param>
        /// <returns></returns>
        public static string GetPercentStr(float r, int digits = 1, bool ignoreAccuracy = false)
        {
            if (r <= 0) return "0%";

            if (digits == 1)
            {
                if (ignoreAccuracy) return string.Format("{0:P1}", r);

                float p = (int)(r * 1000) / 1000f;
                if (p <= 0)
                {
                    if (r > 0)
                        return "0.1%";
                    return "0%";
                }

                return string.Format("{0:P1}", p);
            }

            if (digits == 2)
            {
                if (ignoreAccuracy) return string.Format("{0:P2}", r);

                float p = (int)(r * 10000) / 10000f;
                if (p <= 0)
                {
                    if (r > 0)
                        return "0.01%";
                    return "0%";
                }

                return string.Format("{0:P2}", p);
            }

            return string.Format("{0:P}", r);
        }


        // 设置战斗场景节点适配
        public static void SetBattleObjectAdapt(Transform tran)
        {
            if (!tran) return;
            //
            // float posX = tran.localPosition.x;
            // float posY = tran.localPosition.y;
            // float posZ = tran.localPosition.z;
            //
            // int screenWidth = Screen.width;
            // float screenHeight = Screen.height;
            // float r = screenHeight / screenWidth;
            // if (r > 2.15f)
            // {
            //     posY -= 2.5f;
            //     tran.localPosition = new Vector3(posX, posY, posZ);
            // }
        }

        public static string FormatString(string content, object arg1)
        {
            if (string.IsNullOrEmpty(content)) return string.Empty;
            if (IsNull(arg1)) return content;
            return string.Format(content, arg1);
        }

        public static string FormatString(string content, object arg1, object arg2)
        {
            if (string.IsNullOrEmpty(content)) return string.Empty;
            bool arg1Null = IsNull(arg1);
            bool arg2Null = IsNull(arg2);
            if (arg1Null && arg2Null) return content;
            if (!arg1Null && arg2Null) return string.Format(content, arg1, string.Empty);
            if (arg1Null && !arg2Null) return string.Format(content, string.Empty, arg2);
            return string.Format(content, arg1, arg2);
        }

        public static void ShowSpineAndDestroyChild(Transform spineParent, string path)
        {
            ClearAllChild(spineParent);
            ManagerCenter.ResMgr.InstantiateAsync(path, (spineGo) =>
            {
                if (IsNull(spineGo))
                    return;
                ClearAllChild(spineParent.transform);
                spineGo.transform.SetParent(spineParent.GetComponent<RectTransform>(), false);
                spineGo.transform.localPosition = Vector3.zero;
                spineGo.transform.localScale = Vector3.one;
                var aniComponent = spineGo.GetComponentInChildren<Spine.Unity.SkeletonGraphic>();
                if (!IsNull(aniComponent))
                    SetAnimation(aniComponent, "idle", true);
            });
        }


        public static void SetAnimation(SkeletonGraphic go, string animation, bool loop)
        {
            if (GameUtils.IsNull(go))
                return;
            if (go.SkeletonData.FindAnimation(animation) != null)
            {
                go.AnimationState.SetAnimation(0, animation, loop);
            }
            else
            {
                RELog.LogError($"animation cannot find {animation}");
            }
        }

        public static void AddAttrs(Dictionary<int, long> originAttrs, Dictionary<int, long> extraAttrs)
        {
            if (originAttrs == null || extraAttrs == null) return;

            foreach (var attr in extraAttrs)
            {
                int attrId = attr.Key;
                long attrValue = attr.Value;

                if (originAttrs.ContainsKey(attrId))
                {
                    long oldVal = originAttrs[attrId];
                    oldVal += attrValue;
                    originAttrs[attrId] = oldVal;
                }
                else
                {
                    originAttrs.Add(attrId, attrValue);
                }
            }
        }

        public static void ReduceAttrs(Dictionary<int, long> originAttrs, Dictionary<int, long> extraAttrs)
        {
            if (originAttrs == null || extraAttrs == null) return;

            foreach (var attr in extraAttrs)
            {
                int attrId = attr.Key;
                long attrValue = attr.Value;

                if (originAttrs.ContainsKey(attrId))
                {
                    long oldVal = originAttrs[attrId];
                    oldVal -= attrValue;
                    if (oldVal < 0) oldVal = 0;
                    originAttrs[attrId] = oldVal;
                }
            }
        }

        public static void ShowActivityEndTipUI(Action callback = null, bool showTip = true)
        {
            if (!showTip)
            {
                callback?.Invoke();
                return;
            }

            if (ManagerCenter.UiMgr.messageBoxUI.canvas.enabled)
            {
                callback?.Invoke();
                return;
            }

            string strContent = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityEnd);
            var boxParam = new MessageBoxParam(strContent, MessageBoxType.OkOnly, callback);
            ManagerCenter.UiMgr.ShowMessageBox(boxParam);
        }

        public static string GetRewardDesc(Reward reward)
        {
            if (reward == null) return string.Empty;

            GetRewardNameAndDesc(reward.Id, reward.Type, out string desc);
            return desc;
        }

        public static float GetAnimationClipLength(Animator animator, string clipName)
        {
            float length = 0;
            if (animator == null)
                return 0;
            if (animator.runtimeAnimatorController == null)
                return length;
            var clips = animator.runtimeAnimatorController.animationClips;
            foreach (var clip in clips)
            {
                if (clip.name.Equals(clipName))
                {
                    length = clip.length;
                    break;
                }
            }
            return length;
        }


        public static void SetHeadIcon(BaseUI baseUI, Image headImg, int avatarId)
        {
            var headCfg = ConfigCenter.HeadIconCfgColl.GetDataById(avatarId);
            if (headCfg == null) headCfg = ConfigCenter.HeadIconCfgColl.GetDataById(1);
            baseUI.SetImageSprite(headImg, GameConst.IconHeadPath, "head_1");
        }

        public static void SetHeadIcon(BaseUI baseUI, Image headImg, string headIcon)
        {
            baseUI.SetImageSprite(headImg, GameConst.IconHeadPath, "head_1");
        }

        public static void SetHeadIcon(BaseUI baseUI, CircleImage headImg, string headIcon)
        {
            baseUI.SetCircleImageSprite(headImg, GameConst.IconHeadPath, "head_r_1");
        }

        public static void SetHeadIcon(BaseUI baseUI, CircleImage headImg, int avatarId)
        {
            var headCfg = ConfigCenter.HeadIconCfgColl.GetDataById(avatarId);
            if (headCfg == null) headCfg = ConfigCenter.HeadIconCfgColl.GetDataById(1);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconHeadPath, "head_r_1");
        }

        public static int GetSkillGroupId(BattleSkillInfo skillInfo)
        {
            SkillGrowCfg skillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(skillInfo.Id);
            // if (skillInfo.Star == 1)
            //     return skillGrowCfg.Skill1;
            // else if (skillInfo.Star == 2)
            //     return skillGrowCfg.Skill2;
            // else if (skillInfo.Star == 3)
            //     return skillGrowCfg.Skill3;
            return skillGrowCfg.Skill1;
        }

        public static ArenaScoreCfg SetRank(BaseUI baseUI, long score, Image rankImg, TextMeshProUGUI rankTxt)
        {
            var scoreCfg = ConfigCenter.ArenaScoreCfgColl.GetData((ArenaScoreCfg cfg) => { return (cfg.Score[0] <= score && cfg.Score[1] >= score); });
            if (scoreCfg == null)
                scoreCfg = ConfigCenter.ArenaScoreCfgColl.DataItems[ConfigCenter.ArenaScoreCfgColl.Count - 1];
            baseUI.SetImageSprite(rankImg, GameConst.ImageCommonPath, scoreCfg.RankIcon);
            rankTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(scoreCfg.Id).ArenaLv;
            return scoreCfg;
        }

        public static void SetRankNum(BaseUI baseUI, int index, Image rankNumImg, TextMeshProUGUI rankNumTxt, GameObject rankNumBg = null)
        {
            if (index == 0)
            {
                if (rankNumImg != null)
                    rankNumImg.gameObject.SetActive(false);
                rankNumTxt.gameObject.SetActive(true);
                rankNumBg?.SetActive(true);
                // rankNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfNoRank);
            }
            // else if (index <= 3)
            // {
            //     rankNumImg.gameObject.SetActive(true);
            //     rankNumTxt.gameObject.SetActive(false);
            //     rankNumBg?.SetActive(false);
            //     string spriteName = index == 1 ? "arena_1st" : index == 2 ? "arena_2nd" : "arena_3rd";
            //     // baseUI.SetImageSprite(rankNumImg, GameConst.ImageArenaPath, spriteName);
            // }
            else
            {
                if (rankNumImg != null)
                    rankNumImg.gameObject.SetActive(false);
                rankNumTxt.gameObject.SetActive(true);
                rankNumBg?.SetActive(true);
                rankNumTxt.text = index.ToString();
            }
        }

        public static void SetPlayerInfo(BaseUI baseUI, Qd.Proto.RoleDigest roleInfo, CircleImage headImg, TextMeshProUGUI nameTxt, TextMeshProUGUI levelTxt)
        {
            HeadIconCfg cfg = ConfigCenter.HeadIconCfgColl.GetDataById(roleInfo.Avatar);
            if (cfg == null)
            {
                RELog.LogWarning($"头像配置表为空===>>>>>>  roleInfo.Avatar:  {roleInfo.Avatar}");
            }
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, cfg?.HeadIcon);
            nameTxt.text = roleInfo.Name;
            if (levelTxt != null)
                levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, roleInfo.LeaderLv);
        }

        public static void SetSelfInfo(BaseUI baseUI, CircleImage headImg, TextMeshProUGUI nameTxt, TextMeshProUGUI levelTxt)
        {
            var data = DataCenter.RoleData.CurRole;
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(data.Logo).HeadIcon);
            nameTxt.text = data.Name;
            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv);
        }

        public static void SetSelfHead(BaseUI baseUI, CircleImage headImg)
        {
            var cfg = ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, cfg.HeadIcon);
        }

        public static ArenaScoreCfg GetArenaScoreCfg(long score)
        {
            var scoreCfg = ConfigCenter.ArenaScoreCfgColl.GetData((ArenaScoreCfg cfg) => { return (cfg.Score[0] <= score && cfg.Score[1] >= score); });
            if (scoreCfg == null)
                scoreCfg = ConfigCenter.ArenaScoreCfgColl.DataItems[ConfigCenter.ArenaScoreCfgColl.Count - 1];
            return scoreCfg;
        }

        public static string GetSkillFactionName(SkillFactionType curFactionType)
        {
            if (curFactionType == SkillFactionType.Greed)
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText7);
            else if (curFactionType == SkillFactionType.Rage)
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText8);
            else if (curFactionType == SkillFactionType.Arrogance)
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText9);
            else if (curFactionType == SkillFactionType.Jealousy)
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText10);
            else if (curFactionType == SkillFactionType.BingeEating)
                return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText11);
            return "";
        }

        // 加载英雄spine
        public static void LoadHeroSpine(BaseUI baseUI, int heroId, RectTransform parentTf, GameObject roleSpineGo = null, int weaponId = -1)
        {
            var heroCfg = ConfigCenter.HeroCfgColl.GetDataById(heroId);
            if (heroCfg == null)
            {
                heroCfg = ConfigCenter.HeroCfgColl.GetDataById(1);
            }

            string model = heroCfg.Model;
            for (int i = 0; i < parentTf.childCount; i++)
            {
                var child = parentTf.GetChild(i);
                if (child.name == model) GameObject.Destroy(child.gameObject);
            }

            if (roleSpineGo != null)
            {
                baseUI.ReleaseGameObject(roleSpineGo);
                roleSpineGo = null;
            }


            string uipath = string.Format(GameConst.RoleUISpinesPath, model);
            baseUI.InstantiateGameObjectAsync(uipath, parentTf, (go) =>
            {
                if (go == null)
                {
                    return;
                }

                if (roleSpineGo != null)
                {
                    baseUI.ReleaseGameObject(roleSpineGo);
                    roleSpineGo = null;
                }

                roleSpineGo = go;
                roleSpineGo.transform.localScale = Vector3.one;
                roleSpineGo.name = model;

                if (weaponId <= 0) weaponId = DataCenter.WeaponData.GetWearWeaponId(heroId);
                SkeletonGraphic skeleton = go.GetComponentInChildren<SkeletonGraphic>();
                WearHeroSpineWeapon(skeleton, heroId, weaponId);
            });
        }

        // 给英雄穿戴武器
        public static void WearHeroSpineWeapon(SkeletonGraphic skeleton, int heroId, int weaponId)
        {
            if (skeleton == null) return;

            var cfg = ConfigCenter.WeaponCfgColl.GetDataById(weaponId);
            if (cfg == null)
            {
                cfg = ConfigCenter.WeaponCfgColl.GetData((w) => w.Hero == heroId && w.Quality == (int)EquipQulity.General);
            }

            ChangeSpineSkin(skeleton, cfg.WeaponSpine);
        }

        // 给英雄穿戴武器
        public static void WearHeroSpineWeapon(GameObject go, int heroId, int weaponId)
        {
            if (go == null) return;

            var skeleton = go.GetComponentInChildren<SkeletonGraphic>();
            if (skeleton == null) return;

            var cfg = ConfigCenter.WeaponCfgColl.GetDataById(weaponId);
            if (cfg == null)
            {
                cfg = ConfigCenter.WeaponCfgColl.GetData((w) => w.Hero == heroId && w.Quality == (int)EquipQulity.General);
            }

            ChangeSpineSkin(skeleton, cfg.WeaponSpine);
        }


        // 解析消息中的武器Id
        public static int ParseWeaponId(int heroId, CampDigestDetail campDigest)
        {
            campDigest.WeaponInfo.TryGetValue(heroId, out var weaponInfo);
            if (weaponInfo == null)
            {
                var cfg = ConfigCenter.WeaponCfgColl.GetData((w) => w.Hero == heroId && w.Quality == (int)EquipQulity.General);
                return cfg.Id;
            }

            int weaponId = weaponInfo.CurWeapon;
            return weaponId;
        }


        /// <summary>
        /// 获取字符长度
        /// </summary>
        public static int GetStrLength(string str)
        {
            var strByte = System.Text.Encoding.Default.GetBytes(str);
            return strByte.Length;
        }

        /// <summary>
        /// 计算字符限制
        /// </summary>
        /// <param name="str"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public static string CalStrLimit(string str, int limit)
        {
            var strByte = System.Text.Encoding.Default.GetBytes(str);
            if (strByte.Length > limit)
            {
                byte[] bytes = new byte[limit];
                Array.Copy(strByte, bytes, limit);
                var re = System.Text.Encoding.Default.GetString(bytes);
                return re;
            }

            return str;
        }

        public static string GetOnLineState(OnlineType onLine, long offlineTime, bool showColor = false)
        {
            if (onLine == OnlineType.Online) //在线
            {
                string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild36);
                if (showColor) str = $"<color={GameConst.Green1Golor}>{str}</color>";
                return str;
            }

            // 离线
            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            long seconds = Convert.ToInt64(ts.TotalSeconds) - offlineTime;
            return GameUtils.FormatTimeNow(seconds);
        }

        // 获取爬塔难度名称
        public static string GetTowerDifficultName(int difficult)
        {
            int qlt = difficult + 1;
            string name = ConfigCenter.GetGlobalString($"ConfTowerTips{qlt}");
            return $"<color={GetQltColor(qlt)}>{name}</color>";
        }

        #region  任务

        // 获取任务全程描述(包含进度值)
        public static string GetTaskFullDesc(TitleTaskEntity task)
        {
            if (task == null) return string.Empty;

            string strFullProgress = GetTaskProgressDes(task);
            var taskType = task.TaskType;
            int taskParam = task.TaskParam;

            var languageCfg = ConfigCenter.TitleMasterTaskLanguageCfgColl.GetDataById(task.Id);
            if (languageCfg == null)
            {
                RELog.LogError($"TitleMasterTaskLanguage多语言配置缺失 id = {task.Id}");
            }
            string desc = languageCfg.TaskName;
            if (taskType == TitleTaskType.PassChapterTask)
            {
                // 通过关卡
                int chapterId = taskParam;
                int level = chapterId % 100;
                int chapter = chapterId / 100;
                return $"{desc}{strFullProgress}";
            }

            if (taskParam > 0) // 有额外参数的任务，有额外参数通用描述处理
            {
                return $"{desc}{strFullProgress}";
            }

            return $"{desc}{strFullProgress}";
        }

        // 获取任务进度描述
        public static string GetTaskProgressDes(TitleTaskEntity task)
        {
            var num1 = task.GetTaskProgress();
            var num2 = task.GetFinishValue();
            //TODO 先全部统一成一个格式,需要颜色改变
            if (task.TaskType == TitleTaskType.PassChapterTask)
            {
                return num1 >= num2 ? $"({1}/{1})" : $"(<color={GameConst.Red1Color}>{0}</color>/{1})";
            }
            else
            {
                return num1 >= num2 ? $"({num2}/{num2})" : $"(<color={GameConst.Red1Color}>{num1}</color>/{num2})";
            }
        }

        #endregion


        #region 计时工具

        private static Dictionary<int, Stopwatch> warmupDic = new Dictionary<int, Stopwatch>();

        public static void StartWatchTime(int id, string str)
        {
            if (warmupDic.TryGetValue(id, out var watch))
            {
                watch.Stop();
                watch.Start();
            }
            else
            {
                watch = Stopwatch.StartNew();
                warmupDic.Add(id, watch);
            }

            RELog.LogWarning($"id = {id}  {str}计时开始:  {watch.ElapsedMilliseconds}ms");
        }

        public static void StopWatchTime(int id, string str)
        {
            if (warmupDic.TryGetValue(id, out var watch))
            {
                RELog.LogWarning($"id = {id}  {str}计时结束:  {watch.ElapsedMilliseconds}ms");
                watch.Stop();
                warmupDic.Remove(id);
            }
        }

        #endregion


        /// <summary>
        /// 设置章节图片
        /// </summary> 
        public static void SetChapterImage(SpriteRenderer spriteRender, BattleMode battleMode)
        {
            string path = null;
            switch (battleMode)
            {
                case BattleMode.BattleTest:
                    path = string.Format("bgs/level_battle/{0}.png", "bg_battle_map1");
                    break;
                case BattleMode.PVELineMain:
                case BattleMode.PilingBattle:
                    MainChapterCfg chapter = DataCenter.AdventureData.GetChapterConfigs(DataCenter.AdventureData.BattleChapter)[0];
                    path = string.Format("bgs/level_battle/{0}.png", chapter.Map);
                    break;
                case BattleMode.TowerBattle:
                    TowerFloorCfg towerFloor = DataCenter.TowerData.GetFirstFloorInCurDiff();
                    path = string.Format("bgs/level_battle/{0}.png", towerFloor.Map);
                    break;
                case BattleMode.ArenaSingle:
                    path = string.Format("bgs/level_battle/{0}.png", "bg_battle_arena");
                    break;
                case BattleMode.WorldBoss:
                    path = string.Format("bgs/level_battle/{0}.png", "bg_battle_worldboss");
                    break;
                case BattleMode.GuildBoss:
                    path = string.Format("bgs/level_battle/{0}.png", "bg_battle_guild");
                    break;
            }
            long handId0 = 0;
            handId0 = ManagerCenter.ResMgr.LoadAssetAsync<Sprite>(path, (sp) =>
            {
                ManagerCenter.ResMgr.CancelLoad(handId0);
                // var tempAsset = spriteRender.sprite;
                // ManagerCenter.ResMgr.Release(tempAsset);
                spriteRender.sprite = sp;
            });
            // long handId = 0;
            // handId = ManagerCenter.ResMgr.LoadAssetAsync<Sprite>($"{path}_{2}.png", (sp) =>
            // {
            //     // Debug.LogError("----  2 handId = " + handId);
            //     ManagerCenter.ResMgr.CancelLoad(handId);
            //     SpriteRenderer sp1 = distantViewTr[0].GetComponent<SpriteRenderer>();
            //     var tempAsset = sp1.sprite;
            //     ManagerCenter.ResMgr.Release(tempAsset);
            //     sp1.sprite = sp;
            //     SpriteRenderer sp2 = distantViewTr[1].GetComponent<SpriteRenderer>();
            //     var tempAsset2 = sp2.sprite;
            //     if (tempAsset != tempAsset2)
            //     {
            //         ManagerCenter.ResMgr.Release(tempAsset2);
            //     }
            //     sp2.sprite = sp;
            // });
            // Debug.LogError("----  111 handId = " + handId);
            // ManagerCenter.ResMgr.LoadAssetAsync<Sprite>($"{path}_{3}.png",(sp)=>
            // {
            //     SpriteRenderer sp1 = closeShotTr[0].GetComponent<SpriteRenderer>();
            //     sp1.sprite = sp;
            //     SpriteRenderer sp2 = closeShotTr[1].GetComponent<SpriteRenderer>();
            //     sp2.sprite = sp;
            // });
        }



        // 获取职业Icon路径
        public static string GetProfessionIconName(PROFESSION_TYPE profession)
        {
            switch (profession)
            {
                case PROFESSION_TYPE.Warrior:
                    return "WAR";
                case PROFESSION_TYPE.Mage:
                    return "MAG";
                case PROFESSION_TYPE.Shooter:
                    return "ARC";
                default:
                    return string.Empty;
            }
        }

        public static string GetHeroDetailBgName(int quality)
        {
            return $"equip_quality_{quality}";
        }
        
        public static string GetMatchQualityName(int quality)
        {
            return $"adventure_quality_{quality}";
        }

        // 获取冒险布阵底图名称
        public static string GetAdventureBottomName(int quality)
        {
            switch (quality)
            {
                case 1:
                    return "adventure_bottom_1";
                case 2:
                    return "adventure_bottom_2";
                case 3:
                    return "adventure_bottom_3";
                case 4:
                    return "adventure_bottom_4";
                case 5:
                    return "adventure_bottom_5";
                default:
                    return string.Empty;
            }
        }

        public static string GetSkillSlotTag(HeroMergeSkillSlot slot)
        {
            switch (slot)
            {
                case HeroMergeSkillSlot.NormalAttack:
                    return "adventure_skill_1";
                case HeroMergeSkillSlot.ActiveSkill:
                    return "adventure_skill_2";
                case HeroMergeSkillSlot.PassiveSkill1:
                    return "adventure_skill_3";
                case HeroMergeSkillSlot.PassiveSkill2:
                    return "adventure_skill_2";
                default:
                    return string.Empty;
            }
        }
    }
}

#endif  // [disabled]
