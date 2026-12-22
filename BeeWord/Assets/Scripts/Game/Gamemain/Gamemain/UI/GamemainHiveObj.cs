//自动生成Base脚本

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	//大六边形
	public class GamemainHiveObj : UIObject
	{
        public Hive data;
        [SerializeField] internal Image CenterLetter;
        private HiveGridGraphic grid;
        private Coroutine transition;
        public Hive HiveData
        {
            get => data;
            set
            {
                if (data != null) data.CoveredChanged -= OnCoverChanged;
                data = value;
                if (data != null && isActiveAndEnabled) data.CoveredChanged += OnCoverChanged;
                ApplyCovered(data?.state == HiveState.Covered);
            }
        }

        private void OnEnable()
        {
            if (data == null) return;
            data.CoveredChanged -= OnCoverChanged;
            data.CoveredChanged += OnCoverChanged;
            Refresh();
        }

        private void OnDisable()
        {
            StopTransition();
            if (data != null) data.CoveredChanged -= OnCoverChanged;
        }

        public override void Refresh()
        {
            if (data != null) ApplyCovered(data.state == HiveState.Covered);
        }

        private void StopTransition()
        {
            if (transition != null) StopCoroutine(transition);
            transition = null;
        }

        private void OnCoverChanged(bool covered)
        {
            ApplyCovered(true);
            if (!covered) transition = StartCoroutine(Reveal());
        }

        private IEnumerator Reveal()
        {
            const float duration = .36f;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                var t = elapsed / duration;
                if (grid) grid.SetReveal(Mathf.SmoothStep(0, 1, t));
                SetLetterAlpha(Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.18f, 1, t)));
                yield return null;
            }
            if (grid) grid.SetReveal(1);
            SetLetterAlpha(1);
            transition = null;
        }

        private void SetLetterAlpha(float alpha)
        {
            if (!CenterLetter) return;
            var tint = CenterLetter.color;
            tint.a = alpha;
            CenterLetter.color = tint;
            CenterLetter.enabled = alpha > 0;
        }

        // 初次绑定或恢复界面直接显示当前状态。
        private void ApplyCovered(bool covered)
        {
            StopTransition();
            if (!grid) grid = GetComponentInChildren<HiveGridGraphic>(true);
            if (grid) grid.SetReveal(covered ? 0 : 1);
            SetLetterAlpha(covered ? 0 : 1);
        }
    }
}
