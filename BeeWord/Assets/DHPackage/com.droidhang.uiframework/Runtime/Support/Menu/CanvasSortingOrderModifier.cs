using DHFramework;
using UnityEngine;

namespace DH.UIFramework
{
    [RequireComponent(typeof(Canvas))]
    public class CanvasSortingOrderModifier : MonoBehaviour,ISortingOrderModifier
    {
        private Canvas cachedCanvas;
        
        public void ApplyOrder(int order)
        {
            if (!cachedCanvas)
            {
                cachedCanvas = GetComponent<Canvas>();
                if (!cachedCanvas)
                {
                    throw new GameFrameworkException($"{nameof(CanvasSortingOrderModifier)} require Canvas component");
                }
            }


            cachedCanvas.sortingOrder = order;
        }
    }
}