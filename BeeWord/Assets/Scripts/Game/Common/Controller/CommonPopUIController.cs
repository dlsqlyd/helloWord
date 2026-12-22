#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class CommonPopUIController : BaseController<CommonPopUIController>
    {
        [Preserve]
        public CommonPopUIController() { }
        public string EditUIPath => "prefabs/ui/common/common_edit_pop_ui.prefab";
        public string TipsUIPath => "prefabs/ui/common/common_tips_pop_ui.prefab";
        public string TipsMsgPath => "prefabs/ui/common/common_tips_msg_pop_ui.prefab";
        public string RewardsPath => "prefabs/ui/common/common_rewards_ui.prefab";
        public string InvasionRewardsPath => "prefabs/ui/invasion/invasion_rewards_ui.prefab";
        public string IconTipsPath => "prefabs/ui/common/common_icon_tips_ui.prefab";
        public const string OptionalUIPath = "prefabs/ui/common/common_optional_ui.prefab";
        public const string RewardPreviewUIPath = "prefabs/ui/common/common_rewardPreview_ui.prefab";
        public const string SellConfirmUIPath = "prefabs/ui/common/common_sellConfirm_ui.prefab";
        public const string CommonSecondTipsUIPath = "prefabs/ui/common/common_reward_tips_ui.prefab";
        private const string CommonDescribeTipsPath = "prefabs/ui/common/common_des_tips_ui.prefab";
        private const string GuildManageTipsPath = "prefabs/ui/common/guild_manage_tip_ui.prefab";
        private const string CommonSmallTipsUIPath = "prefabs/ui/common/common_small_tips_ui.prefab";
        private const string CommonRandomBoxPreviewUIPath = "prefabs/ui/common/common_random_box_preview_ui.prefab";
        private Dictionary<int, int> SecondMap = new Dictionary<int, int>();

        public void OpenCommonSmallTips(string title, string desc)
        {
            ManagerCenter.UiMgr.OpenUI<CommonSmallTipsUI>(CommonSmallTipsUIPath, title, desc);
        }

        /// <summary>
        /// 通用输入框
        /// </summary> 
        public void OpenEdit(CommonEditPopUI.EditUIData uIData)
        {
            ManagerCenter.UiMgr.OpenUI<CommonEditPopUI>(EditUIPath, uIData);
        }

        /// <summary>
        /// 打开通用提示
        /// </summary> 
        public void OpenTips(CommonTipsPopUI.TipsData tipsData)
        {
            ManagerCenter.UiMgr.OpenUI<CommonTipsPopUI>(TipsUIPath, tipsData);
        }

        /// <summary>
        ///  打开Tips
        /// </summary> 
        public void OpenTipsMsg(CommonTipsMsgPopUI.TipsMSgData tipsData)
        {
            ManagerCenter.UiMgr.OpenUI<CommonTipsMsgPopUI>(TipsMsgPath, tipsData);
        }

        /// <summary>
        /// 通用奖励
        /// </summary> 
        public void OpenRewards(List<RewardData> list, Action closeCall = null, string strTitle = null)
        {

            if (list.Count > 0)
                ManagerCenter.UiMgr.OpenUI<CommonRewardsUI>(RewardsPath, list, closeCall, strTitle);
            else
                closeCall?.Invoke();
        }


        public void OpenInvasionRewards(List<RewardData> list, Action closeCall = null)
        {
            if (list.Count > 0)
                ManagerCenter.UiMgr.OpenUI<InvasionRewardsUI>(InvasionRewardsPath, list, closeCall);
            else
                closeCall?.Invoke();
        }

        /// <summary>
        /// 显示奖励Tips说明弹窗
        /// </summary> 
        public void OpenIconTips(Vector3 pos, int id, long num = -1, bool showGetWay = true)
        {
            ItemLanguageCfg languageCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(id);
            ItemCfg cfg = ConfigCenter.ItemCfgColl.GetDataById(id);
            if (num < 0)
                num = DataCenter.BagData.GetItemNum(id);
            switch (cfg.ShowType)
            {
                case 7:
                    GemDataEntity gemData = DataCenter.GemData.GetGemDataWithId(id);
                    num = gemData != null ? gemData.Count : 0;
                    break;
                //case 8:
                //    num = DataCenter.SeashellData.IsHaveSeashell(id) ? 1 : 0;
                //    break;
            }
            CommonIconTipsUI.IconTipsData tipsData = new CommonIconTipsUI.IconTipsData();
            tipsData.ItemCfg = cfg;
            tipsData.Desc = languageCfg.Explain;
            tipsData.Num = num;
            tipsData.Name = languageCfg.Name;
            tipsData.Pos = pos;
            tipsData.ColorId = cfg.Qlt;
            tipsData.IsShowNum = cfg.BapType == 1;
            tipsData.ShowGetWay = showGetWay;
            ManagerCenter.UiMgr.OpenUI<CommonIconTipsUI>(IconTipsPath, tipsData);
        }

        /// <summary>
        /// 通用icon提示
        /// </summary> 
        public void OpenIconTips(CommonIconTipsUI.IconTipsData tipsData, RectTransform rt = null, TipsAlignType tipsAlignType = TipsAlignType.LeftTop)
        {
            ManagerCenter.UiMgr.OpenUI<CommonIconTipsUI>(IconTipsPath, tipsData, rt, tipsAlignType);
        }

        /// <summary>
        /// 出售确认弹窗
        /// </summary>
        /// <param name="itemId"></param>
        /// <param name="sellNum"></param>
        public void OpenSellConfirm(int itemId, long sellNum)
        {
            ManagerCenter.UiMgr.OpenUI<CommonSellConfirmUI>(SellConfirmUIPath, itemId, sellNum);
        }

        // 打开二次提示弹窗
        public void OpenSecondTips(CommonRewardTipsUI.CommonRewardTipUIData data)
        {
            if (!CommonPopUIController.Instance.IsCanScecondShow((int)data.TipsType))
            {
                data.OkCallBack?.Invoke();
                return;
            }
            ManagerCenter.UiMgr.OpenUI<CommonRewardTipsUI>(CommonSecondTipsUIPath, data);
        }

        public void OpenCommonDescribeTips(RectTransform rt, string title, string des, TipsAlignType tipsAlignType = TipsAlignType.TopLeft)
        {
            ManagerCenter.UiMgr.OpenUI<CommonDesTipsUI>(CommonDescribeTipsPath, rt, tipsAlignType, title, des);
        }

        public void OpenGuildManageTips(RectTransform rt, long id, bool president, bool vice, bool member, bool kick, TipsAlignType tipsAlignType = TipsAlignType.RightCenter)
        {
            ManagerCenter.UiMgr.OpenUI<GuildManagerTipUI>(GuildManageTipsPath, rt, tipsAlignType, id, president, vice, member, kick);
        }

        /// <summary>
        /// 打开随机宝箱奖励预览
        /// </summary>
        public void OpenRandomBoxPreviewUI(int boxItemId)
        {
            ManagerCenter.UiMgr.OpenUI<CommonRandomBoxPreviewUI>(CommonRandomBoxPreviewUIPath, boxItemId);
        }

        public void SetSecondShowFlag(int key, int flag)
        {
            if (SecondMap.ContainsKey(key))
                SecondMap[key] = flag;
            else
                SecondMap.Add(key, flag);
        }

        public bool IsCanScecondShow(int key)
        {
            if (!SecondMap.ContainsKey(key))
                return true;
            if (SecondMap[key] <= 0)
                return true;
            return false;
        }
        

        public void OpenCommonRewardCountSettingUI(CommonRewardCountSettingInfo info)
        {
            ManagerCenter.UiMgr.OpenUI<CommonRewardCountSettingUI>(CommonRewardCountSettingUI.Path, info);
        }

    }

}

#endif  // [disabled]
