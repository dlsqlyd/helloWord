using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HuntingGuildCell : BaseCell
{
    public TextMeshProUGUI NameTxt;
    public Image iconImg;
    public TextMeshProUGUI CollTxt;
    public UIClickEvent clickBtn;
    public GameObject redGo;
    private List<HuntBookCfg> huntBooks;
    public void OnInit()
    {
        clickBtn.AddClickListener(OnClickBtn);
    }

    public void SetData(List<HuntBookCfg> huntBooks)
    {
        this.huntBooks = huntBooks;
        HuntBookCfg huntCfg = huntBooks[0];
        baseUI.SetImageSprite(iconImg, GameConst.IconHuntingPath, huntCfg.BookShow);
        NameTxt.text = ConfigCenter.GetGlobalString(huntCfg.BookName);
        int index = 0;
        int count = 0;
        redGo.SetActive(false);
        foreach (HuntBookCfg cfg in huntBooks)
        {
            int actvateIndex = 0;
            for (int i = 0; i < cfg.BookInclude.Count; i++)
            {
                int prodId = cfg.BookInclude[i];
                bool isHave = DataCenter.HuntingData.IsGetCollect(prodId);
                if (isHave)
                {
                    index++;
                    actvateIndex++;
                } 
            }
            bool isActivate = DataCenter.HuntingData.IsActivatedBooks(cfg.Id);
            if (!isActivate && actvateIndex >= cfg.BookInclude.Count)
                redGo.SetActive(true);
            count += cfg.BookInclude.Count;
            CollTxt.text = ConfigCenter.GetGlobalString("ConfHuntText58") + $"{index}/{count}";
        }
    }

    private void OnClickBtn()
    {
        HuntingController.Instance.OpenHuntingGuildDescUI(huntBooks);
    }
}
