using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using LitJson;
using UnityEngine;

namespace DH.Log
{
    public partial class ULogClient
    {
        internal class StatisticItem
        {
            public volatile int dropData;
            public volatile int dbFull;
            public volatile int sendFailed;
            public volatile int sendSuccess;
            public volatile int saveDbFailed;
            public volatile int readDbFailed;

            public void Reset()
            {
                dropData = 0;
                dbFull = 0;
                sendFailed = 0;
                sendSuccess = 0;
                saveDbFailed = 0;
                readDbFailed = 0;
            }
        }
        
        internal class StatisticData
        {
            private readonly ReaderWriterLockSlim m_lock = new ReaderWriterLockSlim();
            /// <summary>
            ///  public only for json serialization
            ///  don't directly modify it
            /// </summary>
            public StatisticItem deviceInfo = new StatisticItem();
            public StatisticItem sendInfo = new StatisticItem();
            public StatisticItem cacheSendInfo = new StatisticItem();
            public StatisticItem flexibleInfo = new StatisticItem();
            private volatile bool dirty;

            private StatisticItem GetStatisticItem(LogSendStrategy strategy)
            {
                switch (strategy)
                {
                    case LogSendStrategy.DeviceInit:
                        return deviceInfo;
                    
                    case LogSendStrategy.Send:
                        return sendInfo;
                    
                    case LogSendStrategy.CacheSend:
                        return cacheSendInfo;
                    
                    case LogSendStrategy.Flexible:
                        return flexibleInfo;
                    
                    default:
                        return flexibleInfo;
                }
            }

            public static StatisticData LoadStatisticDta()
            {
                var jsonData = PlayerPrefs.GetString(nameof(ULogClient));
                if (string.IsNullOrEmpty(jsonData))
                {
                    return new StatisticData();
                }

                try
                {
                    var obj = JsonMapper.ToObject<StatisticData>(jsonData);
                    return obj;
                }
#pragma warning disable CS0168
                catch (Exception e)
                {
                    return new StatisticData();
                }
#pragma warning restore CS0168
            }

            public void SaveStatisticData()
            {
                if (!dirty)
                {
                    return;
                }

                m_lock.EnterWriteLock();

                try
                {

                    dirty = false;
                    var jsonData = JsonMapper.ToJson(this);
                    PlayerPrefs.SetString(nameof(ULogClient), jsonData);
                    // 部分开发由于调用Save会造成卡顿，因此在Editor上不再Save
#if !UNITY_EDITOR
                    PlayerPrefs.Save();
#endif
                }
                finally
                {
                    m_lock.ExitWriteLock();
                }
            }
            
            #region Getter

            public int GetDropDataCount(LogSendStrategy strategy)
            {
                var statisticItem = GetStatisticItem(strategy);
                int count = statisticItem.dropData;
                return count;
            }
            
            public int GetDbFullCount(LogSendStrategy strategy)
            {
                var statisticItem = GetStatisticItem(strategy);
                int count = statisticItem.dbFull;
                return count;
            }
            
            public int GetSendFailedCount(LogSendStrategy strategy)
            {
                var statisticItem = GetStatisticItem(strategy);
                int count = statisticItem.sendFailed;
                return count;
            }
            
            public int GetSendSuccessCount(LogSendStrategy strategy)
            {
                var statisticItem = GetStatisticItem(strategy);
                int count = statisticItem.sendSuccess;
                return count;
            }
            
            public int GetSaveDbFailedCount(LogSendStrategy strategy)
            {
                var statisticItem = GetStatisticItem(strategy);
                int count = statisticItem.saveDbFailed;
                return count;
            }
            
            public int GetReadDbFailedCount(LogSendStrategy strategy)
            {
                var statisticItem = GetStatisticItem(strategy);
                int count = statisticItem.readDbFailed;
                return count;
            }

            #endregion
            
            #region Setter

            public void IncreaseDropDataCount(LogSendStrategy strategy,int value)
            {
                var statisticItem = GetStatisticItem(strategy);
                m_lock.EnterWriteLock();
                Interlocked.Add(ref statisticItem.dropData, value);
                dirty = true;
                m_lock.ExitWriteLock();
            }
            
            public void IncreaseDbFullCount(LogSendStrategy strategy,int value)
            {
                var statisticItem = GetStatisticItem(strategy);
                m_lock.EnterWriteLock();
                Interlocked.Add(ref statisticItem.dbFull, value);
                dirty = true;
                m_lock.ExitWriteLock();
            }
            
            public void IncreaseSendFailedCount(LogSendStrategy strategy,int value)
            {
                var statisticItem = GetStatisticItem(strategy);
                m_lock.EnterWriteLock();
                Interlocked.Add(ref statisticItem.sendFailed, value);
                dirty = true;
                m_lock.ExitWriteLock();
            }
            
            public void IncreaseSendSuccessCount(LogSendStrategy strategy,int value)
            {
                var statisticItem = GetStatisticItem(strategy);
                m_lock.EnterWriteLock();
                Interlocked.Add(ref statisticItem.sendSuccess, value);
                dirty = true;
                m_lock.ExitWriteLock();
            }
            
            public void IncreaseSaveDbFailedCount(LogSendStrategy strategy,int value)
            {
                var statisticItem = GetStatisticItem(strategy);
                m_lock.EnterWriteLock();
                Interlocked.Add(ref statisticItem.saveDbFailed, value);
                dirty = true;
                m_lock.ExitWriteLock();
            }
            
            public void IncreaseReadDbFailedCount(LogSendStrategy strategy,int value)
            {
                var statisticItem = GetStatisticItem(strategy);
                m_lock.EnterWriteLock();
                Interlocked.Add(ref statisticItem.readDbFailed, value);
                dirty = true;
                m_lock.ExitWriteLock();
            }

            #endregion

            public void Reset()
            {
                m_lock.EnterWriteLock();
                deviceInfo.Reset();
                sendInfo.Reset();
                cacheSendInfo.Reset();
                flexibleInfo.Reset();
                m_lock.ExitWriteLock();
            }
        }

        private void OnSaveStatisticData()
        {
            this.statisticData.SaveStatisticData();
            Debug("OnSaveStatisticData");
        }
    }
}
