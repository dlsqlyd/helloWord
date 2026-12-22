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
        private Image ice;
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
            keyImage.color=new Color(.64f,.88f,1);
            ice=BeeFeedback.ImageAt(transform,"Ice",new Vector2(64,76),new Color(.68f,.93f,1,.3f),keyImage.sprite);
            for (int i=0;i<3;i++)
            {
                var line=BeeFeedback.ImageAt(ice.transform,"Glint",new Vector2(i==1?3:1.6f,i==0?41:18),
                    new Color(1,1,1,.74f));
                line.transform.localPosition=new Vector3(i==2?20:-19+i*4,i==2?-21:12+i*7);
                line.transform.localRotation=Quaternion.Euler(0,0,-34);
            }
        }

        public void Highlight(bool value)
        {
            transform.localScale=normalScale*(value?1.1f:1);
            keyImage.color=value ? new Color(1,.86f,.35f) : ice ? new Color(.64f,.88f,1) : Color.white;
        }

        public void Thaw(Hive hive,Transform root)
        {
            if (!ice) return;
            BeeFeedback.Burst(root,transform.position,true);
            Destroy(ice.gameObject);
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
