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
        private bool locked;
        private Outline frostOutline;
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
            locked=true;
            keyImage.enabled=false;
            frostOutline=letter.gameObject.AddComponent<Outline>();
            frostOutline.effectColor=new Color(.015f,.12f,.35f,.92f);
            frostOutline.effectDistance=new Vector2(1.65f,-1.65f);
            shadow.effectColor=new Color(.015f,.12f,.35f,.95f);
        }

        public void Highlight(bool value)
        {
            transform.localScale=normalScale*(value?1.1f:1);
            keyImage.color=value ? new Color(1,.86f,.35f) : Color.white;
        }

        public void Thaw(Hive hive)
        {
            if (!locked) return;
            locked=false;
            if (frostOutline) Destroy(frostOutline);
            keyImage.enabled=true;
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
