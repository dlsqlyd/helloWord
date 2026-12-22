using UnityEngine;
using UnityEngine.UI;
using SP.Framework;

namespace Slot.Game
{
    public class GamemainLetterObj : UIObject
    {
        public Image letter;
        public Letter LetterData;
        public Color Ink { get; private set; }
        private BeeSurface wave;
        private BeeSurface key;
        private BeeIceShell ice;
        private Image keyImage;
        private Vector3 normalScale;

        public void Bind(Hive hive, bool frozen)
        {
            Ink=letter.color;
            normalScale=transform.localScale;
            keyImage=transform.Find("e_key_img").GetComponent<Image>();
            key=keyImage.gameObject.AddComponent<BeeSurface>();
            wave=letter.gameObject.AddComponent<BeeSurface>();
            var shadow=letter.gameObject.AddComponent<Shadow>();
            shadow.effectColor=new Color(.06f,.18f,.32f,.64f);
            shadow.effectDistance=new Vector2(1,-2);
            if (!frozen) { SetProgress(hive); return; }
            letter.color=Color.white;
            keyImage.color=new Color(.38f,.72f,.96f);
            var shell=new GameObject("Ice",typeof(RectTransform),typeof(CanvasRenderer),typeof(BeeIceShell));
            shell.layer=gameObject.layer;
            ice=shell.GetComponent<BeeIceShell>();
            ice.raycastTarget=false;
            ice.rectTransform.SetParent(transform,false);
            ice.rectTransform.sizeDelta=keyImage.rectTransform.rect.size;
            ice.rectTransform.SetSiblingIndex(letter.transform.GetSiblingIndex());
        }

        public void Highlight(bool value)
        {
            transform.localScale=normalScale*(value?1.1f:1);
            keyImage.color=value ? new Color(1,.86f,.35f) : ice ? new Color(.38f,.72f,.96f) : Color.white;
        }

        public void Thaw(Hive hive)
        {
            if (!ice) return;
            ice.transform.SetAsLastSibling();
            ice.Break();
            ice=null;
            keyImage.color=Color.white;
            SetProgress(hive);
        }

        public void SetProgress(Hive hive)
        {
            wave.SetWater(Ink,1f-(float)hive.remainingCellCount/hive.cellIds.Length);
        }

        public void Dissolve(float value)
        {
            wave.Dissolve(value);
            key.Dissolve(value);
        }
    }
}
