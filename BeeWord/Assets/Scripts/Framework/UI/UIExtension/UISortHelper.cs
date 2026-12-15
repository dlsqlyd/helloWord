using System.Collections;
using System.Collections.Generic;
using SP.Base;
using UnityEngine;

namespace SP.Framework
{
    [DisallowMultipleComponent]
    public class UISortHelper : BaseSortingOrder
    {
        private Canvas uiCanvas;
        private int originOrder = -99999;
        private int uiOrder;

        private void Awake()
        {
            uiCanvas = transform.GetComponent<Canvas>();
            if (originOrder == -99999)
                originOrder = uiCanvas.sortingOrder;
        }

        internal override void SetSortingOrder(int uiOrder)
        {
            this.uiOrder = uiOrder;
            if (!uiCanvas)
            {
                Awake();
            }

            uiCanvas.sortingOrder = originOrder + uiOrder + (int)orderLevel;
        }

        public void SetUISortingOrder(int uiOrder)
        {
            this.uiOrder = uiOrder;
            if (!uiCanvas)
            {
                Awake();
            }

            uiCanvas.sortingOrder = originOrder + uiOrder + (int)orderLevel;
        }

        protected override void Refresh()
        {
            uiCanvas.sortingOrder = originOrder + uiOrder + (int)orderLevel;
        }
    }
}