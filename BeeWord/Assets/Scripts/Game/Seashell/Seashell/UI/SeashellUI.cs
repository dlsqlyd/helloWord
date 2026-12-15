using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SeashellUI : BaseUI
{
    public override bool FullScreen => false;
    public REScrollRectGrid scrollView;
    public UIClickEvent e_btnAll;
    public UIClickEvent e_btnNo;
    public TextMeshProUGUI e_textTitle;
    public TextMeshProUGUI e_textDesc;
    public TextMeshProUGUI e_textIncome;
    public TextMeshProUGUI e_textAtk;
    public TextMeshProUGUI e_textHP;
    public TextMeshProUGUI e_textDef;
    public TextMeshProUGUI e_textAll;
    public TextMeshProUGUI e_textNo;
    public UIClickEvent e_btnClsoe;
    public TextMeshProUGUI e_textAllGet;
    private const int showType = 8;
    private List<ItemCfg> items;

    public GameObject e_noHighlightGo;
    public GameObject e_allHighlightGo;


    public override void Init()
    {
        scrollView.SetOnInstantiateCellAction(OnInstantiateCell);
        scrollView.SetRefreshAction(OnRefreshCell);
    }

    public override void Refresh()
    {
        e_btnAll.AddClickListener(OnBtnAll);
        e_btnNo.AddClickListener(OnBtnNo);
        int atk = 0, hp = 0, atkSpeed = 0, inCome = 0;
        foreach (int id in DataCenter.SeashellData.SeaShell)
        {
            ShellCfg shellCfg = ConfigCenter.ShellCfgColl.GetDataById(id);
            inCome += shellCfg.Reward;
            AttributeType attribute = (AttributeType)(shellCfg.Arrribute[0].Id / 10);
            switch (attribute)
            {
                case AttributeType.Hp:
                    hp += shellCfg.Arrribute[0].Count;
                    break;
                case AttributeType.AdDmg:
                    atk += shellCfg.Arrribute[0].Count;
                    break;
                case AttributeType.AtkSpeed:
                    atkSpeed += shellCfg.Arrribute[0].Count;
                    break;
            }
        }
        //
        var attrAtkName = ConfigCenter.AttributesLanguageCfgColl.GetDataById(20).AttribName;
        e_textAtk.text = ConfigCenter.GetGlobalString("ConfShell9", attrAtkName, "+" + atk);
        var attrHPName = ConfigCenter.AttributesLanguageCfgColl.GetDataById(10).AttribName;
        e_textHP.text = ConfigCenter.GetGlobalString("ConfShell9", attrHPName, "+" + hp);
        var attrAtkSpeedCfg = ConfigCenter.AttributesCfgColl.GetDataById(30);
        var attrAtkSpeedName = ConfigCenter.AttributesLanguageCfgColl.GetDataById(30).AttribName;
        string attrAtkSpeedValue = GameUtils.FormatAttrValue(attrAtkSpeedCfg.AttribType, atkSpeed);
        e_textDef.text = ConfigCenter.GetGlobalString("ConfShell9", attrAtkSpeedName, attrAtkSpeedValue);
        string inComeName = ConfigCenter.GetGlobalString("ConfShell3");
        inCome = (int)(inCome * 1f / 1000f * 100f);
        e_textIncome.text = ConfigCenter.GetGlobalString("ConfShell9", inComeName, "+" + inCome + "%");
        OnBtnAll();
        e_btnClsoe.AddClickListener(CloseUI);
        e_textAllGet.gameObject.SetActive(false);
    }

    private void OnBtnNo()
    {
        Image allImg = e_btnAll.GetComponent<Image>();
        allImg.enabled = false;
        e_allHighlightGo.SetActive(false);
        Image noImg = e_btnNo.GetComponent<Image>();
        noImg.enabled = true;
        e_noHighlightGo.SetActive(true);
        items = DataCenter.BagData.GetShowType(showType).ToList();
        for (int i = items.Count - 1; i >= 0; i--)
        {
            ItemCfg itemCfg = items[i];
            if (DataCenter.SeashellData.IsHaveSeashell(itemCfg.Id))
                items.RemoveAt(i);
        }
        items.Sort((a, b) =>
        {
            if (b.Qlt != a.Qlt)
                return b.Qlt.CompareTo(a.Qlt);
            else if (b.Id != a.Id)
                return b.Id.CompareTo(a.Id);
            return -1;
        });
        scrollView.RefillCells(items.Count);
        e_textAllGet.gameObject.SetActive(items.Count == 0);
    }

    private void OnBtnAll()
    {
        Image allImg = e_btnAll.GetComponent<Image>();
        allImg.enabled = true;
        e_allHighlightGo.SetActive(true);
        Image noImg = e_btnNo.GetComponent<Image>();
        noImg.enabled = false;
        e_noHighlightGo.SetActive(false);
        items = DataCenter.BagData.GetShowType(showType);
        items.Sort((a, b) =>
        {
            if (DataCenter.SeashellData.IsHaveSeashell(a.Id) != DataCenter.SeashellData.IsHaveSeashell(b.Id))
            {
                int aSorx = DataCenter.SeashellData.IsHaveSeashell(a.Id) ? 100000 : 1;
                int bSorx = DataCenter.SeashellData.IsHaveSeashell(b.Id) ? 100000 : 1;
                return bSorx.CompareTo(aSorx);
            }
            else
            {
                if (b.Qlt != a.Qlt)
                    return b.Qlt.CompareTo(a.Qlt);
                else if (b.Id != a.Id)
                    return b.Id.CompareTo(a.Id);
            }
            return -1;
        });
        scrollView.RefillCells(items.Count);
        e_textAllGet.gameObject.SetActive(false);
    }

    public override void LanguageChange()
    {
        e_textTitle.text = ConfigCenter.GetGlobalString("ConfShell1");
        e_textDesc.text = ConfigCenter.GetGlobalString("ConfShell2");
        e_textAll.text = ConfigCenter.GetGlobalString("ConfShell4");
        e_textNo.text = ConfigCenter.GetGlobalString("ConfShell5");
        e_textAllGet.text = ConfigCenter.GetGlobalString("ConfShell10");
    }

    private void OnInstantiateCell(BaseCell baseCell)
    {
        var cell = baseCell as SeashellItemCell;
    }

    private void OnRefreshCell(int dataIndex, BaseCell baseCell)
    {
        var cell = baseCell as SeashellItemCell;
        ItemCfg item = items[dataIndex];
        bool isUnLock = !DataCenter.SeashellData.IsHaveSeashell(item.Id);
        cell.SetData(item, isUnLock);
    }
}
