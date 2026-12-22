#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Framework;
using UnityEngine.UI;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public class RewardCell : BaseCell
    {
        public TextMeshProUGUI num;
        public Image qlt;
        public Image icon;
        public GameObject gemGo;
        public Image gemTypeIcon;
        public TextMeshProUGUI nameText;
        public GameObject fragIcon;
        public GameObject selectObj; //已经被选中的标记
        public GameObject inSelectObj;
        public GameObject inSelectSkillObj;
        public GameObject lockMaskObj;
        public GameObject lockObj;
        public GameObject tipObj;
        public TextMeshProUGUI tipText;
        public UIClickEvent btn;
        public RectTransform effectNode;
        public bool cullEffect = true;
        private RewardData rewardData;
        public Image soulSuit;
        public TextMeshProUGUI Stage; // 武器品阶
        public GameObject NewMark;
        public TextMeshProUGUI Level;
        public RectTransform HighQltEffectNode; // 高品质特效
        public Image skillQualityImg;
        public Image skillIcon;
        public CommonStarHObj starObj;
        public Image JobImg;
        private EquipSlotObj _equipCard;
        private UIEffect hightQltEffect;
        private bool isShowTipWeaponLevel = true;
        private bool isShowTipWeaponFirstAttr = false;

        private void Awake()
        {
            if (!btn.HasClickAction())
                InitShowTipsClickListener();
        }

        public void RefreshEquipCard(EquipEntity equip, bool showBetterEquip = false, bool showLevel = true)
        {
            if (_equipCard == null)
            {
                // 通用奖励格首次渲染装备时初始化共享模板的装备卡
                _equipCard = btn.GetComponentInChildren<EquipSlotObj>(true);
                _equipCard.SetBaseUI(baseUI);
                _equipCard.Init();
            }

            qlt.gameObject.SetActive(false);
            icon.gameObject.SetActive(false);
            Stage.text = null;
            Level.gameObject.SetActive(false);
            _equipCard.gameObject.SetActive(true);
            _equipCard.Refresh(equip, showLevel: showLevel);
            _equipCard.e_upImg.gameObject.SetActive(showBetterEquip);
        }

        /// <summary>
        /// 通过RandomRewardPer结构刷新reward cell
        /// </summary>
        /// <param name="randomRewardStage">RandomRewardStage结构</param>
        /// <param name="isSelected">是否选中</param>
        /// <param name="isPlayEffect">是否播放特效</param>
        public void Refresh(RandomRewardStage randomRewardStage, bool isSelected = false, bool isPlayEffect = false, bool showNum = true, bool showLevel = false)
        {
            if (GameUtils.IsNull(randomRewardStage)) return;

            RewardData rewardData = new RewardData(randomRewardStage.Type, randomRewardStage.Id, randomRewardStage.Num);
            Refresh(rewardData, isSelected, isPlayEffect, showNum, showLevel);
        }

        /// <summary>
        /// 通过RandomRewardPer结构刷新reward cell
        /// </summary>
        /// <param name="randomRewardPer">RandomRewardPer结构</param>
        /// <param name="isSelected">是否选中</param>
        /// <param name="isPlayEffect">是否播放特效</param>
        public void Refresh(RandomRewardPer randomRewardPer, bool isSelected = false, bool isPlayEffect = false, bool showNum = true, bool showLevel = false)
        {
            if (GameUtils.IsNull(randomRewardPer)) return;

            RewardData rewardData = new RewardData(randomRewardPer.Type, randomRewardPer.Id, randomRewardPer.Num);
            Refresh(rewardData, isSelected, isPlayEffect, showNum, showLevel);
        }

        /// <summary>
        /// 通过RandomReward结构刷新reward cell
        /// </summary>
        /// <param name="randomReward">RandomReward结构</param>
        /// <param name="isSelected">是否选中</param>
        /// <param name="isPlayEffect">是否播放特效</param>
        public void Refresh(RandomReward randomReward, bool isSelected = false, bool isPlayEffect = false, bool showNum = true, bool showLevel = false)
        {
            if (GameUtils.IsNull(randomReward)) return;

            RewardData rewardData = new RewardData(randomReward.Type, randomReward.Id, randomReward.Num);
            Refresh(rewardData, isSelected, isPlayEffect, showNum, showLevel);
        }

        /// <summary>
        /// 通过Reward结构刷新reward cell
        /// </summary>
        /// <param name="reward">reward结构</param>
        /// <param name="isSelected">是否选中</param>
        /// <param name="isPlayEffect">是否播放特效</param>
        public void Refresh(Reward reward, bool isSelected = false, bool isPlayEffect = false, bool showNum = true,
            bool showLevel = false, bool isShowTipWeaponLevel = true, bool isShowTipWeaponFirstAttr = false)
        {
            if (GameUtils.IsNull(reward)) return;
            this.isShowTipWeaponLevel = isShowTipWeaponLevel;
            this.isShowTipWeaponFirstAttr = isShowTipWeaponFirstAttr;

            RewardData rewardData = new RewardData(reward.Type, reward.Id, reward.Count);
            Refresh(rewardData, isSelected, isPlayEffect, showNum, showLevel);
        }

        /// <summary>
        /// 刷新cell  一般不使用次接口
        /// 使用这个接口 Refresh(RewardData reward, bool isSelected = false, bool isPlayEffect = false)
        /// </summary>
        /// <param name="rewardType">奖励类型</param>
        /// <param name="rewardId">id</param>
        /// <param name="rewardNum">数量</param>
        /// <param name="isSelected">是否选中</param>
        /// <param name="isPlayEffect">是否播放特效</param>
        public void Refresh(int rewardType, int rewardId, long rewardNum = 1, bool isSelected = false, bool isPlayEffect = false, bool showNum = true, bool showLevel = false)
        {
            RewardData rewardData = new RewardData(rewardType, rewardId, rewardNum);
            Refresh(rewardData, isSelected, isPlayEffect, showNum, showLevel);
        }

        /// <summary>
        /// 通过RewardData结构刷新reward cell
        /// </summary>
        /// <param name="reward">reward结构</param>
        /// <param name="isSelected">是否选中</param>
        /// <param name="isPlayEffect">是否播放特效</param>
        public void Refresh(RewardData reward, bool isSelected = false, bool isPlayEffect = false, bool showNum = true, bool showLevel = false)
        {
            if (GameUtils.IsNull(reward))
                return;
            starObj.gameObject.SetActive(false);
            this.lockObj.SetActive(false);
            NewMark.SetActive(false);
            rewardData = reward;
            int rewardId = reward.Id;
            int rewardType = (int)reward.Type;
            bool isEquip = reward.Type == RewardType.Equip;
            if (!isEquip && _equipCard != null)
                _equipCard.gameObject.SetActive(false);
            long rewardNum = reward.Count;
            selectObj.SetActive(isSelected);
            inSelectObj.SetActive(false);
            inSelectSkillObj.SetActive(false);
            num.text = null;
            num.gameObject.SetActive(rewardNum > 0 && showNum);
            nameText.text = string.Empty;
            gemGo.SetActive(rewardType == (int)RewardType.Gem);
            JobImg.gameObject.SetActive(false);
            fragIcon.SetActive(false);
            Level.text = null;
            Level.gameObject.SetActive(showLevel && !isEquip);
            Stage.text = null;
            switch (rewardType)
            {
                case (int)RewardType.Item:
                    RefreshItem(reward);
                    break;
                case (int)RewardType.Equip:
                    RefreshEquip(rewardId, rewardNum);
                    break;
                case (int)RewardType.Gem:
                    RefreshGem(rewardId, rewardNum);
                    break;
                case (int)RewardType.DinoSoul:
                    RefreshSoul(rewardId, rewardNum);
                    break;
                case (int)RewardType.Hunt:
                    RefreshHunt(rewardId, rewardNum);
                    break;
                case (int)RewardType.Title:
                    RefreshTitle(rewardId, rewardNum);
                    break;
                case (int)RewardType.Skill:
                    RefreshSkill(reward);
                    break;
                case (int)RewardType.Weapon:
                    RefreshWeapon(reward);
                    break;
            }

            bool isSkill = reward.Type == RewardType.Skill;
            skillQualityImg.gameObject.SetActive(isSkill);
            icon.gameObject.SetActive(!isSkill && !isEquip);
            qlt.gameObject.SetActive(!isSkill && !isEquip);
            icon.gameObject.GetComponent<RectTransform>().localScale = Vector3.one;
            PlayEffect(isPlayEffect);
            HighQltEffectNode.gameObject.SetActive(false);
            // tipText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips29);
            
        }

        public void SetTipActive(bool active)
        { 
            tipObj.SetActive(active);
        }

        private void RefreshItem(RewardData rewardData)
        {
            long itemNum = rewardData.Count;
            long maxNum = rewardData.MaxCount;
            num.text = itemNum == 0 ? string.Empty : $"x{GameUtils.Num2Str(itemNum)}";
            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(rewardData.Id);
            //var quality = Mathf.Min(itemCfg.Qlt, 5);
            GameUtils.SetIconQuality(baseUI, qlt, itemCfg.Qlt);
            ItemShowType showType = (ItemShowType)itemCfg.ShowType;
            fragIcon.SetActive(showType == ItemShowType.PartnerFrag || showType == ItemShowType.FossilShadow);
            switch (showType)
            {
                case ItemShowType.NormalItem:
                case ItemShowType.PassSkillBook:
                case ItemShowType.PartnerFrag:
                case ItemShowType.RandomChest:
                case ItemShowType.Prestige:
                case ItemShowType.FossilShadow:
                default:
                    SetImageSprite(icon, GameConst.IconItemPath, itemCfg.Icon);
                    break;
            }
            //处理章节
            if (rewardData.UnlockChapter != 0)
            {
                // num.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips22, GameUtils.GetChapter(rewardData.UnlockChapter));
                this.lockObj.SetActive(true);
                num.gameObject.SetActive(true);
            }
            else if (maxNum != 0) //当前数量/最大数量
            {
                string numTxt = GameUtils.FormatConsume(itemNum, maxNum);
                num.text = numTxt + "/" + GameUtils.Num2Str(maxNum);
                num.gameObject.SetActive(true);
            }
        }

        private void RefreshEquip(int equipCfgId, long count)
        {
            num.text = count == 0 ? string.Empty : $"x{GameUtils.Num2Str(count)}";
            RefreshEquipCard(new EquipEntity(equipCfgId, rewardData.Lv), showLevel: false);
        }

        private void RefreshTitle(int id, long count)
        {
            TitleMainCfg titleMain = ConfigCenter.TitleMainCfgColl.GetDataById(id);
            if (titleMain == null || baseUI == null)
                return;
            if (num != null)
                num.text = count == 0 ? string.Empty : $"x{GameUtils.Num2Str(count)}";
            GameUtils.SetIconQuality(baseUI, qlt, titleMain.TitleQlt);
            baseUI.SetImageSprite(icon, GameConst.IconItemPath, $"{titleMain.TitleRewardIcon}");
        }

        private void RefreshHunt(int id, long count)
        {
            HuntProductsCfg huntProducts = ConfigCenter.HuntProductsCfgColl.GetDataById(id);
            if (huntProducts == null || baseUI == null)
                return;
            if (num != null)
                num.text = count == 0 ? string.Empty : $"x{GameUtils.Num2Str(count)}";
            GameUtils.SetIconQuality(baseUI, qlt, huntProducts.Quality);
            if(huntProducts.Type == 3)
                baseUI.SetImageSprite(icon, GameConst.IconItemPath, $"{huntProducts.Icon}");
            else
                baseUI.SetImageSprite(icon, GameConst.IconHuntingPath, $"{huntProducts.Icon}_s");
        }

        private void RefreshSoul(int id, long count)
        {
            DinoSoulCfg soulCfg = ConfigCenter.DinoSoulCfgColl.GetDataById(id);
            if (soulCfg == null || baseUI == null)
                return;
            if (num != null)
                num.text = count == 0 ? string.Empty : $"x{GameUtils.Num2Str(count)}";         
            baseUI.SetImageSprite(icon, GameConst.IconSoulGearPath, soulCfg.Icon);
            baseUI.SetImageSprite(qlt, GameConst.ImageSoulGearPath, $"soul_frame_{soulCfg.Qlt}");
            if(soulCfg.Suit != 0)
            {
                DinoSoulSuitCfg suitCfg = ConfigCenter.DinoSoulSuitCfgColl.GetDataById(soulCfg.Suit);
                baseUI.SetImageSprite(soulSuit, GameConst.ImageSoulGearPath, suitCfg.Icon);
            }
            soulSuit.gameObject.SetActive(soulCfg.Suit != 0);
        }

        private void RefreshGem(int id, long count)
        {
            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(id);
            if (itemCfg == null || baseUI == null)
                return;
            if (num != null)
                num.text = count == 0 ? string.Empty : $"x{GameUtils.Num2Str(count)}";
            //var quality = Mathf.Min(itemCfg.Qlt, 5);
            GameUtils.SetIconQuality(baseUI, qlt, itemCfg.Qlt);
            SetImageSprite(icon, GameConst.IconItemPath, itemCfg.Icon);
            GemCfg gemCfg = ConfigCenter.GemCfgColl.GetDataById(id);
            if (gemCfg != null)
                baseUI.SetImageSprite(gemTypeIcon, GameConst.ImageGemPath, "gem_type_" + gemCfg.GemType);
        }
        
        private void RefreshSkill(RewardData rewardData)
        {
            long itemNum = rewardData.Count;
            num.text = itemNum == 0 ? string.Empty : $"x{GameUtils.Num2Str(itemNum)}";

            var skillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(rewardData.Id);
            var skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillGrowCfg.Skill1, 1);

            int level = skillCfg.SkillLevel;
            if (level > 0) Level.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, skillCfg.SkillLevel);

            GameUtils.SetSkillQuality(baseUI, skillQualityImg, skillGrowCfg.Qlt);
            SetImageSprite(skillIcon, GameConst.IconSkillPath, skillCfg.SkillIcon);
        }

        private void RefreshWeapon(RewardData rewardData)
        {
            long itemNum = rewardData.Count;
            num.text = itemNum == 0 ? string.Empty : $"x{GameUtils.Num2Str(itemNum)}";
            WeaponEntity weapon = DataCenter.WeaponData.GetWeapon(rewardData.Id);
            if (weapon == null)
            {
                weapon = new WeaponEntity(rewardData.Id);
            }
            int level = weapon.Level;
            if (level > 0) Level.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, weapon.Level);

            Stage.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText5, weapon.Stage);
            GameUtils.SetIconQuality(baseUI, qlt, weapon.Quality);
            SetImageSprite(icon, GameConst.IconWeaponPath, weapon.WeaponCfg.WeaponPic);
        }


        public void InitShowTipsClickListener()
        {
            btn.AddClickListener(ShowTipsUI);
        }

        public void SetClickCall(Action call)
        {
            btn.AddClickListener(call);
        }

        public void SetEnableBtn(bool val)
        {
            btn.enabled = val;
        }

        public void InitHoldListener()
        {
            btn.AddLongClickListener(() =>
            {
                ShowTipsUI();
            });
        }

        public void ShowTipsUI()
        {
            if (GameUtils.IsNull(rewardData)) return;

            int rewardId = rewardData.Id;
            int rewardType = (int)rewardData.Type;
            switch (rewardType)
            {
                case (int)RewardType.Item:
                    {
                        ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(rewardId);
                        switch((ItemShowType)itemCfg.ShowType)
                        {
                            case ItemShowType.SelectPartner:
                            case ItemShowType.SelectGem:
                                SelectController.Instance.OpenSelectRewardUI(rewardId,true);
                                break;
                            // case ItemShowType.RandomChest:
                                // CommonPopUIController.Instance.OpenRandomBoxPreviewUI(rewardId);
                                // break;
                            default:
                                CommonPopUIController.Instance.OpenIconTips(btn.transform.position, rewardId);
                                break;
                        } 
                    }
                    break;
                case (int)RewardType.Equip:
                    EquipController.Instance.OpenEquipPreviewUI(rewardId);
                    break;
                case (int)RewardType.Gem:
                    CommonPopUIController.Instance.OpenIconTips(this.transform.position, rewardId);
                    break;
                case (int)RewardType.Hunt:
                    string title;
                    string desc;
                    int qlt;
                    HuntProductsCfg productsCfg = ConfigCenter.HuntProductsCfgColl.GetDataById(rewardId);
                    if(productsCfg.Type != 3)
                    {
                        title = "";
                        desc = "";
                        qlt = productsCfg.Quality;
                    }
                    else
                    {
                        ItemLanguageCfg languageCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(productsCfg.Decompose[0].Id);
                        title = languageCfg.Name;
                        desc = languageCfg.Explain;
                        qlt = productsCfg.Quality;
                    }
                    var tipsData = new CommonIconTipsUI.IconTipsData()
                    {
                        Num = 0,
                        Name = GameUtils.GetQualityColorTxt(title, qlt),
                        Desc = desc,
                        Pos = btn.transform.position
                    };
                    CommonPopUIController.Instance.OpenIconTips(tipsData);
                    break;
                case (int)RewardType.Title:
                    TitleController.Instance.OpenTitleDetailUI(rewardId);
                    break;
                case (int)RewardType.Skill:
                    var skillEntity = DataCenter.SkillData.GetSkillEntity(rewardData.Id);
                    SkillController.Instance.OpenSkillInfoUI(skillEntity, null, null, true, isNotShowUpgrade: true);
                    break;
                case (int)RewardType.Weapon:
                    WeaponEntity weapon = DataCenter.WeaponData.GetWeapon(rewardId);
                    if (weapon == null)
                    {
                        // 未获得的 需要显示满阶满级
                        weapon = new WeaponEntity(rewardData.Id);
                        weapon.SetLevel(weapon.MaxLevel);
                    }

                    // 打开武器详情弹窗
                    WeaponController.Instance.OpenWeaponDetailUI(weapon,isShowLevel: isShowTipWeaponLevel,
                        isShowFirstAttr: isShowTipWeaponFirstAttr);
                    break;
            }
        }

        public void PlayEffect(bool flag)
        {
            effectNode.gameObject.SetActive(flag);
        }

        public void PlayHighQualityEffect(bool flag)
        {
            if (!GameUtils.IsNull(hightQltEffect))
            {
                ReleaseEffect(hightQltEffect);
            }
            if (flag)
            {
                string effectName = GetQltEffectName();
                if (string.IsNullOrEmpty(effectName)) return;
                HighQltEffectNode.gameObject.SetActive(flag);
                hightQltEffect = InstantiateEffect(effectName, HighQltEffectNode, OrderLevel.Level0);
                hightQltEffect.gameObject.SetActive(true);
                hightQltEffect.Play();
            }
        }

        private string GetQltEffectName()
        {
            int rewardId = rewardData.Id;
            var rewardType = rewardData.Type;
            int qlt = 0;
            string qltEffectName = "ui_equip_effect_";
            switch (rewardType)
            {
                case RewardType.Weapon:
                    var cfg = ConfigCenter.WeaponCfgColl.GetDataById(rewardId);
                    qlt = cfg.Quality;
                    qltEffectName = "ui_equip_effect2_";
                    break;
            }

            if (qlt < (int)EquipQulity.GodForged || qlt > (int)EquipQulity.Origin) return string.Empty;
            return $"{qltEffectName}{qlt}";
        }

        /// <summary>
        /// 当滑动窗口实际数量小于最大显示数量时，居中对齐
        /// </summary>
        /// <param name="scroll">滑动窗口</param>
        /// <param name="cellCount">cell总数</param>
        public void RefreshCellCenterPos(REScrollRectCommon scroll, int cellCount)
        {
            float cellWidth = scroll.cell.Width + scroll.spacing;
            // float viewportWidth = scroll.GetComponent<ScrollRect>().viewport.sizeDelta.x + scroll.spacing;
            float viewportWidth = scroll.GetComponent<ScrollRect>().viewport.rect.width + scroll.spacing;

            SetCellCenterPos(viewportWidth, cellWidth, cellCount);
        }

        public void RefreshCellCenterPos(REScrollRectGrid scroll, int cellCount)
        {
            float cellWidth = scroll.cell.Width + scroll.spacing;
            float viewportWidth = scroll.GetComponent<ScrollRect>().viewport.sizeDelta.x + scroll.spacing;

            SetCellCenterPos(viewportWidth, cellWidth, cellCount);
        }

        /// <summary>
        /// 设置cell居中对齐位置
        /// </summary>
        /// <param name="viewportWidth">窗口显示宽度</param>
        /// <param name="cellWidth">cell宽度</param>
        /// <param name="cellCount">cell数量</param>
        public void SetCellCenterPos(float viewportWidth, float cellWidth, int cellCount)
        {
            int maxNum = (int)(viewportWidth / cellWidth);

            if (cellCount > maxNum)
                return;

            float posXOffest = (viewportWidth - maxNum * cellWidth) / 2;
            float posX = 0;
            if ((cellCount % 2 == 0 && maxNum % 2 == 0) || (cellCount % 2 == 1 && maxNum % 2 == 1))
            {
                posX = (maxNum - cellCount) / 2 * cellWidth + dataIndex * cellWidth;
            }
            else
            {
                posX = cellWidth / 2 + (maxNum - cellCount) / 2 * cellWidth + dataIndex * cellWidth;
            }

            this.gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector3(posXOffest + posX, 0, 0);
        }

        public void SetName(string name)
        {
            nameText.text = name;
        }

        public void SetName(string name,int qlt)
        {
            nameText.text = GameUtils.GetQualityColorTxt(name, qlt);
        }

        public void ShowNewMark(bool show)
        {
            NewMark.SetActive(show);
        }

        // 显示正在选择的图标
        public void ShowInselectObj(bool show)
        {
            if (rewardData.Type == RewardType.Skill)
            {
                inSelectSkillObj.SetActive(show);
            }
            else
            {
                inSelectObj.SetActive(show);
            }
        }
    }
}

#endif  // [disabled]
