#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SP.Framework;

namespace Slot.Game
{
    class DebugMgr : MonoBehaviour
    {
        public Image empty;
        public RectTransform FPS;
        public Button clear;
        public Button error;
        public Button warn;
        public Button log;
        public RectTransform scrollView;
        public ScrollRect view;
        public LoopBase loop;

        Text errorText;
        Text warnText;
        Text logText;
        Text FPSText;
        Button FPSButton;

        Dictionary<LogType, int> LogNum = new Dictionary<LogType, int>();
        Dictionary<LogType, List<string>> LogCondition = new Dictionary<LogType, List<string>>();
        Dictionary<LogType, List<int>> LogConditionTime = new Dictionary<LogType, List<int>>();
        Dictionary<LogType, List<string>> LogStack = new Dictionary<LogType, List<string>>();
        List<string> ShowLogContent = new List<string>();
        List<string> ShowLogViewContent = new List<string>();
        List<LogType> ShowLogTypes = new List<LogType>();
        Dictionary<LogType, GameObject> selectBtns = new Dictionary<LogType, GameObject>();

        int curViewIndex;
        bool narrowed = true; //是否是缩小状态
        float time = 0;
        int curIndex = 0;
        bool changeDebugInfo = false;
        Sprite errorImg;
        Sprite logImg;
        Sprite warnImg;

        Color defaultButtonColor = new Color(0.7f, 0.7f, 0.7f, 1);
        Color selectButtonColor = new Color(0f, 0.40f, 0.98f, 1f);
        Color defaultLightViewColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        Color defaultDarkViewColor = new Color(0.45f, 0.45f, 0.45f, 1f);
        Color selectViewColor = new Color(0.27f, 0.53f, 0.92f, 1f);

        Color errorTextColor = new Color(0.66f, 0.10f, 0.10f, 1f);
        Color warnTextColor = new Color(0.99f, 0.92f, 0.23f, 1f);
        Color logTextColor = Color.black;
        Color selectTextColor = Color.white;

        Color defaultFPSColor = new Color(0.7f, 0.7f, 0.7f, 1f);
        Color messageFPSColor = new Color(1, 0.5f, 0.47f, 1f);

        private void Awake()
        {
            loop.SetOnRefreshItem(RefreshTemplate);
            empty.gameObject.SetActive(true);
            //empty.transform.localPosition = new Vector2(0, empty.transform.parent.GetComponent<RectTransform>().rect.height / 2f - empty.gameObject.GetComponent<RectTransform>().rect.height / 2f);
            empty.rectTransform.anchoredPosition = new Vector2(0, -500);
            error.gameObject.SetActive(false);
            warn.gameObject.SetActive(false);
            log.gameObject.SetActive(false);
            clear.gameObject.SetActive(false);
            scrollView.gameObject.SetActive(false);
            view.gameObject.SetActive(false);

            empty.gameObject.AddComponent<ImageDrag>();
            errorText = error.GetComponentInChildren<Text>();
            warnText = warn.GetComponentInChildren<Text>();
            logText = log.GetComponentInChildren<Text>();
            FPSText = FPS.GetComponentInChildren<Text>();
            FPSButton = FPS.GetComponent<Button>();
            FPS.GetComponent<Image>().color = defaultFPSColor;
            FPSText.text = string.Format("{0:###}", 1 / Time.deltaTime);
            FPSButton.onClick.AddListener(delegate
            {
                if (!empty.GetComponent<ImageDrag>().drag)
                {
                    narrowed = !narrowed;
                    if (narrowed)
                    {
                        error.gameObject.SetActive(false);
                        warn.gameObject.SetActive(false);
                        log.gameObject.SetActive(false);
                        clear.gameObject.SetActive(false);
                        InitButtonColor();
                    }
                    else
                    {
                        error.gameObject.SetActive(true);
                        warn.gameObject.SetActive(true);
                        log.gameObject.SetActive(true);
                        clear.gameObject.SetActive(true);
                    }
                }
            });

            clear.onClick.AddListener(delegate
            {
                LogNum.Clear();
                LogCondition.Clear();
                LogConditionTime.Clear();
                LogStack.Clear();
                ShowDebugNum();
                InitButtonColor();
                FPS.GetComponent<Image>().color = defaultFPSColor;
                curIndex = 0;
            });
            error.onClick.AddListener(delegate
            {
                if (!empty.GetComponent<ImageDrag>().drag && LogNum.ContainsKey(LogType.Error) && LogNum[LogType.Error] != 0)
                {
                    SetButton(LogType.Error, error.gameObject);
                }
            });
            warn.onClick.AddListener(delegate
            {
                if (!empty.GetComponent<ImageDrag>().drag && LogNum.ContainsKey(LogType.Warning) && LogNum[LogType.Warning] != 0)
                {
                    SetButton(LogType.Warning, warn.gameObject);
                }
            });
            log.onClick.AddListener(delegate
            {
                if (!empty.GetComponent<ImageDrag>().drag && LogNum.ContainsKey(LogType.Log) && LogNum[LogType.Log] != 0)
                {
                    SetButton(LogType.Log, log.gameObject);
                }
            });

            Application.logMessageReceivedThreaded += ShowDebug;
            DontDestroyOnLoad(gameObject);

            ManagerCenter.ResMgr.LoadSpriteAsync("ui/img/debug.spriteatlas[log]",(sprite)=>
            {
                logImg = sprite;
            });
            ManagerCenter.ResMgr.LoadSpriteAsync("ui/img/debug.spriteatlas[warn]", (sprite) =>
            {
                warnImg = sprite;
            });
            ManagerCenter.ResMgr.LoadSpriteAsync("ui/img/debug.spriteatlas[error]", (sprite) =>
            {
                errorImg = sprite;
            });
        }

        private void OnDestroy()
        {
            Application.logMessageReceivedThreaded -= ShowDebug;
        }

        private void RefreshTemplate(GameObject go, int index)
        {
            go.GetComponentInChildren<Text>().text = ShowLogContent[index];
            switch (ShowLogTypes[index])
            {
                case LogType.Error:
                    go.transform.Find("Image").GetComponent<Image>().sprite = errorImg;
                    break;
                case LogType.Warning:
                    go.transform.Find("Image").GetComponent<Image>().sprite = warnImg;
                    break;
                case LogType.Log:
                    go.transform.Find("Image").GetComponent<Image>().sprite = logImg;
                    break;
            }

            if (curViewIndex == index)
                go.GetComponent<Image>().color = selectViewColor;
            else
            {
                if (index % 2 == 0)
                    go.GetComponent<Image>().color = defaultDarkViewColor;
                else
                    go.GetComponent<Image>().color = defaultLightViewColor;
            }

            go.GetComponent<Button>().onClick.RemoveAllListeners();
            int tempIdx = index;
            go.GetComponent<Button>().onClick.AddListener(delegate
            {
                ViewOne(tempIdx);
                loop.RefreshAll();
            });
        }

        private void InitClick(GameObject go, int index)
        {
            if (index % 2 == 0)
                go.GetComponent<Image>().color = defaultDarkViewColor;
            else
                go.GetComponent<Image>().color = defaultLightViewColor;
        }

        private void ShowDebug(string condition, string stackTrace, LogType type)
        {
            switch (type)
            {
                case LogType.Exception:
                case LogType.Assert:
                case LogType.Error:
                    if (!LogNum.ContainsKey(LogType.Error))
                    {
                        LogNum.Add(LogType.Error, 0);
                        List<string> conditionList = new List<string>();
                        LogCondition.Add(LogType.Error, conditionList);
                        List<int> conditionTimeList = new List<int>();
                        LogConditionTime.Add(LogType.Error, conditionTimeList);
                        List<string> stackList = new List<string>();
                        LogStack.Add(LogType.Error, stackList);
                    }

                    ++LogNum[LogType.Error];
                    LogCondition[LogType.Error].Add($"[{DateTime.Now.ToString("HH:mm:ss")}] {condition}");
                    LogConditionTime[LogType.Error].Add(curIndex);
                    LogStack[LogType.Error].Add(stackTrace);
                    FPS.GetComponent<Image>().color = messageFPSColor;
                    break;
                case LogType.Warning:
                    if (!LogNum.ContainsKey(LogType.Warning))
                    {
                        LogNum.Add(LogType.Warning, 0);
                        List<string> conditionList = new List<string>();
                        LogCondition.Add(LogType.Warning, conditionList);
                        List<int> conditionTimeList = new List<int>();
                        LogConditionTime.Add(LogType.Warning, conditionTimeList);
                        List<string> stackList = new List<string>();
                        LogStack.Add(LogType.Warning, stackList);
                    }

                    ++LogNum[LogType.Warning];
                    LogCondition[LogType.Warning].Add($"[{DateTime.Now.ToString("HH:mm:ss")}] {condition}");
                    LogConditionTime[LogType.Warning].Add(curIndex);
                    LogStack[LogType.Warning].Add(stackTrace);
                    break;
                case LogType.Log:
                    if (!LogNum.ContainsKey(LogType.Log))
                    {
                        LogNum.Add(LogType.Log, 0);
                        List<string> conditionList = new List<string>();
                        LogCondition.Add(LogType.Log, conditionList);
                        List<int> conditionTimeList = new List<int>();
                        LogConditionTime.Add(LogType.Log, conditionTimeList);
                        List<string> stackList = new List<string>();
                        LogStack.Add(LogType.Log, stackList);
                    }

                    ++LogNum[LogType.Log];
                    LogCondition[LogType.Log].Add($"[{DateTime.Now.ToString("HH:mm:ss")}] {condition}");
                    LogConditionTime[LogType.Log].Add(curIndex);
                    LogStack[LogType.Log].Add(stackTrace);
                    break;
                default:
                    break;
            }

            curIndex++;
            changeDebugInfo = true;
        }

        private void ShowDebugNum()
        {
            if (LogNum.ContainsKey(LogType.Error))
                errorText.text = LogNum[LogType.Error] > 999 ? "999" : LogNum[LogType.Error].ToString();
            else
                errorText.text = "0";
            if (LogNum.ContainsKey(LogType.Warning))
                warnText.text = LogNum[LogType.Warning] > 999 ? "999" : LogNum[LogType.Warning].ToString();
            else
                warnText.text = "0";
            if (LogNum.ContainsKey(LogType.Log))
                logText.text = LogNum[LogType.Log] > 999 ? "999" : LogNum[LogType.Log].ToString();
            else
                logText.text = "0";
        }

        private void ShowDebugView()
        {
            if (selectBtns.Count == 0)
            {
                scrollView.gameObject.SetActive(false);
                view.gameObject.SetActive(false);
            }
            else
            {
                scrollView.gameObject.SetActive(true);
                view.gameObject.SetActive(false);
                curViewIndex = -1;
                SortLogContent();
                loop.Refill(ShowLogContent.Count);
            }
        }

        private void ViewOne(int index)
        {
            if (!view.gameObject.activeSelf)
                view.gameObject.SetActive(true);
            else if (view.gameObject.activeSelf && index == curViewIndex)
            {
                curViewIndex = -1;
                view.gameObject.SetActive(false);
                return;
            }

            curViewIndex = index;
            view.GetComponentInChildren<Text>().text = "\n" + ShowLogContent[index].Substring(ShowLogContent[index].IndexOf(' ') + 1) + "\n" + ShowLogViewContent[index];
        }

        private void Update()
        {
            time += Time.deltaTime;
            if (time > 1)
            {
                FPSText.text = string.Format("{0:###}", 1 / Time.deltaTime);
                time = 0;
            }

            if (changeDebugInfo)
            {
                changeDebugInfo = false;
                ShowDebugNum();
            }
        }

        private void InitButtonColor()
        {
            selectBtns.Clear();
            error.GetComponent<Image>().color = defaultButtonColor;
            error.GetComponentInChildren<Text>().color = errorTextColor;
            warn.GetComponent<Image>().color = defaultButtonColor;
            warn.GetComponentInChildren<Text>().color = warnTextColor;
            log.GetComponent<Image>().color = defaultButtonColor;
            log.GetComponentInChildren<Text>().color = logTextColor;
            scrollView.gameObject.SetActive(false);
            view.gameObject.SetActive(false);
        }

        private void SetButton(LogType logType, GameObject go)
        {
            if (selectBtns.ContainsKey(logType))
            {
                go.GetComponent<Image>().color = defaultButtonColor;
                selectBtns.Remove(logType);
                switch (logType)
                {
                    case LogType.Error:
                        go.GetComponentInChildren<Text>().color = errorTextColor;
                        break;
                    case LogType.Warning:
                        go.GetComponentInChildren<Text>().color = warnTextColor;
                        break;
                    case LogType.Log:
                        go.GetComponentInChildren<Text>().color = logTextColor;
                        break;
                }
            }
            else
            {
                go.GetComponent<Image>().color = selectButtonColor;
                selectBtns.Add(logType, go);
                go.GetComponentInChildren<Text>().color = selectTextColor;
            }

            ShowDebugView();
        }

        private void SortLogContent()
        {
            ShowLogTypes.Clear();
            ShowLogContent.Clear();
            ShowLogViewContent.Clear();

            List<int> errorList, warnList, logList;
            int errorIndex, warnIndex, logIndex;
            errorList = LogConditionTime.ContainsKey(LogType.Error) ? LogConditionTime[LogType.Error] : null;
            warnList = LogConditionTime.ContainsKey(LogType.Warning) ? LogConditionTime[LogType.Warning] : null;
            logList = LogConditionTime.ContainsKey(LogType.Log) ? LogConditionTime[LogType.Log] : null;
            errorIndex = warnIndex = logIndex = -1;
            if (selectBtns.ContainsKey(LogType.Error))
                errorIndex = 0;
            if (selectBtns.ContainsKey(LogType.Warning))
                warnIndex = 0;
            if (selectBtns.ContainsKey(LogType.Log))
                logIndex = 0;
            while (errorIndex != -1 || warnIndex != -1 || logIndex != -1)
            {
                LogType min = (logIndex == -1 ? double.MaxValue : logList[logIndex]) <= (warnIndex == -1 ? double.MaxValue : warnList[warnIndex])
                    ? LogType.Log
                    : LogType.Warning;
                min = (errorIndex == -1 ? double.MaxValue : errorList[errorIndex]) < (min == LogType.Log
                    ? (logIndex == -1 ? double.MaxValue : logList[logIndex])
                    : (warnIndex == -1 ? double.MaxValue : warnList[warnIndex]))
                    ? LogType.Error
                    : min;
                ShowLogTypes.Add(min);
                switch (min)
                {
                    case LogType.Error:
                        ShowLogContent.Add(LogCondition[min][errorIndex]);
                        ShowLogViewContent.Add(LogStack[min][errorIndex]);
                        errorIndex = errorIndex == errorList.Count - 1 ? -1 : ++errorIndex;
                        break;
                    case LogType.Warning:
                        ShowLogContent.Add(LogCondition[min][warnIndex]);
                        ShowLogViewContent.Add(LogStack[min][warnIndex]);
                        warnIndex = warnIndex == warnList.Count - 1 ? -1 : ++warnIndex;
                        break;
                    case LogType.Log:
                        ShowLogContent.Add(LogCondition[min][logIndex]);
                        ShowLogViewContent.Add(LogStack[min][logIndex]);
                        logIndex = logIndex == logList.Count - 1 ? -1 : ++logIndex;
                        break;
                }
            }
        }

        class ImageDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
        {
            public bool drag = false;
            Vector2 oldPos;

            public void OnBeginDrag(PointerEventData eventData)
            {
                drag = true;
                oldPos = eventData.position;
            }

            public void OnDrag(PointerEventData eventData)
            {
                var pos = transform.position;
                transform.position += (Vector3)(eventData.position - oldPos);
                oldPos = eventData.position;
                // if (transform.position.x < 0 || transform.position.x > Screen.width || transform.position.y < 20 || transform.position.y > Screen.height)
                //     transform.position = pos;
            }

            public void OnEndDrag(PointerEventData eventData)
            {
                drag = false;
            }
        }
    }
}
#endif  // [disabled]
