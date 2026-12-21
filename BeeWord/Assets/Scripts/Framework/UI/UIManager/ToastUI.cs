using UnityEngine;
using TMPro;
using DG.Tweening;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;
using UnityEngine.UI;
using Slot.Game;
using System.Threading.Tasks;

namespace SP.Framework
{
    public class ToastUI : MonoBehaviour
    {
        public TextMeshProUGUI text;
        public ParticleSystem clickFx;
        public PowerObj powerObj;
        private Sequence seq;
        private RectTransform textTrans;
        private string powerObjPath = "prefabs/ui/power/power_obj.prefab";
        private void Awake()
        {
            textTrans = text.transform as RectTransform;
        }

        public async Task ShowPowerAsync(long power, BaseUI baseUI)
        {
            if (powerObj == null)
            {
                var powerGameObj = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(powerObjPath, this.transform, false);
                powerObj = powerGameObj.GetComponent<PowerObj>();
                powerObj.gameObject.SetActive(false);
            }
            powerObj.ShowPower(power, baseUI);
        }

        public async Task SetPowerAsync(long power)
        {
            if (powerObj == null)
            {
                var powerGameObj = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(powerObjPath, this.transform, false);
                powerObj = powerGameObj.GetComponent<PowerObj>();
                powerObj.gameObject.SetActive(false);
            }
            powerObj.SetPower(power);
        }

        public void ShowToast(string content)
        {
            if (!ReferenceEquals(null, seq))
            {
                seq.Kill();
                seq = null;
            }

            text.text = content;
            textTrans.anchoredPosition3D = new Vector3(0, 85, 0);
            text.alpha = 1;
            seq = DOTween.Sequence();
            seq.SetAutoKill(true);
            seq.SetLink(text.gameObject);
            var moveTween = textTrans.DOAnchorPos3DY(210, 0.8f);
            seq.Append(moveTween);
            var fadeTween = text.DOFade(0, 0.7f);
            seq.Append(fadeTween);
            seq.OnComplete(() =>
            {
                text.alpha = 0;
                seq = null;
            });
        }

        public void ShowClickFx(Vector2 mousePos)
        {
            if (!clickFx || !clickFx.gameObject.activeInHierarchy) return;
            var canvasRect = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    canvasRect, mousePos, ManagerCenter.UiMgr.uiCamera, out var point)) return;

            // Restart even when a previous burst is still playing.
            clickFx.transform.position = point;
            clickFx.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            clickFx.Play(true);
        }
    }
}