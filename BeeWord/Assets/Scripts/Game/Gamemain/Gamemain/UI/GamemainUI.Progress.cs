using TMPro;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        [SerializeField] private Image progressBar, rulesPanel;
        [SerializeField] private RectTransform progressFill;
        [SerializeField] private TextMeshProUGUI progressValue, thresholdLabel, rulesText, rulesHeading;
        [SerializeField] private Image thresholdStar, flightStar;
        [SerializeField] private Font progressTypeface;
        private float displayedProgress;
        private int flyingToWord = -1, lastPercent;
        private float starTime;
        private const float FlightSeconds = .52f;

        private void SetupProgress()
        {
            round.AnimateProgressUnlock = progressBar != null;
            if (!progressBar) return;
            // 置于蜂群之上，弹窗打开时不被飞行层和悬停按钮遮住。
            progressBar.transform.SetAsLastSibling();
            rulesPanel.rectTransform.DOKill();
            rulesPanel.gameObject.SetActive(false);
            displayedProgress=round.CollectionProgress;
            flightStar.gameObject.SetActive(false);
            flyingToWord=-1;
            lastPercent=-1;
            if (!progressBar.GetComponent<EventTrigger>())
            {
                var click=new EventTrigger.Entry { eventID=EventTriggerType.PointerClick };
                click.callback.AddListener(_ =>
                {
                    if (rebuilding || held || pressedWord>=0) return;
                    var panel=rulesPanel.rectTransform;
                    panel.DOKill();
                    bool open=!rulesPanel.gameObject.activeSelf;
                    rulesPanel.gameObject.SetActive(open);
                    if (open)
                    {
                        panel.localScale=Vector3.one*.93f;
                        panel.DOScale(1,.18f).SetEase(Ease.OutBack).SetLink(panel.gameObject);
                    }
                });
                progressBar.gameObject.AddComponent<EventTrigger>().triggers.Add(click);
            }
            const int letters=BeeUnlockConfig.MinAvailableLetters;
            const int colors=BeeUnlockConfig.MinAvailableColors;
            float threshold=Mathf.Clamp01(BeeUnlockConfig.ProgressThreshold);
            string percent=(threshold*100).ToString("0.##")+"%";
            thresholdLabel.text=percent;
            float x=progressFill.anchoredPosition.x+TrackWidth*threshold;
            thresholdStar.rectTransform.anchoredPosition=new Vector2(x,0);
            // thresholdLabel.rectTransform.anchoredPosition=new Vector2(x+(threshold>.78f?-68:68),0);
            rulesText.text=$"<color=#B45B12>01</color>   当前可采集蜂巢少于 <color=#B45B12>{letters}</color> 个。\n"+
                $"<color=#B45B12>02</color>   当前可采集颜色少于 <color=#B45B12>{colors}</color> 种。\n"+
                $"<color=#B45B12>03</color>   当前激活单词整体采集进度达到 <color=#B45B12>{percent}</color>。\n"+
                $"<size=85%><color=#536D88>最低可采集字母数量为 {letters} 个。</color></size>";
        }

        private float TrackWidth => -2f*progressFill.anchoredPosition.x;

        private void UpdateProgress()
        {
            if (!progressBar) return;
            int id=round.PendingStarWord;
            float progress=round.CollectionProgress;
            if (id>=0) progress=Mathf.Max(progress,BeeUnlockConfig.ProgressThreshold);
            int percent=Mathf.FloorToInt(progress*100f);
            if (lastPercent!=percent)
            {
                lastPercent=percent;
                progressValue.text=percent+"%";
            }
            displayedProgress=id>=0 ? progress : Mathf.MoveTowards(displayedProgress,progress,Time.deltaTime*2.8f);
            float width=TrackWidth*displayedProgress;
            if (!Mathf.Approximately(width,progressFill.sizeDelta.x))
                progressFill.sizeDelta=new Vector2(width,progressFill.sizeDelta.y);
            if (id<0) return;
            if (!wordIce.TryGetValue(id,out var ice) || !ice)
            {
                FinishStar(id);
                return;
            }
            if (flyingToWord!=id)
            {
                flyingToWord=id;
                starTime=0;
                flightStar.gameObject.SetActive(true);
            }
            rulesPanel.gameObject.SetActive(false);
            starTime+=Time.deltaTime;
            float t=Mathf.Clamp01(starTime/FlightSeconds);
            float f=Mathf.SmoothStep(0,1,t);
            var rect=flightStar.rectTransform;
            var parent=rect.parent;
            Vector3 from=parent.InverseTransformPoint(thresholdStar.transform.position);
            Vector3 to=parent.InverseTransformPoint(ice.transform.position);
            float arc=Mathf.Sin(f*Mathf.PI);
            rect.localPosition=Vector3.Lerp(from,to,f)+new Vector3(to.x>from.x?58:-58,32)*arc;
            rect.localScale=Vector3.one*(.82f+.55f*arc);
            rect.localRotation=Quaternion.Euler(0,0,-360*f);
            if (t>=1) FinishStar(id);
        }

        private void FinishStar(int id)
        {
            flyingToWord=-1;
            flightStar.gameObject.SetActive(false);
            round.LandUnlockStar(id);
        }
    }
}
