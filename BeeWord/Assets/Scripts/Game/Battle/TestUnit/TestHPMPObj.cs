using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TestHPMPObj : MonoBehaviour
{
    public Image HP;
    public TextMeshProUGUI HPText;
    public Image MP;
    public TextMeshProUGUI MPText;
    public void SetHPData(long hp,long all)
    {
        HP.fillAmount = ((float)hp)/all;
        HPText.text = $"{hp}/{all}";
    }

    public void SetMPData(long mp,long all)
    {
        MP.fillAmount = ((float)mp)/all;
        MPText.text = $"{mp}/{all}";
    }
}
