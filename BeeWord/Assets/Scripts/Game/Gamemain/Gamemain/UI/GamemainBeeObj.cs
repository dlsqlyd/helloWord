using System;
using System.Collections.Generic;
using DG.Tweening;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class GamemainBeeObj : UIObject
    {
        public new Animator animation;
        [SerializeField] private AnimationClip shrinkClip;

        internal void PlayAction(string state, float speed = 1f)
        {
            if (!animation || !animation.isActiveAndEnabled) return;
            animation.speed = speed;
            animation.Play(state, 0, 0);
        }

        private const float FlightSpeedMultiplier = 1f / 3f;
        private Image body;
        private float facingAnchorX;

        private void FaceHorizontal(float dx)
        {
            if (!body) return;
            // 原图朝右，只镜像子图，保留起飞、采集和入洞的根节点缩放。
            var scale = body.transform.localScale;
            if ((dx < 0) == (scale.x < 0)) return;
            scale.x = -scale.x;
            body.transform.localScale = scale;
        }

        private void LateUpdate()
        {
            if (!InMotion) return;
            float x = transform.localPosition.x;
            float dx = x - facingAnchorX;
            // 累积水平位移，近乎竖直或曲线拐点附近保持当前朝向。
            if (Mathf.Abs(dx) < 1.5f) return;
            FaceHorizontal(dx);
            facingAnchorX = x;
        }
        private Bee bee;
        public Bee BeeData
        {
            get => bee;
            set
            {
                bee = value;
                if (bee != null)
                {
                    // 只染色蜜蜂主体，避免修改共享材质或悬停标记。
                    if (!body) body = transform.Find("e_bee_img").GetComponent<Image>();
                    var rgb = BeeColorRgb.Get(bee.color);
                    body.color = new Color32(rgb.r, rgb.g, rgb.b, 255);
                }
            }
        }

        internal bool InMotion => walker && walker.tween != null && walker.tween.IsActive() && walker.tween.IsPlaying();

        private void OnDisable() => StopFlight();

        public bool EnterHole(RectTransform flightRoot, RectTransform entrance, Action entered)
        {
            PlayAction("carry");
            Vector3 destination = entrance.position;
            var distance = flightRoot.InverseTransformPoint(transform.position) -
                           flightRoot.InverseTransformPoint(destination);
            float duration = Mathf.Clamp(distance.magnitude / 960f, .34f, 1.12f);
            if (!FlyTo(flightRoot, destination, duration, () => { entered(); Destroy(gameObject); }, 48f)) return false;
            if (distance.sqrMagnitude < .001f) return true;

            // 预制体已带 CanvasGroup；这里兜底防止旧 prefab 或运行时缺组件时报错。
            var opacity = GetComponent<CanvasGroup>();
            if (!opacity) opacity = gameObject.AddComponent<CanvasGroup>();
            opacity.blocksRaycasts = false;
            var scale = transform.localScale;
            var flight = walker.tween;
            float length = shrinkClip && shrinkClip.length > 0f ? shrinkClip.length : .24f;
            // 按飞行剩余时间采样，只改变整体大小，保留子节点朝向和携带动作。
            flight.OnUpdate(() =>
            {
                float remaining = flight.Duration(false) - flight.Elapsed(false);
                if (remaining >= length) return;
                float time = Mathf.Clamp(length - remaining, 0f, length);
                if (shrinkClip && shrinkClip.length > 0f)
                {
                    shrinkClip.SampleAnimation(gameObject, time);
                    transform.localScale = Vector3.Scale(scale, transform.localScale);
                }
                else transform.localScale = scale * Mathf.SmoothStep(1f, 0f, time / length);
            });
            return true;
        }
        private PathNodeWalker walker;

        // 起点使用蜜蜂当前世界坐标，落点可以来自任意 UI 父节点。
        public bool FlyTo(Transform flightRoot, Vector3 destination, float seconds, Action onArrival = null, float endRadius = 4f, bool roaming = false)
        {
            if (!flightRoot || !isActiveAndEnabled || seconds <= 0) return false;
            var manager = PathNodeManager.Instance;
            var bounds = manager.Root as RectTransform;
            if (!bounds) return false;
            Vector3 start = transform.position;
            if ((!roaming && !bounds.rect.Contains(bounds.InverseTransformPoint(start))) ||
                !bounds.rect.Contains(bounds.InverseTransformPoint(destination))) return false;
            var route = manager.FindPath(1, start, destination, varyRoute: true);
            if (route == null && !roaming) return false;
            // 图暂时断开时，仍沿短弧飞到选中的有效路点。
            route ??= new List<PathNode>();

            var from = flightRoot.InverseTransformPoint(start);
            var to = flightRoot.InverseTransformPoint(destination);
            var points = new List<Vector3>(route.Count + 2) { from };
            foreach (var node in route)
            {
                var p = flightRoot.InverseTransformPoint(node.mPosition);
                // 跳过起终点外侧的路点，避免起飞后折返或落地前冲过目标。
                if (Vector3.Dot(p - from, to - from) <= 0 || Vector3.Dot(p - to, from - to) <= 0) continue;
                if ((p - points[points.Count - 1]).sqrMagnitude > 16 && (p - to).sqrMagnitude > endRadius * endRadius)
                    points.Add(p);
            }
            if (points.Count == 1 && (to - from).sqrMagnitude > 1600)
            {
                var dir = to - from;
                points.Add((from + to) * .5f + new Vector3(-dir.y, dir.x, 0).normalized *
                    UnityEngine.Random.Range(-18f, 18f));
            }
            points.Add(to);
            if (!walker && !TryGetComponent(out walker)) walker = gameObject.AddComponent<PathNodeWalker>();
            walker.Stop();
            transform.SetParent(flightRoot, true);
            if ((from - to).sqrMagnitude < .001f)
            {
                transform.localPosition = to;
                if (roaming) return false;
                onArrival?.Invoke();
                return true;
            }

            facingAnchorX = from.x;
            Vector3 heading = points[1] - from;
            if (Mathf.Abs(heading.x) > .08f * heading.magnitude)
                FaceHorizontal(heading.x);
            walker.local = true;
            walker.timeValue = PathNodeWalker.TimeValue.time;
            walker.speed = seconds / FlightSpeedMultiplier;
            walker.pathMode = PathMode.Ignore;
            walker.easeType = roaming ? Ease.Linear : Ease.InOutSine;
            walker.StartMove(points.ToArray(), points.Count > 2 ? PathType.CatmullRom : PathType.Linear);
            var segment = walker.tween;
            segment.OnComplete(() =>
            {
                if (!this || !walker || walker.tween != segment) return;
                // 下一段可在同一帧启动，避免 Stop 再次 Kill 正在完成的 tween。
                walker.tween = null;
                transform.localPosition = to;
                onArrival?.Invoke();
            });
            return true;
        }

        public bool FlyToCell(Transform flightRoot, Transform board, Cell cell, float seconds, Action onArrival = null)
        {
            if (cell == null || !board) return false;
            return FlyTo(flightRoot, board.TransformPoint(new Vector3(cell.posX, cell.posY, 0)), seconds, onArrival);
        }

        public void StopFlight()
        {
            if (walker) walker.Stop();
        }
    }
}
