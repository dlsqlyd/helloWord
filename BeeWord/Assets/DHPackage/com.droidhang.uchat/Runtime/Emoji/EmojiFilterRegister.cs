using TMPro;
using UnityEngine;

namespace DH.UChat
{
    public class EmojiFilterRegister : MonoBehaviour
    {
        private TMP_InputField inputField;

        void Start()
        {
            inputField = GetComponent<TMP_InputField>();

            if (inputField != null)
            {
                inputField.onValidateInput = OnValidateInput;
            }
        }

        private char OnValidateInput(string text, int charIndex, char addedChar)
        {
            string lastStr = text;
            char result = EmojiFilter.Validate(ref text, ref charIndex, addedChar);
            
            if (result == 0 && !lastStr.Equals(text))
            {
                inputField.SetTextWithoutNotify(text);
            }

            return result;
        }
    }
}
