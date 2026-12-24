using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        private readonly Dictionary<int,BeeIceShell> wordIce = new();

        private const float WordHoldSeconds = .35f;
        private const float WordDimAlpha = .15f;
        private int pressedWord = -1;
        private int wordPointer;
        private readonly Dictionary<CanvasGroup,float> dimmedGroups = new();
        private readonly int[] wordColors = new int[BeeColorRgb.Count];

        // 与冰层使用相同的字距。整词共享一个命中区，跨字母移动不会取消长按。
        private void BindWordHold(Transform first, int id)
        {
            var hit = new GameObject("WordHold_"+id, typeof(RectTransform), typeof(Image), typeof(EventTrigger));
            hit.layer=first.gameObject.layer;
            var rect=(RectTransform)hit.transform;
            rect.SetParent(first,false);
            int count=game.GetWord(id).Length;
            rect.sizeDelta=new Vector2(count*64+8,80);
            rect.anchoredPosition=new Vector2((count-1)*32,0);
            var image=hit.GetComponent<Image>();
            image.color=Color.clear;
            image.raycastTarget=true;
            var trigger=hit.GetComponent<EventTrigger>();
            void Listen(EventTriggerType type, UnityEngine.Events.UnityAction<BaseEventData> callback)
            {
                var entry=new EventTrigger.Entry { eventID=type };
                entry.callback.AddListener(callback);
                trigger.triggers.Add(entry);
            }
            Listen(EventTriggerType.PointerDown, data =>
            {
                var pointer=(PointerEventData)data;
                if (pointer.button!=PointerEventData.InputButton.Left || rebuilding || held ||
                    pressedWord>=0 || game.wordBar.isRefreshing || round.Complete) return;
                pressedWord=id;
                wordPointer=pointer.pointerId;
                wordTimer=StartCoroutine(FocusAfterHold(id));
            });
            void Release(BaseEventData data)
            {
                if (pressedWord==id && ((PointerEventData)data).pointerId==wordPointer)
                    EndWordHold();
            }
            Listen(EventTriggerType.PointerUp,Release);
            Listen(EventTriggerType.PointerExit,Release);
            Listen(EventTriggerType.Cancel,_=>EndWordHold());
        }

        private Coroutine wordTimer;
        private IEnumerator FocusAfterHold(int id)
        {
            yield return new WaitForSecondsRealtime(WordHoldSeconds);
            wordTimer=null;
            if (pressedWord!=id) yield break;
            System.Array.Clear(wordColors,0,wordColors.Length);
            foreach (var pair in hives)
            {
                if (game.GetLetter(pair.Key).targetWordId!=id)
                {
                    DimForWord(pair.Value);
                    continue;
                }
                // 含被遮挡的字母，按仍需采集的字形色和背景色匹配。
                foreach (int cellId in pair.Value.HiveData.cellIds)
                {
                    var cell=game.GetCell(cellId);
                    if (cell.state!=CellState.Collected) wordColors[(int)cell.color]++;
                }
            }
            DimUnmatchedTiles();
        }

        private void UpdateWordHold(Cell cell)
        {
            if (pressedWord<0 || wordTimer!=null || game.GetLetter(cell.hiveId).targetWordId!=pressedWord) return;
            if (--wordColors[(int)cell.color]==0) DimUnmatchedTiles();
        }

        private void DimUnmatchedTiles()
        {
            // 当前列表露出两排半，并覆盖可能仍在上移动画中的下一排。
            foreach (var column in columns)
                for (int i=0;i<Mathf.Min(4,column.childCount);i++)
                {
                    var tile=column.GetChild(i).GetComponent<GamemainGridObj>();
                    if (tile && wordColors[(int)tile.ColorBatchData.color]==0) DimForWord(tile);
                }
        }

        private void DimForWord(Component view)
        {
            var group=view.GetComponent<CanvasGroup>();
            if (!group) group=view.gameObject.AddComponent<CanvasGroup>();
            if (dimmedGroups.ContainsKey(group)) return;
            dimmedGroups.Add(group,group.alpha);
            group.alpha=WordDimAlpha;
        }

        private void EndWordHold()
        {
            if (wordTimer!=null) StopCoroutine(wordTimer);
            wordTimer=null;
            pressedWord=-1;
            foreach (var pair in dimmedGroups)
                if (pair.Key) pair.Key.alpha=pair.Value;
            dimmedGroups.Clear();
        }

        private void BuildTargets(Dictionary<int,Vector3> previous)
        {
            e_subtitleTxt.enableAutoSizing=true;
            e_subtitleTxt.fontSizeMin=22;
            e_subtitleTxt.fontSizeMax=40;
            e_subtitleTxt.text=$"目标 {round.Completed}/{game.words.Count}";
            letters.Clear();
            var frozenBefore = previous == null ? null : new HashSet<int>(wordIce.Keys);
            wordIce.Clear();
            ClearChildren(e_letterRtf);
            BeeGameManager.Instance.CreateLetter(e_letterRtf);
            foreach (var view in e_letterRtf.GetComponentsInChildren<GamemainLetterObj>())
            {
                var l=view.LetterData;
                letters.Add(l.hiveId,view);
                if (l.targetIndex==0) BindWordHold(view.transform,l.targetWordId);
                // 补位时保留刚解冻的冰层一帧，由 LateUpdate 统一播放碎冰。
                bool frozen = round.Phase(l.targetWordId)==TargetPhase.Frozen ||
                    (frozenBefore != null && frozenBefore.Contains(l.targetWordId));
                view.Bind(game.GetHive(l.hiveId), frozen);
                if (l.targetIndex==0 && frozen)
                {
                    var shell=new GameObject("WordIce_"+l.targetWordId,typeof(RectTransform),typeof(CanvasRenderer),typeof(BeeIceShell));
                    shell.layer=e_letterRtf.gameObject.layer;
                    var ice=shell.GetComponent<BeeIceShell>();
                    ice.raycastTarget=false;
                    ice.rectTransform.SetParent(e_letterRtf,false);
                    int count=game.GetWord(l.targetWordId).Length;
                    ice.Attach(view.transform,count);
                    wordIce.Add(l.targetWordId,ice);
                }
                if (previous==null) continue;
                var t=view.transform;
                Vector3 end=t.localPosition;
                t.localPosition=previous.TryGetValue(l.hiveId,out var start) ? start : end+Vector3.right*1000;
                t.DOLocalMove(end,.32f).SetEase(Ease.OutCubic).SetLink(view.gameObject);
            }
        }

        private void ShowPreview(BeeColor color,int selected)
        {
            foreach (var pair in hives)
            {
                var view=pair.Value;
                bool lit=selected>=0 && game.GetLetter(pair.Key).targetWordId==selected &&
                    round.Accepts(view.HiveData,color);
                var group=view.GetComponent<CanvasGroup>();
                if (!group) group=view.gameObject.AddComponent<CanvasGroup>();
                group.alpha=selected<0 || lit ? 1f : .53f;
                view.transform.localScale=Vector3.one*(lit?1.045f:1);
                var edge=grids[pair.Key].transform.parent.GetComponent<Image>();
                edge.color=lit ? new Color(1,.85f,.3f) : Color.white;
            }
            foreach (var item in wordIce) item.Value.Highlight(item.Key==selected);
            foreach (var view in letters.Values) view.Highlight(view.LetterData.targetWordId==selected);
        }

        private void Thaw(int id)
        {
            if (wordIce.TryGetValue(id,out var shell))
            {
                wordIce.Remove(id);
                shell.Break();
            }
            foreach (var v in letters.Values)
                if (v.LetterData.targetWordId==id)
                    v.Thaw(game.GetHive(v.LetterData.hiveId));
            BeeFeedback.IceSound(effects);
        }

        private IEnumerator ReplaceWord()
        {
            CancelPreview();
            while (round.ReplacingWord>=0)
            {
                yield return DissolveWord(round.ReplacingWord);
                var previous=new Dictionary<int,Vector3>();
                foreach (var pair in letters) previous.Add(pair.Key,pair.Value.transform.localPosition);
                if (!round.Replace()) yield break;
                BuildTargets(previous);
            }
            if (round.Complete)
            {
                while (round.Airborne>0) yield return null;
                LevelCompleted?.Invoke();
            }
        }

        private IEnumerator DissolveWord(int id)
        {
            float elapsed=0;
            while (elapsed<.38f)
            {
                elapsed+=Time.deltaTime;
                foreach (var v in letters.Values)
                    if (v.LetterData.targetWordId==id)
                        v.Dissolve(Mathf.Clamp01(elapsed/.38f));
                yield return null;
            }
        }
    }
}
