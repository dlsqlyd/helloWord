using System.Collections;
using System.Collections.Generic;
using DH.Tests.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace DH.Tests.Runtime
{
    public class LoginPropertyName : MonoBehaviour
    {
        public InputField ItemName;
        public InputField ItemValue;
        internal ULoginTest owner;

        // Start is called before the first frame update
        void Start()
        {

        }

        public void AddNewItem()
        {
            owner.AddNewPropertyItem();
        }

        public void RemoveThisItem()
        {
            owner.RemovePropertyItem(this);
        }

    }
}