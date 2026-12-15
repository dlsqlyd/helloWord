using UnityEngine;
using System.Collections.Generic;
using System;

namespace SP.Base
{
    public class RETime : MonoBehaviour
    {
        public static RETime Instance;

        private readonly Dictionary<int, Schedule> scheduleMap = new Dictionary<int, Schedule>();
        private readonly List<int> waitRemoveList = new List<int>();
        private readonly List<Schedule> waitScheduleList = new List<Schedule>();
        private readonly List<Schedule> scheduleCache = new List<Schedule>();
        private readonly List<Action> delayOneFrameList = new List<Action>(16);


        private readonly List<Schedule> bScheduleCache = new List<Schedule>();
        private readonly List<Schedule> bWaitScheduleList = new List<Schedule>();
        private readonly Dictionary<int, Schedule> bScheduleMap = new Dictionary<int, Schedule>();
        private readonly List<int> bWaitRemoveList = new List<int>();

        private int totalSId;
        private int totalNum;
        private bool dirty;
        private int updateFrame = -1;
        private int executeCount;

        public bool IsStopBattleSch = false;

        private void Awake()
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            UpdateDelayOneFrame();
            UpdateSchedule();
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

        private void UpdateSchedule()
        {
            if (totalNum > 0)
            {
                foreach (var item in scheduleMap)
                {
                    int sId = item.Key;
                    var value = item.Value;

                    if (value.needRemove)
                    {
                        continue;
                    }
                    value.tick += Time.deltaTime;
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
                if (!IsStopBattleSch)
                {
                    foreach (var item in bScheduleMap)
                    {
                        int sId = item.Key;
                        var value = item.Value;

                        if (value.needRemove)
                        {
                            continue;
                        }
                        value.tick += Time.deltaTime;
                        if (value.tick >= value.inter)
                        {
                            value.tick -= value.inter;
                            value.needRemove = true;
                            value.Callback?.Invoke();
                            if (!value.repeat)
                            {
                                UnBattleSchedule(sId);
                            }
                            else
                            {
                                value.needRemove = false;
                            }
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




                for (int i = 0; i < bWaitRemoveList.Count; i++)
                {
                    int sId = bWaitRemoveList[i];
                    if (bScheduleMap.TryGetValue(sId, out Schedule schedule))
                    {
                        schedule.Clear();
                        bScheduleCache.Add(schedule);
                        bScheduleMap.Remove(sId);
                        totalNum--;
                    }
                }
                bWaitRemoveList.Clear();

                for (int i = 0; i < bWaitScheduleList.Count; i++)
                {
                    var schedule = bWaitScheduleList[i];
                    bScheduleMap.Add(schedule.sId, schedule);
                    totalNum++;
                }
                bWaitScheduleList.Clear();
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
            if(sId <= 0)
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




        /// <summary>
        /// 启动一个定时器
        /// </summary>
        /// <param name="action">定时回调</param>
        /// <param name="inter">定时时间，填0为每帧执行</param>
        /// <param name="rep">是否重复执行</param>
        /// <returns>定时器id，大于0</returns>
        public int CreateBattleSchedule(Action action, float inter, bool rep = false)
        {
            totalSId++;
            Schedule schedule;
            if (bScheduleCache.Count > 0)
            {
                schedule = bScheduleCache[0];
                bScheduleCache.RemoveAt(0);
            }
            else
            {
                schedule = new Schedule();
            }
            schedule.sId = totalSId;
            schedule.inter = inter;
            schedule.Callback = action;
            schedule.repeat = rep;
            bWaitScheduleList.Add(schedule);
            dirty = true;
            return totalSId;
        }

        /// <summary>
        /// 关闭定时器
        /// </summary>
        /// <param name="sId">定时器id</param>
        public void UnBattleSchedule(int sId, bool IsRun = false)
        {
            if(sId <= 0)
                return;
            if (bScheduleMap.TryGetValue(sId, out Schedule schedule))
            {
                schedule.needRemove = true;
                schedule.waitRemove = true;
                if (IsRun)
                    schedule.Callback?.Invoke();
                bWaitRemoveList.Add(sId);
                dirty = true;
            }
            else
            {
                for (int i = 0; i < bWaitScheduleList.Count; i++)
                {
                    if (sId == bWaitScheduleList[i].sId)
                    {
                        if (IsRun)
                            bWaitScheduleList[i].Callback?.Invoke();
                        bWaitScheduleList.RemoveAt(i);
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
            bScheduleMap.Clear();
            bWaitRemoveList.Clear();
            bWaitScheduleList.Clear();
            totalSId = 0;
            totalNum = 0;
            dirty = false;
        }
    }
}