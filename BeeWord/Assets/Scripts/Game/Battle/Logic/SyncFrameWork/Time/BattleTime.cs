using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;

namespace BGame.Battle
{
    public class BattleTime
    {
        public static BattleTime Instance;

        private readonly Dictionary<int, Schedule> scheduleMap = new Dictionary<int, Schedule>();
        private readonly List<int> waitRemoveList = new List<int>();
        private readonly List<Schedule> waitScheduleList = new List<Schedule>();
        private readonly List<Schedule> scheduleCache = new List<Schedule>();
        private readonly List<Action> delayOneFrameList = new List<Action>(16);

        private int totalSId;
        private int totalNum;
        private bool dirty;
        private int updateFrame = -1;
        private int executeCount;

        public void Init()
        {
            Instance = this;
        }

        public void UpdateTime(float time)
        {
            UpdateDelayOneFrame();
            UpdateSchedule(time);
        }

        private void UpdateDelayOneFrame()
        {
            updateFrame = Time.frameCount;
            int totalCount = delayOneFrameList.Count;
            if (totalCount > 0)
            {
                int count = executeCount;
                executeCount = totalCount - count;
                if (executeCount < 0)
                {
                    executeCount = 0;
                }
                if (count > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        delayOneFrameList[i]();
                    }
                    delayOneFrameList.RemoveRange(0, count);
                }
            }
        }

        private void UpdateSchedule(float time)
        {
            if (totalNum > 0)
            {
                List<int> list = scheduleMap.Keys.ToList();
                list.Sort((a, b) =>
                {
                    return a.CompareTo(b);
                });
                for (int i = 0; i < list.Count; i++)
                {
                    int sId = list[i];
                    var value = scheduleMap[sId];

                    if (value.needRemove)
                    {
                        continue;
                    }
                    value.tick += time;
                    if (value.tick >= value.inter)
                    {
                        value.tick -= value.inter;
                        value.needRemove = true;
                        value.Callback?.Invoke();
                        if (!value.repeat)
                        {
                            UnSchedule(sId);
                        }
                        else
                        {
                            value.needRemove = false;
                        }
                    }
                }
            }

            if (dirty)
            {
                dirty = false;
                for (int i = 0; i < waitRemoveList.Count; i++)
                {
                    int sId = waitRemoveList[i];
                    if (scheduleMap.TryGetValue(sId, out Schedule schedule))
                    {
                        schedule.Clear();
                        scheduleCache.Add(schedule);
                        scheduleMap.Remove(sId);
                        totalNum--;
                    }
                }
                waitRemoveList.Clear();

                for (int i = 0; i < waitScheduleList.Count; i++)
                {
                    var schedule = waitScheduleList[i];
                    scheduleMap.Add(schedule.sId, schedule);
                    totalNum++;
                }
                waitScheduleList.Clear();
            }
        }

        /// <summary>
        /// 下一帧执行
        /// </summary>
        /// <param name="callback">下一帧回调</param>
        public void AddDelayOneFrame(Action callback)
        {
            if (Time.frameCount == updateFrame)
            {
                executeCount++;
            }
            delayOneFrameList.Add(callback);
        }

        /// <summary>
        /// 启动一个定时器
        /// </summary>
        /// <param name="action">定时回调</param>
        /// <param name="inter">定时时间，填0为每帧执行</param>
        /// <param name="rep">是否重复执行</param>
        /// <param name="isRightRun">是否立即执行</param>
        /// <returns>定时器id，大于0</returns>
        public int CreateScheduleNew(Action action, float inter, bool rep, bool isRightRun)
        {
            totalSId++;
            Schedule schedule;
            if (scheduleCache.Count > 0)
            {
                schedule = scheduleCache[0];
                scheduleCache.RemoveAt(0);
            }
            else
            {
                schedule = new Schedule();
            }
            schedule.sId = totalSId;
            schedule.inter = inter;
            schedule.Callback = action;
            schedule.repeat = rep;
            waitScheduleList.Add(schedule);
            dirty = true;
            if (isRightRun && rep)
                schedule.Callback?.Invoke();
            return totalSId;
        }

        /// <summary>
        /// 启动一个定时器
        /// </summary>
        /// <param name="action">定时回调</param>
        /// <param name="inter">定时时间，填0为每帧执行</param>
        /// <param name="rep">是否重复执行</param>
        /// <returns>定时器id，大于0</returns>
        public int CreateSchedule(Action action, float inter, bool rep = false)
        {
            totalSId++;
            Schedule schedule;
            if (scheduleCache.Count > 0)
            {
                schedule = scheduleCache[0];
                scheduleCache.RemoveAt(0);
            }
            else
            {
                schedule = new Schedule();
            }
            schedule.sId = totalSId;
            schedule.inter = inter;
            schedule.Callback = action;
            schedule.repeat = rep;
            waitScheduleList.Add(schedule);
            dirty = true;
            return totalSId;
        }

        /// <summary>
        /// 关闭定时器
        /// </summary>
        /// <param name="sId">定时器id</param>
        public void UnSchedule(int sId, bool IsRun = false)
        {
            if(sId < 0)
                return;
            if (scheduleMap.TryGetValue(sId, out Schedule schedule))
            {
                schedule.needRemove = true;
                schedule.waitRemove = true;
                if (IsRun)
                    schedule.Callback?.Invoke();
                waitRemoveList.Add(sId);
                dirty = true;
            }
            else
            {
                for (int i = 0; i < waitScheduleList.Count; i++)
                {
                    if (sId == waitScheduleList[i].sId)
                    {
                        if (IsRun)
                            waitScheduleList[i].Callback?.Invoke();
                        waitScheduleList.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        public void UnScheduleAll()
        {
            scheduleMap.Clear();
            waitRemoveList.Clear();
            waitScheduleList.Clear();
            delayOneFrameList.Clear();
            totalSId = 0;
            totalNum = 0;
            dirty = false;
        }
    }
}