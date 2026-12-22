#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleReviveObj : UIObject
{ 
    public Image revive;
    public TextMeshProUGUI reviveText;
    private float time;
    private float nowTime;
    public void SetEndTime(float time)
    {
        this.time = time;
        reviveText.text = ConfigCenter.GetGlobalString("ConfBattle1");
    }

    public void SetPosition(ref Vector2 pos)
    {
        if(!gameObject.activeSelf)
            gameObject.SetActive(true);
        transform.localPosition = pos;
    }

    void Update()
    {
        nowTime+=Time.deltaTime;
        revive.fillAmount = nowTime/time;
        if(revive.fillAmount>=1)
        {
            gameObject.SetActive(false);
            GameObject.Destroy(gameObject);
        }
    }
}

#endif  // [disabled]
