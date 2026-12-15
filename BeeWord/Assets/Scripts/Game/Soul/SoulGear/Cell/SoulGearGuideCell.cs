using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Slot.Game
{
    public class SoulGearGuideData
    {
        public List<DinoSoulCfg> dinoSoulCfgs;
        public string langueId;
        public SoulGearType type;
        public int qlt;
        public int tabIndex;
        public SoulGearGuideData(string langueId, List<DinoSoulCfg> dinoSoulCfgs, int qlt)
        {
            this.langueId = langueId;
            this.dinoSoulCfgs = dinoSoulCfgs;
            this.qlt = qlt;
        }
    }
    public class SoulGearGuideCell : BaseCell
    {
        public GameObject e_cellGo;
        public List<SoulGearCell> soulGearCells;
        public TextMeshProUGUI e_nameTxt;
        public Image e_suitImg;
        private List<SoulGearGuideData> soulGearGuides;
        public void Init()
        {
            foreach (SoulGearCell cell in soulGearCells)
            {
                cell.SetParentUI(this.baseUI);
                cell.Init();
            }
        }

        public void SetCellData(List<SoulGearGuideData> datas)
        {
            soulGearGuides = datas;
        }

        public void SetData(SoulGearGuideData data)
        {
            bool langIsNull = string.IsNullOrEmpty(data.langueId);
            e_nameTxt.transform.parent.gameObject.CheckSetActive(!langIsNull);
            e_cellGo.CheckSetActive(langIsNull);
            //if(data.tabIndex == 1 && !langIsNull)
            //{
            //    DinoSoulSuitCfg suitCfg = ConfigCenter.DinoSoulSuitCfgColl.GetDataById((int)data.type);
            //    baseUI.SetImageSprite(e_suitImg, GameConst.ImageSoulGearPath, suitCfg.Icon);
            //} 
            e_suitImg.gameObject.CheckSetActive(false);
            if (!langIsNull)
            {
                e_nameTxt.text = data.langueId;
                SoulGearController.Instance.SetTextQlt(e_nameTxt, data.qlt);
            }
            else
            {
                for (int i = 0; i < soulGearCells.Count; i++)
                {
                    SoulGearCell soulGearCell = soulGearCells[i];
                    soulGearCell.gameObject.CheckSetActive(i < data.dinoSoulCfgs.Count);
                    if (i >= data.dinoSoulCfgs.Count)
                        continue;
                    DinoSoulCfg soulCfg = data.dinoSoulCfgs[i];
                    soulGearCell.SetClickCall(SoulGearClick);
                    soulGearCell.SetData(soulCfg.Id, true);
                    soulGearCell.ShowStrengLv(false);
                    soulGearCell.ShowLock(false);
                    //判断是否获得过
                    bool isHave = DataCenter.SoulGearData.IsHaveSouGeal(soulCfg.Id);
                    soulGearCell.ShowMaskGo(!isHave);
                    if (isHave)
                    {
                        bool isReward = DataCenter.SoulGearData.IsHaveBook(soulCfg.Id);
                        soulGearCell.ShowReward(isReward);
                    }
                }
            }
        }

        //点击领取唯一奖励
        private void SoulGearClick(SoulGearCell gearCell)
        {
            if (DataCenter.SoulGearData.IsHaveBook(gearCell.Cfg.Id))
            {
                List<int> cfgIds = new List<int>();
                foreach (SoulGearGuideData gearGuideData in soulGearGuides)
                {
                    if (gearGuideData.dinoSoulCfgs == null)
                        continue;
                    foreach (var cfg in gearGuideData.dinoSoulCfgs)
                    {
                        if (DataCenter.SoulGearData.IsHaveBook(cfg.Id))
                            cfgIds.Add(cfg.Id);
                    }
                }
                SoulGearController.Instance.SendReqDrawBookDinoSoul(cfgIds);
                return;
            }
            //显示预览
            SoulGearController.Instance.OpenSoulGearEquipPreviewUI(gearCell.Cfg.Id);
        }
    }
}
