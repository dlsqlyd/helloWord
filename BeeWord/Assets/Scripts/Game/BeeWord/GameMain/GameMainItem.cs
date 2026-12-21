using SP.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace Slot.Game
{
    public class GameMainItem : UIObject
    {
        public Image Face => GetComponentInChildren<Image>(true);
        public TextMeshProUGUI Label => GetComponentInChildren<TextMeshProUGUI>(true);
        public UIClickEvent Click => GetComponentInChildren<UIClickEvent>(true);
        public void SetFace(Sprite sprite) { if (Face) Face.sprite = sprite; }
        public void SetText(string text) { if (Label) Label.text = text; }
    }
}
