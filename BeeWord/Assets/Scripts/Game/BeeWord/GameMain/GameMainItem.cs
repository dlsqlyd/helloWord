using SP.Framework;
using Slot.Game.BeeWord;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace Slot.Game
{
    public class GameMainItem : UIObject
    {
        [SerializeField] private Image tileImage;
        [SerializeField] private BeeColor tileColor;

        private void Awake()
        {
            if (tileImage) SetColor(tileColor);
        }

        public void SetColor(BeeColor color)
        {
            if (!tileImage) return;
            tileColor = color;
            var rgb = BeeColorRgb.Get(color);
            tileImage.color = new Color32(rgb.r, rgb.g, rgb.b, 255);
        }

        public Image Face => GetComponentInChildren<Image>(true);
        public TextMeshProUGUI Label => GetComponentInChildren<TextMeshProUGUI>(true);
        public UIClickEvent Click => GetComponentInChildren<UIClickEvent>(true);
        public void SetFace(Sprite sprite) { if (Face) Face.sprite = sprite; }
        public void SetText(string text) { if (Label) Label.text = text; }
    }
}
