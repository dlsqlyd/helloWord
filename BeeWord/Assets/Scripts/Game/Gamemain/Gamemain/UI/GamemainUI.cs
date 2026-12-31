using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public partial class GamemainUI : GamemainUIBase
    {
        [SerializeField] private RectTransform leftEntrance;
        [SerializeField] private RectTransform rightEntrance;
        [SerializeField, Min(1)] private int hoverLimit = BeeRound.InitialHoverLimit;
        [SerializeField, Min(.02f)] private float launchInterval = .075f;
        private int refreshVersion;
        private BeeRound round;
        private BeeWordGameData game;
        private readonly Dictionary<int,GamemainHiveObj> hives = new();
        private readonly Dictionary<int,HiveGridGraphic> grids = new();
        private readonly Dictionary<int,GamemainLetterObj> letters = new();
        private readonly Dictionary<int,GamemainGridObj> tiles = new();
        private readonly Dictionary<int,GamemainBeeObj> airborne = new();
        private readonly Dictionary<int,GamemainSlotObj> slots = new();
        private RectTransform[] columns;
        private AudioSource effects;
        private float tilePressedAt;
        private GamemainGridObj held;
        private readonly List<int> choices = new();
        private int preview = -1;
        private float nextLaunch, nextIdle;
        private bool rebuilding;
        private int shownAir = -1;
        public event Action LevelCompleted;

        private static void ClearChildren(Transform parent)
        {
            for (int i=parent.childCount-1;i>=0;i--)
            {
                var child=parent.GetChild(i);
                child.gameObject.SetActive(false);
                child.SetParent(null,false);
                Destroy(child.gameObject);
            }
        }

        private int boardScreenWidth, boardScreenHeight;

        private void FitBoard()
        {
            int width = Screen.width, height = Screen.height;
            if (!e_boardRtf || width <= 0 || height <= 0) return;
            if (width == boardScreenWidth && height == boardScreenHeight) return;
            boardScreenWidth = width;
            boardScreenHeight = height;
            const float designAspect = 1920f / 1080f;
            float scale = Mathf.Max(1f, (float)height / width / designAspect - 0f);
            e_boardRtf.localScale = new Vector3(scale, scale, 1f);
        }

        public override async void Refresh()
        {
            FitBoard();
            int request=++refreshVersion;
            rebuilding=true;
            CancelPreview();
            var manager=BeeGameManager.Instance;
            if (manager.Ready == null || manager.Ready.IsFaulted || manager.Ready.IsCanceled)
                manager.ParseLevelJson(manager.levelData?.levelId ?? 1);
            var loading=manager.Ready;
            try
            {
                await loading;
                if (!this || request!=refreshVersion || loading!=manager.Ready) return;
                StopAllCoroutines();
                game=manager.levelData;
                round=manager.Round;
                round.BaseLimit=Mathf.Max(1,hoverLimit);
                if (!effects)
                {
                    effects=gameObject.AddComponent<AudioSource>();
                    effects.playOnAwake=false;
                    effects.spatialBlend=0;
                }
                columns=new[]{e_colorGrid1Rtf,e_colorGrid2Rtf,e_colorGrid3Rtf,e_colorGrid4Rtf,e_colorGrid5Rtf,e_colorGrid6Rtf};
                alphaTargets.Clear();
                focusDirty=true;
                hives.Clear(); grids.Clear(); letters.Clear(); tiles.Clear(); airborne.Clear(); roamTargets.Clear(); slots.Clear();
                ClearChildren(e_boardRtf);
                ClearChildren(e_beeRtf);
                ClearChildren(e_letterRtf);
                ClearChildren(e_trayGo.transform);
                foreach (var col in columns) ClearChildren(col);
                e_beeRtf.SetAsLastSibling();
                manager.CreateHive(e_boardRtf);
                foreach (var view in e_boardRtf.GetComponentsInChildren<GamemainHiveObj>())
                {
                    hives.Add(view.HiveData.id,view);
                    grids.Add(view.HiveData.id,view.GetComponentInChildren<HiveGridGraphic>());
                }
                BuildTargets(null);
                SetupProgress();
                manager.CreateSlot(e_trayGo.transform);
                foreach (var slot in e_trayGo.GetComponentsInChildren<GamemainSlotObj>())
                {
                    slots.Add(slot.BeeSlotData.slotIndex,slot);
                    var tile=slot.gridRoot.GetComponentInChildren<GamemainGridObj>();
                    if (tile) tiles.Add(tile.ColorBatchData.batchId,tile);
                }
                for(int i=0;i<columns.Length;i++)
                {
                    manager.CreateGrid(columns[i],i+1);
                    foreach (var tile in columns[i].GetComponentsInChildren<GamemainGridObj>())
                    {
                        tiles.Add(tile.ColorBatchData.batchId,tile);
                        tile.eBtn.AddTouchEventListener((type,x,y)=>Touch(tile,type,x,y));
                    }
                }
                SetupRewardButtons();
                manager.CreateBee(e_beeRtf);
                shownAir=-1;
                RefreshCount();
                StartCoroutine(ResumeRound(request));
            }
            catch (Exception e) { Debug.LogException(e); }
        }

        private IEnumerator ResumeRound(int request)
        {
            yield return null;
            if (request!=refreshVersion) yield break;
            foreach (var view in e_beeRtf.GetComponentsInChildren<GamemainBeeObj>())
            {
                var b=view.BeeData;
                airborne[b.beeId]=view;
                view.transform.localScale=Vector3.one*.61f;
                view.PlayAction("fly");
                if (b.IsDone) FlyHome(view);
                else if (b.state==BeeState.Spinning) Roam(view);
                else if (b.state==BeeState.Harvesting) StartCoroutine(Collect(view));
                else if (b.state==BeeState.Flying)
                {
                    view.transform.position=slots[b.slotIndex].beeRoot.position;
                    FlyBee(view);
                }
            }
            foreach (var h in game.hives)
            {
                if (h.state==HiveState.Clearing) StartCoroutine(ClearHive(h));
                else if (h.state==HiveState.Removed && game.GetLetter(h.id).state==LetterState.Flying)
                    StartCoroutine(Deliver(h, e_boardRtf.TransformPoint(CellCenter(h))));
            }
            if (game.wordBar.isRefreshing) StartCoroutine(ReplaceWord());
            rebuilding=false;
        }

        private Vector3 CellCenter(Hive hive)
        {
            var cell=game.GetCell(hive.cellIds[hive.cellIds.Length/2]);
            return new Vector3(cell.posX,cell.posY);
        }

        private void RefreshCount()
        {
            if (shownAir==round.Airborne) return;
            shownAir=round.Airborne;
            e_countTxt.text=$"{shownAir}/{round.Limit}";
        }

        private void LateUpdate()
        {
            if (rebuilding || round==null || round!=BeeGameManager.Instance.Round) return;
            UpdateProgress();
            foreach (var slot in game.wordBar.slots)
                if (!slot.IsEmpty && wordIce.ContainsKey(slot.wordId) &&
                    round.Phase(slot.wordId)==TargetPhase.Collecting)
                    Thaw(slot.wordId);
            RefreshFocus();
        }

        private void Update()
        {
            FitBoard();
            if (round==null || rebuilding || round!=BeeGameManager.Instance.Round) return;
            if (round.BaseLimit!=Mathf.Max(1,hoverLimit))
            {
                round.BaseLimit=Mathf.Max(1,hoverLimit);
                shownAir=-1;
            }
            RefreshCount();
            ResumeStoppedFlights();
            if ((held && !round.HasSelection) || round.Complete || Time.time<nextLaunch) return;
            // 空中蜂重新锁定不消耗起飞间隔，满员时也可同时转向不同小格。
            foreach (var flying in airborne.Values)
            {
                if (!flying || !round.Claim(flying.BeeData)) continue;
                FlyBee(flying);
            }
            var bee=round.Dispatch(Time.time>=nextIdle);
            nextLaunch=Time.time+(bee==null ? .06f : launchInterval);
            if (bee==null) return;
            if (!airborne.TryGetValue(bee.beeId,out var view))
            {
                var slot=slots[bee.slotIndex];
                var tile=slot.gridRoot.GetComponentInChildren<GamemainGridObj>();
                var batch=tile.ColorBatchData;
                tile.e_numberTxt.text=batch.count.ToString();
                if (batch.count==0)
                {
                    tiles.Remove(batch.batchId);
                    tile.gameObject.SetActive(false);
                    Destroy(tile.gameObject);
                }
                view=BeeGameManager.Instance.Spawn<GamemainBeeObj>("bee",e_beeRtf);
                view.BeeData=bee;
                view.PlayAction("takeoff",1.3f);
                airborne.Add(bee.beeId,view);
                view.transform.position=slot.beeRoot.position;
                view.transform.localScale=Vector3.one*.24f;
                view.transform.DOScale(.61f,.18f).SetEase(Ease.OutBack).SetLink(view.gameObject);
            }
            if (bee.state==BeeState.Spinning)
            {
                nextIdle=Time.time+.38f;
                Roam(view);
            }
            else FlyBee(view);
            RefreshCount();
        }

        private void Touch(GamemainGridObj tile, UITouchEventType type, float x, float y)
        {
            if (rebuilding || round==null || round.Complete || game.wordBar.isRefreshing) return;
            var batch=tile.ColorBatchData;
            if (type==UITouchEventType.Down)
            {
                if (pressedWord>=0 || held || !batch.CanPress || game.slotQueue.IsFull) return;
                held=tile;
                tilePressedAt=Time.unscaledTime;
                round.Choices(batch.color,choices);
            }
            if (held!=tile) return;
            if (type==UITouchEventType.Down || type==UITouchEventType.Drag)
            {
                var rect=(RectTransform)tile.transform;
                var canvas=tile.e_bgImg.canvas;
                var camera=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rect,new Vector2(x,y),camera,out var local);
                float fraction=Mathf.InverseLerp(rect.rect.xMin,rect.rect.xMax,local.x);
                int selected=choices.Count==0?-1:choices[Mathf.Min((int)(fraction*choices.Count),choices.Count-1)];
                if (type==UITouchEventType.Down || selected!=preview)
                {
                    preview=selected;
                    ShowPreview(batch.color,preview);
                }
                return;
            }
            int choice=preview;
            CancelPreview();
            if (type!=UITouchEventType.UpInside || Time.unscaledTime-tilePressedAt>=WordHoldSeconds) return;
            if (!round.Commit(batch,choice)) return;
            MoveToSlot(tile);
        }

        private void CancelPreview()
        {
            EndWordHold();
            if (held) ShowPreview(held.ColorBatchData.color,-1);
            held=null;
            preview=-1;
            choices.Clear();
        }

        private void MoveToSlot(GamemainGridObj view)
        {
            ReleaseFocus(view);
            focusDirty=true;
            var batch=view.ColorBatchData;
            if (view.orbit) view.orbit.Show(false,batch.batchId);
            var col=columns[batch.column-1];
            var slot=slots[batch.slotIndex];
            view.eBtn.enabled=false;
            view.e_bgImg.raycastTarget=false;
            var rect=(RectTransform)view.transform;
            rect.SetParent(e_beeRtf,true);
            var end=e_beeRtf.InverseTransformPoint(slot.gridRoot.position);
            var request=refreshVersion;
            var seq=DOTween.Sequence().SetLink(view.gameObject,LinkBehaviour.KillOnDisable);
            seq.Append(rect.DOLocalMove(end,.24f).SetEase(Ease.OutCubic));
            seq.Join(rect.DOScale(.76f*e_trayGo.transform.localScale.x,.24f));
            seq.OnComplete(() =>
            {
                if (!this || request!=refreshVersion || !slot || !view) return;
                rect.SetParent(slot.gridRoot,false);
                rect.localScale=Vector3.one*.76f;
                rect.localPosition=Vector3.zero;
                game.slotQueue.MarkReady(batch.slotIndex);
            });
            // 布局组管理根节点，子图承担上移，避免布局系统覆盖动画坐标。
            LayoutRebuilder.ForceRebuildLayoutImmediate(col);
            for (int i=0;i<Mathf.Min(4,col.childCount);i++)
            {
                var next=col.GetChild(i).GetComponent<GamemainGridObj>();
                next.eBtn.enabled=i==0;
                next.e_bgImg.raycastTarget=i==0;
                SlideUp(next.e_bgImg.rectTransform,rect.rect.height);
                SlideUp(next.e_numberTxt.rectTransform,rect.rect.height);
            }
        }

        private static void SlideUp(RectTransform content,float height)
        {
            content.DOKill(true);
            content.localPosition+=Vector3.down*height;
            content.DOLocalMoveY(content.localPosition.y+height,.17f).SetEase(Ease.OutQuad).SetLink(content.gameObject);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) CancelPreview();
        }

        private void OnDisable()
        {
            ++refreshVersion;
            rebuilding=true;
            CancelPreview();
            StopAllCoroutines();
        }

        private void OnEnable()
        {
            if (round!=null && rebuilding) Refresh();
        }
    }
}
