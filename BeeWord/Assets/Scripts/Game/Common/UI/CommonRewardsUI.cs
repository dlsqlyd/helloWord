#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonRewardsUI : BaseUI
{
    public override bool FullScreen => false;
    public Image e_titleImg;
    public RectTransform e_content_rtf;
    public RewardCell itemIcon;
    public UIClickEvent e_closeBtn;
    public ScrollRect scrollRect;
    public TextMeshProUGUI e_titleTxt;
    public UIRewardGridObj e_preRewardsObj;
    private Action closeCall;
    private List<RewardData> rewards;
    public override void Init()
    {
        e_preRewardsObj.baseUI = this;
        e_preRewardsObj.Init();
        e_closeBtn.AddClickListener(CloseUI);
    }

    public override void Refresh()
    {
        //播放音效
        ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiGetreward);
        rewards = (List<RewardData>)this.uiParams[0];
        closeCall = (Action)this.uiParams[1];
        string titleImg = (string)uiParams[2];
        if (rewards.Count >= 5)
        {
            e_preRewardsObj.gameObject.SetActive(true);
            e_content_rtf.gameObject.SetActive(false);
            e_preRewardsObj.RefreshRewards(rewards);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_preRewardsObj.GetComponent<RectTransform>());
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_preRewardsObj.transform.parent.GetComponent<RectTransform>());
        }
        else
        {
            e_preRewardsObj.gameObject.SetActive(false);
            e_content_rtf.gameObject.SetActive(true);
            e_content_rtf.SetShowChild(false);
            //处理通用奖励数据
            for (int i = 0; i < rewards.Count; i++)
            {
                // RewardData data = rewards[i];
                // int id = data.Id;
                // long num = data.Count;
                // RewardType type = data.Type;
                SetItemData(i, rewards[i]);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_content_rtf);
        }
        // scrollRect.verticalNormalizedPosition = 1;
        //e_content_rtf.anchoredPosition = new Vector2(e_content_rtf.rect.width/2,0);

        //GameUtils.SetLanImage(this, e_titleImg, string.IsNullOrEmpty(titleImg) ? "reward_img_title" : titleImg);

        e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips7);
    }

    private void SetItemData(int index, RewardData rewardData)
    {
        RewardCell itemIconObj = null;
        if (index < e_content_rtf.childCount)
            itemIconObj = e_content_rtf.GetChild(index).GetComponent<RewardCell>();
        else
            itemIconObj = GameObject.Instantiate<RewardCell>(itemIcon, e_content_rtf, false);
        itemIconObj.SetParentUI(this);
        itemIconObj.gameObject.SetActive(true);
        itemIconObj.Refresh(rewardData);
        // if(type == RewardType.Equip)
        //     itemIconObj.SetShowHeroName(false);
    }

    public override void OnClose()
    {
        closeCall?.Invoke();
    }
}

#endif  // [disabled]
