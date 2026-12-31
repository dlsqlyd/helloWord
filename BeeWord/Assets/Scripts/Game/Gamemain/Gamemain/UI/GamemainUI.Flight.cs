using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        private void Roam(GamemainBeeObj view)
        {
            if (!view || view.BeeData.state!=BeeState.Spinning) return;
            var manager = PathNodeManager.Instance;
            var nodes = manager.GetPathByGroupID(1);
            var bounds = manager.Root as RectTransform;
            if (!bounds || nodes == null || nodes.Count == 0) return;

            // 随机起点遍历，避开脚下的路点和其他蜜蜂正在前往的终点。
            var from = bounds.InverseTransformPoint(view.transform.position);
            var first = Random.Range(0, nodes.Count);
            for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < nodes.Count; i++)
            {
                var node = nodes[(first+i)%nodes.Count];
                if (!node || !node.mActive || !node.isActiveAndEnabled) continue;
                var position = bounds.InverseTransformPoint(node.mPosition);
                float distance = Vector3.Distance(from, position);
                if (!bounds.rect.Contains(position) || distance < (pass == 0 ? 220f : 8f)) continue;
                if (pass == 0 && roamTargets.ContainsValue(node)) continue;
                float duration = Mathf.Clamp(distance / 560f, .55f, 2.6f);
                var request = refreshVersion;
                var bee = view.BeeData;
                if (!view.FlyTo(e_beeRtf, node.mPosition, duration, () =>
                {
                    if (!this || !isActiveAndEnabled || request != refreshVersion ||
                        !view || !view.isActiveAndEnabled || view.BeeData != bee ||
                        bee.state != BeeState.Spinning || round != BeeGameManager.Instance.Round) return;

                    // 到站立即转采集或续飞，途中仍由 Update 抢占巡游。
                    if ((!held || round.HasSelection) && round.Claim(bee))
                    {
                        FlyBee(view);
                    }
                    else Roam(view);
                }, roaming: true)) continue;
                if (!roamTargets.ContainsKey(bee.beeId)) view.PlayAction("fly");
                roamTargets[bee.beeId] = node;
                return;
            }
        }

        private readonly System.Collections.Generic.Dictionary<int,PathNode> roamTargets = new();
        private readonly System.Collections.Generic.List<GamemainBeeObj> stopped = new();
        private float nextMotionCheck;

        private void ResumeStoppedFlights()
        {
            if (Time.time < nextMotionCheck) return;
            nextMotionCheck = Time.time + .08f;
            stopped.Clear();
            foreach (var view in airborne.Values)
                if (view && view.isActiveAndEnabled && !view.InMotion) stopped.Add(view);

            // 归巢可能同步移除实例，不能直接在遍历 airborne 时执行。
            foreach (var view in stopped)
            {
                var bee = view.BeeData;
                if (bee.state == BeeState.Spinning) Roam(view);
                else if (bee.state == BeeState.Flying) FlyBee(view);
                else if (bee.IsDone) FlyHome(view);
            }
        }

        public bool FlyBee(GamemainBeeObj view, Action onArrival=null)
        {
            if (!view || view.BeeData==null || view.BeeData.state!=BeeState.Flying) return false;
            var bee=view.BeeData;
            var target=game.GetCell(bee.targetCellId);
            if (target==null || target.color!=bee.color) return false;
            if (roamTargets.Remove(bee.beeId)) view.PlayAction("fly");
            view.StopFlight();
            var request=refreshVersion;
            var distance=Vector2.Distance(e_boardRtf.InverseTransformPoint(view.transform.position),new Vector2(target.posX,target.posY));
            float duration=Mathf.Clamp(distance/990,.32f,1.18f);
            bool flying=view.FlyToCell(e_beeRtf,e_boardRtf,target,duration,()=>
            {
                if (!this || !view || request!=refreshVersion || !round.Arrive(bee)) return;
                if (onArrival!=null) onArrival();
                else StartCoroutine(Collect(view));
            });
            if (!flying)
            {
                // 临时缺少路点时不丢失已认领的小格。
                view.transform.position=e_boardRtf.TransformPoint(new Vector3(target.posX,target.posY));
                if (round.Arrive(bee)) StartCoroutine(Collect(view));
            }
            return flying;
        }

        private IEnumerator Collect(GamemainBeeObj view)
        {
            var bee=view.BeeData;
            var cell=game.GetCell(bee.targetCellId);
            var hive=game.GetHive(cell.hiveId);
            view.PlayAction("harvest",3.4f);
            view.transform.DOPunchScale(Vector3.one*-.1f,.15f,1).SetLink(view.gameObject);
            yield return new WaitForSeconds(.2f);
            if (!view || !round.Collect(bee)) yield break;
            UpdateWordHold(cell);
            FlyHome(view);
            grids[hive.id].SetVerticesDirty();
            if (letters.TryGetValue(hive.id,out var letter)) letter.SetProgress(hive);
            if (hive.state==HiveState.Clearing) StartCoroutine(ClearHive(hive));
        }

        internal bool FlyHome(GamemainBeeObj view)
        {
            if (!view) return false;
            var bee=view.BeeData;
            var session=round;
            var request=refreshVersion;
            var source=view.transform.position;
            var hole=leftEntrance && rightEntrance
                ? ((source-leftEntrance.position).sqrMagnitude <= (source-rightEntrance.position).sqrMagnitude
                    ? leftEntrance : rightEntrance) : null;
            if (hole && view.EnterHole(e_beeRtf,hole,()=>
            {
                if (!this || request!=refreshVersion) return;
                session.Entered(bee);
                airborne.Remove(bee.beeId);
                RefreshCount();
                BeeFeedback.Burst(e_beeRtf,hole.position,false);
                BeeFeedback.Pulse();
            })) return true;
            session.Entered(bee);
            airborne.Remove(bee.beeId);
            Destroy(view.gameObject);
            return false;
        }

        private IEnumerator ClearHive(Hive hive)
        {
            var view=hives[hive.id];
            var image=view.CenterLetter;
            view.CenterLetter=null;
            image.transform.SetParent(e_beeRtf,true);
            var face=grids[hive.id].transform.parent.GetComponent<Image>();
            yield return Deliver(hive,image.transform.position,image,face.gameObject.AddComponent<BeeSurface>());
        }

        private IEnumerator Deliver(Hive hive, Vector3 source, Image image=null, BeeSurface dissolve=null)
        {
            var target=letters[hive.id];
            // 恢复飞行中的关卡时原蜂巢已移除，才需要重新生成字母。
            if (!image) image=BeeGameManager.Instance.RestoreFlyingLetter(e_beeRtf,target.letter.sprite);
            image.color=target.Ink;
            image.transform.position=source;
            var start=image.transform.localPosition;
            var startScale=image.transform.localScale;
            var destination=target.letter.rectTransform;
            var end=e_beeRtf.InverseTransformPoint(destination.position);
            var control=(start+end)*.5f+new Vector3(start.x<0?82:-82,70);
            var endScale=e_beeRtf.InverseTransformVector(destination.TransformVector(Vector3.right)).magnitude
                *destination.rect.width/image.rectTransform.rect.width;
            float elapsed=0;
            while (elapsed<BeeWordConst.LetterFlyDuration || dissolve)
            {
                elapsed+=Time.deltaTime;
                if (dissolve)
                {
                    dissolve.Dissolve(Mathf.Clamp01(elapsed/BeeWordConst.HiveClearDuration));
                    if (elapsed>=BeeWordConst.HiveClearDuration)
                    {
                        if (!round.RemoveHive(hive)) { Destroy(image.gameObject); yield break; }
                        ReleaseFocus(hives[hive.id]);
                        Destroy(hives[hive.id].gameObject);
                        hives.Remove(hive.id);
                        grids.Remove(hive.id);
                        dissolve=null;
                    }
                }
                float t=Mathf.Clamp01(elapsed/BeeWordConst.LetterFlyDuration);
                float f=Mathf.SmoothStep(0,1,t);
                // 其他单词补位会重建顶部字母，跟随最新落点。
                target=letters[hive.id];
                destination=target.letter.rectTransform;
                end=e_beeRtf.InverseTransformPoint(destination.position);
                image.transform.localPosition=Vector3.Lerp(Vector3.Lerp(start,control,f),Vector3.Lerp(control,end,f),f);
                image.transform.localScale=Vector3.Lerp(startScale,Vector3.one*endScale,f)*(1+.32f*Mathf.Sin(t*Mathf.PI));
                yield return null;
            }
            Destroy(image.gameObject);
            target=letters[hive.id];
            target.transform.DOPunchScale(Vector3.one*.15f,.2f,2).SetLink(target.gameObject);
            if (round.Place(target.LetterData)) yield return ReplaceWord();
        }
    }
}
