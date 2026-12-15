using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Slot.Game.Match3
{
public class MoveSweet : MonoBehaviour
{

    // 当前甜品对象
    private GameSweet m_Sweet;
    //移动协程
    public Coroutine moveCoroutine;
    
    // 缓存当前甜品组件
    void Awake()
    {
        m_Sweet = GetComponent<GameSweet>();
    }

    /// <summary>
    /// 开始或者结束一个协程
    /// </summary>
    /// <param name="targetX">目标点x</param>
    /// <param name="targetY">目标点y</param>
    /// <param name="time">移动至目标点所需时间</param>
    public void Move(int targetX, int targetY, float time)
    {
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        if (time <= 0f)
        {
            m_Sweet.X = targetX;
            m_Sweet.Y = targetY;
            m_Sweet.transform.localPosition = m_Sweet.gameManagerScr.ChangePosVirtualToReal(targetX, targetY);
            moveCoroutine = null;
            return;
        }
        moveCoroutine = StartCoroutine(MoveCoroutine(targetX, targetY, time));
    }


    /// <summary>
    /// 甜品移动插值动画协程
    /// </summary>
    /// <param name="targetX"></param>
    /// <param name="targetY"></param>
    /// <param name="time"></param>
    /// <returns></returns>
    IEnumerator MoveCoroutine(int targetX, int targetY, float time)
    {
        // 棋盘输入在动画期间被状态机锁定 因此先提交逻辑坐标再播放表现
        m_Sweet.X = targetX;
        m_Sweet.Y = targetY;
        //实际坐标
        Vector3 endPos = m_Sweet.gameManagerScr.ChangePosVirtualToReal(targetX, targetY);
        Vector3 startPos = m_Sweet.transform.localPosition;
        //每帧移动一点
        for (float i = 0; i < time; i += Time.deltaTime)
        {
            m_Sweet.transform.localPosition = Vector3.Lerp(startPos, endPos, i / time);
            yield return null;
        }
        m_Sweet.transform.localPosition = endPos;
        moveCoroutine = null;
    }


}
}
