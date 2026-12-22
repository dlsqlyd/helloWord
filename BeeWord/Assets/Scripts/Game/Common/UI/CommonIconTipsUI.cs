#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Game;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonIconTipsUI : BaseUI
{
    public override bool FullScreen => false;
    public TextMeshProUGUI e_nameTxt;
    public TextMeshProUGUI e_haveTxt;
    public TextMeshProUGUI e_msgTxt;
    public TextMeshProUGUI e_getWayTxt;
    public GameObject e_getWayTitleGo;
    public GameObject e_getWayLayoutGo;
    public UIClickEvent e_closeBtn;
    public RectTransform e_bgRtf;
    public RectTransform e_arrowRtf;
    public InventrySkipObj skipObj;
    public GameObject e_topContentGo;
    public List<InventrySkipObj> skipObjs = new();

    public override void Init()
    {
        skipObjs.ForEach(obj =>
        {
            obj.SetBaseUI(this);
            obj.Init();
            obj.Skip += CloseUI;
        });
    }

    public override void InitEventListener()
    {
        e_closeBtn.AddClickListener(CloseUI);
    }

    public override void Refresh()
    {
        e_getWayTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfItem8);
        IconTipsData tipsData = (IconTipsData)this.uiParams[0];
        if (tipsData.ItemCfg != null)
        {
            RELog.Log($"[CommonIconTipsUI] itemId={tipsData.ItemCfg.Id}");
        }

        e_topContentGo.SetActive(tipsData.ShowTop);
        e_nameTxt.text = tipsData.Name; //GameUtils.GetQltColorTxt(tipsData.Name,tipsData.ColorId);
        GameUtils.SetTmpTextQltColor(e_nameTxt, tipsData.ColorId);
        e_haveTxt.text = tipsData.IsShowNum
            ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfItem9, GameUtils.Num2Str(tipsData.Num))
            : string.Empty;
        e_msgTxt.text = tipsData.Desc;
        e_bgRtf.position = tipsData.Pos;

        bool isIOSExamine = PayController.Instance.IsIOSExamine;
        List<int> getWayIds = new List<int>();
        var getways = tipsData.ItemCfg?.Getway;
        for (int i = 0; i < getways?.Count; i++)
        {
            int getWayId = getways[i];
            if (isIOSExamine && getWayId == 1) // ��ʱд��  getWay id = 1,������ת���̵�
            {
                continue;
            }

            getWayIds.Add(getWayId);
        }

        bool hasGetWay = getWayIds.Count > 0;
        if (hasGetWay)
            hasGetWay = tipsData.ShowGetWay;
        if (!ManagerCenter.SceneMgr.IsInScene("main_scene.unity"))
        {
            hasGetWay = false;  
        }

        e_getWayTitleGo.SetActive(hasGetWay);
        e_getWayLayoutGo.SetActive(hasGetWay);
        if (hasGetWay)
        {
            skipObjs.ForEach(obj => { obj.gameObject.SetActive(false); });


            for (var i = 0; i < getWayIds.Count; i++)
            {
                if (i < skipObjs.Count)
                {
                    skipObjs[i].Refresh(getWayIds[i]);
                    skipObjs[i].gameObject.SetActive(true);
                }
                else
                {
                    var obj = Instantiate(skipObj.gameObject, e_getWayLayoutGo.transform)
                        .GetComponent<InventrySkipObj>();
                    obj.SetBaseUI(this);
                    obj.Init();
                    obj.Skip += CloseUI;
                    skipObjs.Add(obj);
                    obj.Refresh(getWayIds[i]);
                }
            }
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(e_msgTxt.rectTransform);
        LayoutRebuilder.ForceRebuildLayoutImmediate(e_bgRtf);
        var offset = new Vector3(0f, e_bgRtf.sizeDelta.y * 0.0033f, 0f);
        //如果在屏幕的上半屏，箭头朝上，如果在下半屏，箭头朝下
        if (tipsData.Pos.y > 0)
            e_bgRtf.position -= offset;
        else
            e_bgRtf.position += offset;

        CalculateSafePos();
        e_arrowRtf.gameObject.SetActive(false);
        //等待放大动画播放完了再设置箭头位置，不然会位置偏移
        RETime.Instance.CreateSchedule(() =>
        {
            e_arrowRtf.position = tipsData.Pos;
            if (tipsData.Pos.y > 0)
            {
                // 在屏幕上半部分，箭头朝上
                e_arrowRtf.localRotation = Quaternion.Euler(0, 0, 180);
                e_arrowRtf.anchoredPosition = new Vector2(e_arrowRtf.anchoredPosition.x,
                    e_bgRtf.sizeDelta.y / 2 + e_arrowRtf.sizeDelta.y - 8);
            }
            else
            {
                // 在屏幕下半部分，箭头朝下
                e_arrowRtf.localRotation = Quaternion.Euler(0, 0, 0);
                e_arrowRtf.anchoredPosition = new Vector2(e_arrowRtf.anchoredPosition.x,
                    -e_bgRtf.sizeDelta.y / 2 - e_arrowRtf.sizeDelta.y + 8);
            }
            e_arrowRtf.gameObject.SetActive(true);
        }, 0.09f);
    }

    private void CalculateSafePos()
    {
        Vector3 localPos = e_bgRtf.localPosition;
        localPos.z = 0;
        float rightX = localPos.x + e_bgRtf.rect.width;
        float bottomY = localPos.y - e_bgRtf.rect.height;
        float maxRightX = ((RectTransform)this.transform).rect.width / 2;
        float maxBottomY = ((RectTransform)this.transform).rect.height / 2;
        if (-maxBottomY > bottomY)
        {
            localPos.y = -maxBottomY + e_bgRtf.rect.height;
        }

        if (rightX > maxRightX)
        {
            localPos.x = maxRightX - e_bgRtf.rect.width;
        }

        e_bgRtf.localPosition = localPos;
    }

    public class IconTipsData
    {
        public ItemCfg ItemCfg;
        public string Name;
        public long Num;
        public string Desc;
        public Vector3 Pos;
        public int ColorId;
        public bool IsShowNum;
        public bool ShowGetWay = true;
        public bool ShowTop = true;
    }
}
#endif  // [disabled]
