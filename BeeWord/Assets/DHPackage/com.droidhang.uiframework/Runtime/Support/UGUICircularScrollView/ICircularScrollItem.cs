using System;

public interface ICircularScrollItem
{
    public float ItemHeight { get; set; }
    public float ItemWidth { get; set; }
    public int CircularItemIdx { get; set; }
    public Action<int, float> OnItemSizeChangedCallback { get; set; }

    public void CalculateItemSize();
    public void OnBindCallback(int itemIndex);
}
