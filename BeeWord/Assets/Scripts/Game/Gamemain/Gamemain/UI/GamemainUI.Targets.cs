using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        private readonly Dictionary<int,BeeIceShell> wordIce = new();

        private void BuildTargets(Dictionary<int,Vector3> previous)
        {
            e_subtitleTxt.enableAutoSizing=true;
            e_subtitleTxt.fontSizeMin=22;
            e_subtitleTxt.fontSizeMax=40;
            e_subtitleTxt.text=$"目标 {round.Completed}/{game.words.Count}";
            letters.Clear();
            wordIce.Clear();
            ClearChildren(e_letterRtf);
            BeeGameManager.Instance.CreateLetter(e_letterRtf);
            foreach (var view in e_letterRtf.GetComponentsInChildren<GamemainLetterObj>())
            {
                var l=view.LetterData;
                letters.Add(l.hiveId,view);
                view.Bind(game.GetHive(l.hiveId), round.Phase(l.targetWordId)==TargetPhase.Frozen);
                if (l.targetIndex==0 && round.Phase(l.targetWordId)==TargetPhase.Frozen)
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

        private void Thaw()
        {
            if (round.Active<0) return;
            if (wordIce.TryGetValue(round.Active,out var shell))
            {
                wordIce.Remove(round.Active);
                shell.Break();
            }
            foreach (var v in letters.Values)
                if (v.LetterData.targetWordId==round.Active)
                    v.Thaw(game.GetHive(v.LetterData.hiveId));
            BeeFeedback.IceSound(effects);
        }

        private IEnumerator ReplaceWord()
        {
            CancelPreview();
            int id=round.Active;
            float elapsed=0;
            while (elapsed<.38f)
            {
                elapsed+=Time.deltaTime;
                foreach (var v in letters.Values)
                    if (v.LetterData.targetWordId==id)
                        v.Dissolve(Mathf.Clamp01(elapsed/.38f));
                yield return null;
            }
            var previous=new Dictionary<int,Vector3>();
            foreach (var pair in letters) previous.Add(pair.Key,pair.Value.transform.localPosition);
            if (!round.Replace()) yield break;
            BuildTargets(previous);
            if (round.Complete)
            {
                while (round.Airborne>0) yield return null;
                LevelCompleted?.Invoke();
            }
        }
    }
}
