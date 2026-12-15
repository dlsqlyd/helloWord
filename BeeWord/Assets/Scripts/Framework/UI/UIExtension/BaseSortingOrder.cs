using UnityEngine;

namespace SP.Framework
{
    public enum OrderLevel
    {
        LevelMinus10 = -10,
        LevelMinus9 = -9,
        LevelMinus8 = -8,
        LevelMinus7 = -7,
        LevelMinus6 = -6,
        LevelMinus5 = -5,
        LevelMinus4 = -5,
        LevelMinus3 = -3,
        LevelMinus2 = -2,
        LevelMinus1 = -1,
        Level0 = 0,
        Level1 = 10,
        Level2 = 20,
        Level3 = 30,
        Level4 = 40,
        Level5 = 50,
        Level6 = 60,
        Level7 = 70,
    }

    public abstract class BaseSortingOrder : MonoBehaviour
    {
        public OrderLevel orderLevel;

        internal abstract void SetSortingOrder(int uiOrder);

        protected virtual void Refresh() { }

        public void Refresh(OrderLevel orderLevel)
        {
            this.orderLevel = orderLevel;
            Refresh();
        }
    }
}
