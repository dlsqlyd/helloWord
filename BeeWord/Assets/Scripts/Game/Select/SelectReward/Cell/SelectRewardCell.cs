using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectRewardCell : BaseCell
{
    public TextMeshProUGUI e_numTxt;
    public RewardCell rewardCell;
    public void SetData(Reward reward, ItemShowType showType, bool isSelect,bool isPrew)
    {
        e_numTxt.gameObject.SetActive(!isPrew);
        rewardCell.InitHoldListener();
        rewardCell.SetParentUI(this.baseUI);
        rewardCell.Refresh(reward, isSelect && !isPrew);
        if (isPrew)
        { 
            return;
        }
        int id = reward.Id;
        ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(id);
        bool isMax = false;
        long needNum = 0;
        switch(showType)
        {
            case ItemShowType.SelectPartner:
                PetEntity petEntity = DataCenter.PetData.GetPet(id);
                isMax = petEntity.IsMaxStar();
                if (!isMax)
                    needNum = petEntity.GetNextSratNum();
                break;
            case ItemShowType.SelectGem:
                FossilEntity fossilEntity = DataCenter.FossilData.GetFossil(id);
                isMax = fossilEntity.IsMaxStar;
                if (!isMax)
                {
                    if(!fossilEntity.IsUnLock)
                        needNum = fossilEntity.GetCombineCostShadow();
                    else
                        needNum = fossilEntity.GetUpStarCostShadow(fossilEntity.Star);
                }
                break;
        }
        long num = DataCenter.BagData.GetItemNum(id);
        if (isMax)
        {
            string max = ConfigCenter.GetGlobalString("ConfPlayerLevel3");
            e_numTxt.text = $"{GameUtils.Num2Str(num)}/{max}";
        }
        else
        { 
            e_numTxt.text = $"{GameUtils.Num2Str(num)}/{needNum}";
        }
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
}
