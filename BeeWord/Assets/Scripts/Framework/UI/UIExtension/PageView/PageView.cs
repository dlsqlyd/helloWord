using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System;
using SP.Framework;

public class PageView : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    public Action<int,RectTransform> OnPageChanged;
    public float Smooting = 4;      //滑动速度  
    public float Sensitivity = 0;
    public RectTransform ReuseItem;
    private bool stopMove = true; 
    private ScrollRect _scrollRect;                 
    private RectTransform _rectWidth;
     //滑动的起始坐标  
    private float targethorizontal = 0;            
    //是否拖拽结束  
    private bool isDrag = false;                    
    //求出每页的临界角，页索引从0开始，注意这个值是0-1
    private List<float> posList = new List<float>();
    public int CurrentIndex = -1; 
    private float startTime; 
    private float startDragHorizontal;
    private List<RectTransform> items = new List<RectTransform>();
    private int itemCount;
    #region 公有可以被调用的函数 
    /// <summary>
    /// 设置数量
    /// </summary> 
    public void SetCount(int count)
    {
        itemCount = count;
        foreach(var rtf in items)
        {
            rtf.gameObject.SetActive(false);
            //GameObject.Destroy(rtf.gameObject);
        } 
        //items.Clear();
        CalculateCount(itemCount);
        for(int i=0;i<itemCount;i++)
        {  
            RectTransform item = null;
            if(i < items.Count)
            {
                item = items[i]; 
            }
            else
            {
                item = GameObject.Instantiate(ReuseItem,ReuseItem.parent,false);
                items.Add(item);
            } 
            Vector2 pos = item.anchoredPosition;
            pos.x = i * _rectWidth.rect.width; 
            item.anchoredPosition = pos;
            item.gameObject.SetActive(true);
        } 
    }

    /// <summary>
    /// 切换到某个页
    /// </summary> 
    public void PageTo(int index,bool isForce = false)
    {
        if (index >= 0 && index < posList.Count)
        {
            _scrollRect.horizontalNormalizedPosition = posList[index];
            SetPageIndex(index,isForce);
        }
        else
        {
            Debug.LogWarning("页码不存在");
        }
    }

    public void Refresh()
    {
        SetPageIndex(CurrentIndex,true);
    }
    #endregion
    void Awake()
    {
        _scrollRect = transform.GetComponent<ScrollRect>();
        _rectWidth = GetComponent<RectTransform>();
        ReuseItem.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!isDrag && !stopMove)
        {
            startTime += Time.deltaTime;
            float t = startTime * Smooting;
            _scrollRect.horizontalNormalizedPosition = Mathf.Lerp(_scrollRect.horizontalNormalizedPosition, targethorizontal, t);
            if (t >= 1)
                stopMove = true;
        } 
    }

    private void SetPageIndex(int index,bool isForce = false)
    {
        if (CurrentIndex != index || isForce)
        {
            CurrentIndex = index;
            if (OnPageChanged != null)
                OnPageChanged(index,items[index]);
        }
    }
    

    public void OnBeginDrag(PointerEventData eventData)
    {
        //开始拖动
        isDrag = true; 
        startDragHorizontal = _scrollRect.horizontalNormalizedPosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        float posX = _scrollRect.horizontalNormalizedPosition;
        posX += ((posX - startDragHorizontal) * Sensitivity);
        posX = posX < 1 ? posX : 1;
        posX = posX > 0 ? posX : 0;
        int index = 0; 
        float offset = Mathf.Abs(posList[index] - posX); 
        for (int i = 1; i < posList.Count; i++)
        {
            float temp = Mathf.Abs(posList[i] - posX); 
            if (temp < offset)
            {
                index = i;
                offset = temp;
            } 
        } 
        SetPageIndex(index); 
        targethorizontal = posList[index]; //设置当前坐标，更新函数进行插值  
        isDrag = false;
        startTime = 0;
        stopMove = false;
    }

    /// <summary>
    /// 计算页面数量
    /// </summary>
    private void CalculateCount(int count)
    {
        float tempWidth = (((float)count) * _rectWidth.rect.width);
        _scrollRect.content.sizeDelta = new Vector2(tempWidth, _rectWidth.rect.height);
        posList.Clear();
        //计算未显示的长度
        float horizontalLength = _scrollRect.content.rect.width - _rectWidth.rect.width; 
        for (int i = 0; i < count; i++)
        {
            //分母为0特殊处理
            if(horizontalLength == 0)
                posList.Add(0); 
            else
                posList.Add(_rectWidth.rect.width * i/horizontalLength); 
        }
    }
}
