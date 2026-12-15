using System;
using Cysharp.Threading.Tasks;
using DH.HotService;
using DHFramework;
using DHFramework.Localization;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StartupMainDlg : MonoBehaviour
{
    public static StartupMainDlg Instance { get; set; }
    
    public TextMeshProUGUI DescTxt;
    public TextMeshProUGUI ProgressTxt;
    public TextMeshProUGUI VersionTxt;
    public Slider ProgressSlider;
    public Image Progress;
    private float fromValue = 0f;
    private float toValue = 0f;
    private bool doProgress = false;
    private float factor = 0f;
    private Action finishCallback = null;
    private int timeStep = 5;
    private int localizationId = 0;
    public GameObject logo;
    public GameObject logo_ja;
    public GameObject logo_ko;
    public GameObject logo_zh;

    private void Awake()
    {
        Instance = this;
        
        localizationId = (int)DHUtility.GetGameTime(DHUtility.TicksType.NS);
        Localization.RegisterLocalize(localizationId, RefreshVersionTxt);
        RefreshVersionTxt();
        string language = Localization.GetCurrentLanguage();
        logo.SetActive(false);
        logo_ja.SetActive(false);
        logo_ko.SetActive(false);
        logo_zh.SetActive(false);
        if (language == "en")
            logo.SetActive(true);
        else if (language == "zh")
            logo_zh.SetActive(true);
        else if (language == "ko")
            logo_ko.SetActive(true);
        else if (language == "ja")
            logo_ja.SetActive(true);
        else
            logo.SetActive(true);
    }

    private void OnDestroy()
    {
        Localization.UnRegisterLocalize(localizationId);
    }

    private void Update()
    {
        if (doProgress)
        {
            factor += Time.deltaTime * timeStep; //默认0.2s
            if (factor >= 1)
            {
                factor = 1;
                doProgress = false;
                finishCallback?.Invoke();
                finishCallback = null;
            }

            var curValue = fromValue * (1 - factor) + toValue * factor;
            ProgressSlider.value = curValue;
            Progress.fillAmount = curValue;
            if (ProgressTxt)
            {
                var curProgress = Mathf.Min(100, (int)(curValue * 100));
                ProgressTxt.text = $"{curProgress}%";
                
            }
        }
    }

    /// <summary>
    /// 刷新登录界面进度条
    /// </summary>
    /// <param name="progress"></param>
    public virtual void RefreshProgress(float progress, bool fromZero = false, Action completeCallback = null, int step = 5)
    {
        if (completeCallback == null && progress < ProgressSlider.value)
        {
            fromZero = true;
        }
        
        timeStep = step;
        if (fromZero)
        {
            ProgressSlider.value = 0f;
        }

        factor = 0;
        fromValue = ProgressSlider.value;
        toValue = progress;
        doProgress = true;
        finishCallback = completeCallback;
    }

    /// <summary>
    /// 刷新登录界面文本显示
    /// </summary>
    /// <param name="progress"></param>
    public virtual void RefreshText(string descText)
    {
        if (!DescTxt.gameObject.activeSelf)
        {
            DescTxt.gameObject.SetActive(true);
        }
        
        DescTxt.text = descText;
    }

    private async UniTask RefreshVersionTxt()
    {
        if (!VersionTxt.gameObject.activeSelf)
        {
            VersionTxt.gameObject.SetActive(true);
        }
        VersionTxt.text = $"v{HotUpdateUtils.GetVersion()}";
    }
}
