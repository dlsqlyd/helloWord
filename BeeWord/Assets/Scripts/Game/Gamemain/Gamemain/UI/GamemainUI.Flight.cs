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
            var t=view.transform;
            var marker=t.Find("Pollen");
            if (!marker)
            {
                var rgb=BeeColorRgb.Get(view.BeeData.color);
                var halo=BeeFeedback.ImageAt(t,"Pollen",new Vector2(22,22),new Color32(rgb.r,rgb.g,rgb.b,255));
                halo.transform.localPosition=new Vector3(0,-35,0);
                halo.transform.localRotation=Quaternion.Euler(0,0,45);
            }
            var destination=e_boardRtf.TransformPoint(new Vector3(Random.Range(-380,380),Random.Range(-335,345)));
            if (!view.FlyTo(e_beeRtf,destination,Random.Range(1.5f,2.6f),()=>Roam(view)))
                Debug.LogWarning("悬停蜜蜂没有可用路点");
        }

        public bool FlyBee(GamemainBeeObj view, Action onArrival=null)
        {
            if (!view || view.BeeData==null || view.BeeData.state!=BeeState.Flying) return false;
            var bee=view.BeeData;
            var target=game.GetCell(bee.targetCellId);
            if (target==null || target.color!=bee.color) return false;
            var marker=view.transform.Find("Pollen");
            if (marker)
            {
                Destroy(marker.gameObject);
                view.PlayAction("fly");
            }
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
            Vector3 source=view.transform.position;
            var face=grids[hive.id].transform.parent.GetComponent<Image>();
            var dissolve=face.gameObject.AddComponent<BeeSurface>();
            float elapsed=0;
            while (elapsed<BeeWordConst.HiveClearDuration)
            {
                elapsed+=Time.deltaTime;
                dissolve.Dissolve(Mathf.Clamp01(elapsed/BeeWordConst.HiveClearDuration));
                yield return null;
            }
            if (!round.RemoveHive(hive)) yield break;
            hives.Remove(hive.id);
            grids.Remove(hive.id);
            Destroy(view.gameObject);
            yield return Deliver(hive,source);
        }

        private IEnumerator Deliver(Hive hive, Vector3 source)
        {
            var target=letters[hive.id];
            var image=BeeFeedback.ImageAt(e_beeRtf,"LetterFlight",new Vector2(80,95),target.Ink,target.letter.sprite);
            image.transform.position=source;
            var start=image.transform.localPosition;
            var end=e_beeRtf.InverseTransformPoint(target.transform.position);
            var control=(start+end)*.5f+new Vector3(start.x<0?82:-82,70);
            float t=0;
            while (t<1)
            {
                t=Mathf.Clamp01(t+Time.deltaTime/BeeWordConst.LetterFlyDuration);
                float f=Mathf.SmoothStep(0,1,t);
                image.transform.localPosition=Vector3.Lerp(Vector3.Lerp(start,control,f),Vector3.Lerp(control,end,f),f);
                image.transform.localScale=Vector3.one*(.85f+.48f*Mathf.Sin(t*Mathf.PI));
                yield return null;
            }
            Destroy(image.gameObject);
            target.transform.DOPunchScale(Vector3.one*.15f,.2f,2).SetLink(target.gameObject);
            if (round.Place(target.LetterData)) yield return ReplaceWord();
        }
    }
}
