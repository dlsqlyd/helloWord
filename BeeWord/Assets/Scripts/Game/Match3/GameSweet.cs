using System.Collections;
using System.Collections.Generic;
using SP.Framework;
using UnityEngine;

/// <summary>
/// 游戏甜品道具  
/// 属性坐标，类型 
/// 调用 MoveSweet SweetColor DestroySweet 脚本
/// </summary>

namespace Slot.Game.Match3
{
public class GameSweet : UIObject
{
    // 当前列坐标
    private int x;
    // 当前行坐标
    private int y;
    // 拖动覆盖对象的横向偏移
    private float moveOffsetX;
    // 拖动覆盖对象的纵向偏移
    private float moveOffsetY;
    // 当前甜品类型
    private GameManager.SweetsType type;
    [HideInInspector]
    // 当前棋盘管理器
    public GameManager gameManagerScr;

    // 甜品移动组件
    private MoveSweet moveComponent;
    // 甜品英雄显示组件
    private SweetHero sweetHeroComponent;
    // 甜品销毁组件
    private DestroySweet destroySweetComponent;
    // 拖动坐标转换使用的父节点
    private RectTransform parentRectTransform;
    

    // 获取或更新甜品列坐标
    public int X
    {
        get
        {
            return x;
        }
        set
        {
            if (CanMove())
            {
                x = value;
            }
        }
    }
    // 获取或更新甜品行坐标
    public int Y
    {
        get
        {
            return y;
        }
        set
        {
            if (CanMove())
            {
                y = value;
            }
        }
    }
    // 获取当前甜品类型
    public GameManager.SweetsType GetSweetsType { get => type; }
    //获取move脚本
    public MoveSweet MoveComponent { get => moveComponent; }
    //获取SweetColor脚本
    public SweetHero SweetHeroComponent
    {
        get { return sweetHeroComponent; }
    }
    //获取清楚（摧毁）甜点脚本
    public DestroySweet DestroySweetComponent
    {
        get { return destroySweetComponent; }
    }

    // 切换甜品内容显示状态
    public void SetContentActive(bool isactive)
    {
        gameObject.SetActive(isactive);
    }

    // 按当前拖动偏移刷新覆盖对象位置
    public void RefreshPos(Vector2 screenPoint)
    {
        if (parentRectTransform != transform.parent)
            parentRectTransform = transform.parent as RectTransform;
        if (parentRectTransform == null)
            return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRectTransform,
                screenPoint,
                ManagerCenter.UiMgr.uiCamera,
                out Vector2 localPoint))
            return;
        Vector3 localpos = transform.localPosition;
        transform.localPosition = new Vector3(localPoint.x + moveOffsetX, localPoint.y + moveOffsetY, localpos.z);
    }
    
    // 记录拖动起点偏移并刷新覆盖对象位置
    public void RefreshPos(Vector3 realPos, Vector2 screenPoint)
    {
        if (parentRectTransform != transform.parent)
            parentRectTransform = transform.parent as RectTransform;
        if (parentRectTransform == null)
            return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRectTransform,
                screenPoint,
                ManagerCenter.UiMgr.uiCamera,
                out Vector2 localPoint))
            return;
        Vector3 localpos = transform.localPosition;
        transform.localPosition = new Vector3(localPoint.x, localPoint.y, localpos.z);
        moveOffsetX = realPos.x - transform.localPosition.x;
        moveOffsetY = realPos.y - transform.localPosition.y;
        realPos.z = 0;
        transform.localPosition = realPos;
    }
    /// <summary>
    /// 是否允许移动
    /// </summary>
    /// <returns></returns>
    public bool CanMove()
    {
        return MoveComponent != null
               && type != GameManager.SweetsType.Empty
               && (destroySweetComponent == null || !destroySweetComponent.IsClearing);
    }


    // 缓存甜品功能组件和父节点
    void Awake()
    {
        moveComponent = GetComponent<MoveSweet>();
        sweetHeroComponent = GetComponent<SweetHero>();
        destroySweetComponent = GetComponent<DestroySweet>();
        parentRectTransform = transform.parent as RectTransform;
    }

    // 初始化甜品坐标类型和棋盘引用
    public void Init(int x, int y, GameManager.SweetsType type)
    {
        this.x = x;
        this.y = y;
        this.type = type;
        this.gameManagerScr = GameManager.GetInstance;
        gameObject.transform.localScale = Vector3.one;
    }


    // private void OnMouseEnter()
    // {
    //     gameManagerScr.EnterdSweet(this);
    // }
    // private void OnMouseDown()
    // {
    //     gameManagerScr.PressedSweet(this);
    // }
    // private void OnMouseUp()
    // {
    //     //释放甜品 -- 交换甜品
    //     gameManagerScr.ReleaseSweet();
    // }

}
}
