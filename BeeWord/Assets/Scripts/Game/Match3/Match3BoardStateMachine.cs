using System;
using UnityEngine;

namespace Slot.Game.Match3
{
    // 三消棋盘运行状态
    internal enum Match3BoardState
    {
        Initializing,//正在初始化
        Stable,//等待玩家操作
        Swapping,//正在交换甜品
        Resolving,//正在处理消除
        Filling,//正在填充空位
        Shuffling,//正在处理死局
        GameOver,//游戏已经结束
        Invalid//棋盘配置无效
    }

    // 统一管理棋盘状态和合法迁移
    internal sealed class Match3BoardStateMachine
    {
        // 状态变化回调
        private readonly Action<Match3BoardState, Match3BoardState> _stateChanged;

        // 当前棋盘状态
        public Match3BoardState Current { get; private set; }

        // 当前是否处于不可继续运行的终态
        public bool IsTerminal => Current == Match3BoardState.GameOver || Current == Match3BoardState.Invalid;

        // 创建指定初始状态的棋盘状态机
        public Match3BoardStateMachine(Match3BoardState initialState, Action<Match3BoardState, Match3BoardState> stateChanged)
        {
            Current = initialState;
            _stateChanged = stateChanged;
        }

        // 判断当前是否处于指定状态
        public bool IsIn(Match3BoardState state)
        {
            return Current == state;
        }

        // 切换状态并统一触发状态变化副作用
        public bool ChangeTo(Match3BoardState nextState)
        {
            if (Current == nextState)
                return true;
            if (!CanTransition(Current, nextState))
            {
                Debug.LogError($"Match3非法状态迁移 {Current}->{nextState}");
                return false;
            }

            Match3BoardState previousState = Current;
            Current = nextState;
            _stateChanged?.Invoke(previousState, nextState);
            return true;
        }

        // 集中声明所有允许的棋盘状态迁移
        private bool CanTransition(Match3BoardState currentState, Match3BoardState nextState)
        {
            // 重开和终止允许从任意状态进入
            if (nextState == Match3BoardState.Initializing
                || nextState == Match3BoardState.GameOver
                || nextState == Match3BoardState.Invalid)
                return true;

            switch (currentState)
            {
                case Match3BoardState.Initializing:
                    return nextState == Match3BoardState.Stable
                           || nextState == Match3BoardState.Shuffling;
                case Match3BoardState.Stable:
                    return nextState == Match3BoardState.Swapping
                           || nextState == Match3BoardState.Resolving
                           || nextState == Match3BoardState.Filling
                           || nextState == Match3BoardState.Shuffling;
                case Match3BoardState.Swapping:
                    return nextState == Match3BoardState.Stable
                           || nextState == Match3BoardState.Resolving;
                case Match3BoardState.Resolving:
                    return nextState == Match3BoardState.Filling
                           || nextState == Match3BoardState.Stable
                           || nextState == Match3BoardState.Shuffling;
                case Match3BoardState.Filling:
                    return nextState == Match3BoardState.Resolving
                           || nextState == Match3BoardState.Stable
                           || nextState == Match3BoardState.Shuffling;
                case Match3BoardState.Shuffling:
                    return nextState == Match3BoardState.Stable;
                case Match3BoardState.GameOver:
                case Match3BoardState.Invalid:
                    return false;
                default:
                    return false;
            }
        }
    }
}
