#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using TMPro;
using SP.Framework;

namespace Slot.Game
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    [DisallowMultipleComponent]
    public class UITitleObject : MonoBehaviour
    {
        private TextMeshProUGUI text;
        private string CurLanName;
        private float enPosY = 0;
        private void Awake()
        {
            // text = GetComponent<TextMeshProUGUI>();
            // text.OnPreRenderText += OnPreRenderText;
            // CurLanName = ManagerCenter.I18NMgr.CurLanguageName;
            // enPosY = transform.localPosition.y;
            // InitPos();
        }


        private void OnDestroy()
        {
            // text.OnPreRenderText -= OnPreRenderText;
        }

        private void OnPreRenderText(TMP_TextInfo t)
        {
            // string newLanName = ManagerCenter.I18NMgr.CurLanguageName;
            // // Debug.LogError($"OnPreRenderText [lastlan]:{CurLanName}  newlan: {newLanName} newtext = {text.text}");
            // if (newLanName == "en" && CurLanName != "en")
            // {
            //     //下移
            //     var pos = transform.localPosition;
            //     transform.localPosition = new Vector3(pos.x, enPosY - 24, pos.y);
            // }
            // else if (CurLanName == "en" && newLanName != "en")
            // {
            //     //还原
            //     var pos = transform.localPosition;
            //     transform.localPosition = new Vector3(pos.x, enPosY, pos.y);
            // }
            // CurLanName = newLanName;
        }

        private void InitPos()
        {
            // if (CurLanName == "en")
            // {
            //     //下移
            //     var pos = transform.localPosition;
            //     transform.localPosition = new Vector3(pos.x, enPosY - 24, pos.y);
            //     text.fontStyle = FontStyles.Bold;
            // }
            // else
            // {
            //     //还原
            //     var pos = transform.localPosition;
            //     transform.localPosition = new Vector3(pos.x, enPosY, pos.y);
            //     text.fontStyle = FontStyles.Normal;
            // }
        }

    }
}
#endif  // [disabled]
