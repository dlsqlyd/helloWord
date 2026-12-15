using System.Collections.Generic;
using UnityEngine;

namespace DH.UIFramework
{
    public class SoringOrderGroup : MonoBehaviour
    {
        private List<ISortingOrderModifier> sortingOrderModifiers = new List<ISortingOrderModifier>();

        public void ApplySoringModifier(int order)
        {
            sortingOrderModifiers.Clear();
            GetComponentsInChildren<ISortingOrderModifier>(sortingOrderModifiers);
            
            foreach (var modifier in sortingOrderModifiers)
            {
                modifier.ApplyOrder(order);
            }
        }
    }
}