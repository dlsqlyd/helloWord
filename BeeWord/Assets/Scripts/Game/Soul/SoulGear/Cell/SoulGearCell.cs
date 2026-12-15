using System;
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Slot.Game
{
    public class SoulGearCell : BaseCell
    {
        public SoulGearType Type;       //这个类型是预设的，不能改动
        public Image e_qltImg;
        public Image e_iconImg;
        public TextMeshProUGUI e_strengLvTxt;
        public Image e_suitImg;
        public UIClickEvent e_clickBtn;
        public GameObject e_lockGo;
        public GameObject e_equipGo;
        public GameObject e_upGo;
        public GameObject e_rewardMaskGo;
        public Image e_rewardIconImg;
        public GameObject e_contentGo;
        public GameObject e_selectGo;
        public GameObject e_redGo;
        public bool IsSelect { get; private set; }
        public DinoSoulCfg Cfg;
        private Action<SoulGearCell> clickCall;
        private Action<SoulGearCell> longClockCall;
        public SoulGearEntity Entity { get; private set; }
        private Image e_lockImg;
        private bool showEquip = false;
        public void Init()
        {
            e_clickBtn.AddClickListener(OnClickBtn);
            e_clickBtn.AddLongClickListener(OnLongClickBtn);
            e_lockImg = e_lockGo.GetComponent<Image>();
            e_lockGo.SetActive(true);
        }

        public void SetData(int id,bool isGuide = false)
        {
            Cfg = ConfigCenter.DinoSoulCfgColl.GetDataById(id);
            InitData();
            ShowLock(false);
            ShowStrengLv(false);
        }

        public void SetData(SoulGearEntity gearEntity,bool showEquip = false)
        {
            this.Entity = gearEntity;
            this.Cfg = gearEntity.Cfg;
            this.showEquip = showEquip;
            InitData();
            e_lockGo.SetActive(gearEntity.IsLock);
            baseUI.SetImageSprite(e_lockImg, GameConst.ImageCommonPath, gearEntity.IsLock ? "common_icon_lock" : "common_icon_lock2");
            ShowConetnt(true);
        }

        private void InitData()
        {
            //this.Type = (SoulGearType)Cfg.Type;
            baseUI.SetImageSprite(e_iconImg, GameConst.IconSoulGearPath, Cfg.Icon);
            baseUI.SetImageSprite(e_qltImg, GameConst.ImageSoulGearPath, $"soul_frame_{Cfg.Qlt}");
            if (Cfg.Suit != 0)
            {
                DinoSoulSuitCfg suitCfg = ConfigCenter.DinoSoulSuitCfgColl.GetDataById(Cfg.Suit);
                baseUI.SetImageSprite(e_suitImg, GameConst.ImageSoulGearPath, suitCfg.Icon);
            }
            e_suitImg.gameObject.SetActive(Cfg.Suit != 0);
            e_strengLvTxt.gameObject.SetActive(false);
            if (Entity != null)
            {
                e_strengLvTxt.text = "";
                if (DataCenter.SoulGearData.ComSoulGears.TryGetValue((SoulGearType)Cfg.Type, out SoulGearEquipEntity equipEntity) && equipEntity.EquipPId == Entity.PId)
                {
                    e_strengLvTxt.gameObject.SetActive(true);
                    e_strengLvTxt.text = "+" + equipEntity.StrengLv;
                }
                //判断穿戴
                SoulGearEquipEntity gearEquipEntity = DataCenter.SoulGearData.GetSoulPart((SoulGearType)Cfg.Type);
                e_equipGo.SetActive(false);
                if (gearEquipEntity != null && showEquip)
                    e_equipGo.SetActive(gearEquipEntity.EquipPId == Entity.PId);
            }
            e_redGo.SetActive(false); 
        }

        public void SetClickCall(Action<SoulGearCell> call)
        {
            this.clickCall = call;
        }

        public void SetLongClockCall(Action<SoulGearCell> call)
        {
            longClockCall = call;
        }

        public void ShowStrengLv(bool show)
        {
            e_strengLvTxt.gameObject.SetActive(show);
        }

        public void ShowConetnt(bool show)
        {
            e_contentGo.SetActive(show);
        }

        public void ShowSelect(bool show)
        {
            e_selectGo.SetActive(show);
            IsSelect = show;
        }

        public void ShowLock(bool show)
        {
            e_lockGo.SetActive(show);
        }

        public void ShowReward(bool show)
        { 
            if (show && Cfg.FistReward != null)
            {
                e_rewardMaskGo.SetActive(show);
                e_rewardIconImg.gameObject.SetActive(true);
                ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(Cfg.FistReward[0].Id);
                baseUI.SetImageSprite(e_rewardIconImg, GameConst.IconItemPath, itemCfg.Icon);
            }
        }

        public void ShowUP(bool show)
        { 
            e_upGo.SetActive(show);
        }

        //显示遮罩
        public void ShowMaskGo(bool show)
        {
            e_rewardMaskGo.SetActive(show);
            e_rewardIconImg.gameObject.SetActive(false);
        }

        public void ShowRedGo(bool show)
        {
            e_redGo.SetActive(show);
        }

        private void OnClickBtn()
        {
            clickCall?.Invoke(this);
        }

        private void OnLongClickBtn()
        {
            longClockCall?.Invoke(this);
        }
    }
}