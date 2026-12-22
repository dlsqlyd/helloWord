#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Obsolete("功能不完善，未维护，需要替换成RewardCell组件(reward_cell.prefab)")]
public class CommonItemObj : BaseCell
{
    public UIClickEvent Click;
    public Image Quality;
    public Image Icon;
    public GameObject gemGo;
    public Image gemTypeIcon;
    public GameObject fragIcon;
    public TextMeshProUGUI Num;
    public TextMeshProUGUI Level;
    public GameObject Select;
    public GameObject Lock;
    public GameObject InSelect;
    public Action<CommonItemObj> OnClickCall;
    public GameObject e_heroGo;
    public Image e_classImg;
    public TextMeshProUGUI e_heroNameTxt;
    public GameObject glyphsBgGo;
    public Image soulSuit;
    public TextMeshProUGUI Stage; // 武器品阶
    public GameObject NewMark;
    private int id;
    private RewardType rewardType;
    private bool showDesc = true;

    void Awake()
    {
        Click.AddClickListener(OnClick);
    }
    private void OnClick()
    {
        if (showDesc)
        {
            switch (rewardType)
            {
                case RewardType.Item:
                case RewardType.Gem:
                    CommonPopUIController.Instance.OpenIconTips(Icon.transform.position, id);
                    break;
                case RewardType.Equip:
                    EquipController.Instance.OpenEquipPreviewUI(id);
                    break;
                case RewardType.Title:
                    TitleController.Instance.OpenTitleDetailUI(id);
                    break;
            }
            return;
        }
        OnClickCall?.Invoke(this);
    }

    public void SetData(Reward reward)
    {
        SetData((RewardType)reward.Type, reward.Id, reward.Count);
    }

    public void SetData(RewardData rewardData)
    {
        SetData(rewardData.Type, rewardData.Id, rewardData.Count);
    }

    public void SetData(RewardType type, int id, long num)
    {
        this.id = id;
        this.rewardType = type;
        // e_heroGo.SetActive(type == RewardType.Equip);
        gemGo.SetActive(type == RewardType.Gem);
        fragIcon.SetActive(false);
        glyphsBgGo.SetActive(false);
        soulSuit.gameObject.SetActive(false);
        NewMark.SetActive(false);
        Stage.text = null;
        Icon.rectTransform.sizeDelta = new Vector2(180,180);
        switch (type)
        {
            case RewardType.Item:
                ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(id);
                baseUI.SetImageSprite(Icon, GameConst.IconItemPath, itemCfg.Icon);
                GameUtils.SetIconQuality(baseUI, Quality, itemCfg.Qlt);
                fragIcon.SetActive(itemCfg.ShowType == (int)ItemShowType.PartnerFrag || itemCfg.ShowType == (int)ItemShowType.FossilShadow);
                break;
            case RewardType.Equip:
                var equipCfg = ConfigCenter.EquipCfgColl.GetDataById(id);
                GameUtils.SetIconQuality(baseUI, Quality, DataUtils.GetHeroEquipColor(equipCfg));
                baseUI.SetImageSprite(Icon, GameConst.IconEquipPath, equipCfg.Icon);
                if (equipCfg.Qlt % 10 > 0)
                    Stage.SetText("+{0}", equipCfg.Qlt % 10);
                break;
            case RewardType.Gem:
                gemGo.SetActive(true);
                ItemCfg gemItemCfg = ConfigCenter.ItemCfgColl.GetDataById(id);
                baseUI.SetImageSprite(Icon, GameConst.IconItemPath, gemItemCfg.Icon);
                GameUtils.SetIconQuality(baseUI, Quality, gemItemCfg.Qlt);
                GemCfg gemCfg = ConfigCenter.GemCfgColl.GetDataById(id);
                baseUI.SetImageSprite(gemTypeIcon, GameConst.ImageGemPath, "gem_type_" + gemCfg.GemType);
                break;
            case RewardType.Glyphs:
                GlyphsCfg glyphsCfg = ConfigCenter.GlyphsCfgColl.GetDataById(id);
                baseUI.SetImageSprite(Icon, GameConst.IconSkillGlyphPath, glyphsCfg.GlyphsIcon);
                GameUtils.SetIconQuality(baseUI, Quality, glyphsCfg.Qlt);
                glyphsBgGo.SetActive(true);
                RectTransform glyphsBgRtf = (RectTransform)glyphsBgGo.transform;
                glyphsBgRtf.sizeDelta = new Vector2(130,130);
                Icon.rectTransform.sizeDelta = new Vector2(130,130);
                break;
            case RewardType.DinoSoul:
                DinoSoulCfg soulCfg = ConfigCenter.DinoSoulCfgColl.GetDataById(id);
                baseUI.SetImageSprite(Icon, GameConst.IconSoulGearPath, soulCfg.Icon);
                baseUI.SetImageSprite(Quality, GameConst.ImageSoulGearPath, $"soul_frame_{soulCfg.Qlt}");
                if(soulCfg.Suit != 0)
                {
                    DinoSoulSuitCfg suitCfg = ConfigCenter.DinoSoulSuitCfgColl.GetDataById(soulCfg.Suit);
                    baseUI.SetImageSprite(soulSuit, GameConst.ImageSoulGearPath, suitCfg.Icon);
                }
                soulSuit.gameObject.SetActive(soulCfg.Suit != 0);
                break;
            case RewardType.Title:
                TitleMainCfg mainCfg = ConfigCenter.TitleMainCfgColl.GetDataById(id);
                baseUI.SetImageSprite(Icon, GameConst.IconItemPath, mainCfg.TitleRewardIcon);
                GameUtils.SetIconQuality(baseUI, Quality, mainCfg.TitleQlt); 
                break;
            case RewardType.Weapon:
                RefreshWeapon(id, num);
                break;
        }
        Num.text = num > 0 ? GameUtils.Num2Str(num) : string.Empty;
    }

    private void RefreshWeapon(int id, long num)
    {
        long itemNum = num;
        WeaponEntity weapon = DataCenter.WeaponData.GetWeapon(id);
        if (weapon == null)
        {
            weapon = new WeaponEntity(id);
        }

        Stage.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText5, weapon.Stage);
        GameUtils.SetIconQuality(baseUI, Quality, weapon.Quality);
        SetImageSprite(Icon, GameConst.IconWeaponPath, weapon.WeaponCfg.WeaponPic);
    }

    /// <summary>
    /// 部分地方数量0不显示数量
    /// </summary> 
    public void SetShowNum(bool isShow)
    {
        Num.gameObject.SetActive(isShow);
    }

    public void SetShowHeroName(bool isShow)
    {
        e_heroNameTxt.gameObject.SetActive(isShow);
    }

    public void SetLock(bool isLock)
    {
        Lock.SetActive(isLock);
    }
    public void SetInSelect(bool isSec)
    {
        InSelect.SetActive(isSec);
    }
    public void SetSelect(bool isSec)
    {
        Select.SetActive(isSec);
    }
    public void SetShowDesc(bool showDesc)
    {
        this.showDesc = showDesc;
    }

    public void ShowNewMark(bool show)
    {
        NewMark.SetActive(show);
    }

}

#endif  // [disabled]
