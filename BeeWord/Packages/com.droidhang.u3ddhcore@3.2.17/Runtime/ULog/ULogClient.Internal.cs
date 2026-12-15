using DHFramework;
using DHFramework.Json;
using Facebook.MiniJSON;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Assertions;

namespace DH.Log
{
#if !UNITY_WEBGL
    public partial class ULogClient : IThreadService
    {
        private static readonly int MaxSendingCacheCount = 10;


        /// <summary>
        ///  used in thread
        ///  do not modify it in unity main thread
        /// </summary>
        private readonly Dictionary<int, Strategy> LogConfigContainer = new Dictionary<int, Strategy>();
        private readonly ConcurrentQueue<TableEntity> SendingQueue = new ConcurrentQueue<TableEntity>();
        private readonly ConcurrentQueue<RequestIdentifier> CompletedTask = new ConcurrentQueue<RequestIdentifier>();

        /// <summary>
        ///  Delete data count when database full
        /// </summary>
        private readonly int DeleteDataCount = 1;

        private int unityThreadId;
        private int serviceThreadId;

        /// <summary>
        ///  represent database data count had initialized or not
        /// </summary>
        private volatile bool dbDataCountInit;

        private float saveTimer;

        public bool UpdateService()
        {
            if (!dbDataCountInit)
            {
                dbDataCountInit = true;
                serviceThreadId = Thread.CurrentThread.ManagedThreadId;
                InitializeDbDataCount();
            }
            
            bool result = SaveToDatabase(DeviceStrategy.PendingLogQueue,LogSendStrategy.DeviceInit);
            result |= SaveToDatabase(SendStrategy.PendingLogQueue,LogSendStrategy.Send);
            result |= SaveToDatabase(CacheSendStrategy.PendingLogQueue,LogSendStrategy.CacheSend);
            result |= SaveToDatabase(FlexibleStrategy.PendingLogQueue,LogSendStrategy.Flexible);
            
            //先出队列
            result |= OnPostDataCompleted();
            //再读取Log
            result |= ReadSendingLogs();
            Debug("Update service");
            return result;
        }

        /// <summary>
        ///  Send http request
        /// </summary>
        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            // post data BI server after ULogClient initialized by Game
            if (!initialized)
            {
                return;
            }

            saveTimer += realElapseSeconds;
            if (saveTimer > SaveStatiticDataRate)
            {
                saveTimer = 0;
                OnSaveStatisticData();
            }
            
            SendMessageToBi();
        }

        private void InitializeDbDataCount()
        {
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == serviceThreadId);
            
            foreach (var item in LogConfigContainer)
            {
                //查询每张表的数据条数
                item.Value.DBDataCount = GetTableCount(item.Value.TableName);
            }
        }

        /// <summary>
        ///  Run in unity main thread
        /// </summary>
        private void SendMessageToBi()
        {
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == unityThreadId);
            
            if (SendingQueue.Count == 0)
            {
                return;
            }

            // network unreachable ignore send data
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                return;
            }
            
            // data sending 
            if (!CheckHttpPostState())
            {
                return;
            }
            
            if (SendStrategy.CurrentEntity != null
                || CacheSendStrategy.CurrentEntity != null
                || FlexibleStrategy.CurrentEntity != null
                || DeviceStrategy.CurrentEntity != null)
            {
                return;
            }

            SendingQueue.TryPeek(out var entity);
            if (entity == null)
            {
                return;
            }
            
            var strategy = GetStrategy(entity.Category);
            var biDataEntity = BIDataEntity.CreateBIDataEntity(entity, InitInfo.GameCd);
            // create identifier data to identify sql data when post data completed
            RequestIdentifier identifier = new RequestIdentifier()
            {
                DbId =  entity.ID,
                Category =  entity.Category,
            };
            
            // cache current entity
            strategy.CurrentEntity = entity;
            // 反序列化发生错误，直接丢弃该数据
            if (biDataEntity == null)
            {
                statisticData.IncreaseDropDataCount((LogSendStrategy)entity.Category,1);
                OnWebRequestPostComplete(identifier);
                return;
            }

            var json = DHUtility.Json.ToJson(biDataEntity);
            if (entity.event_code == IpAddressRequest)
            {
                UnitySendMsgByHttpGet(strategy.Url,identifier,OnGetIpAddressComplete);
            }
            else
            {
                // post data to BI
                UnitySendMsgByHttpPost(strategy.Url, json, identifier, OnWebRequestPostComplete);
            }
        }
        
        /// <summary>
        /// 若返回值为false：该函数无需要处理的事务，线程可以挂起
        /// 若返回值为true：该函数还需要处理事务
        /// </summary>
        /// <returns></returns>
        private bool SaveToDatabase(ConcurrentQueue<string> pendingLogQueue,LogSendStrategy strategy)
        {
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == serviceThreadId);
            
            if (pendingLogQueue.Count == 0)
            {
                return false;
            }

            pendingLogQueue.TryDequeue(out var jsonData);
            if (jsonData == null)
            {
                return false;
            }

            var entity = CreateEntity(jsonData, strategy);
            if (entity != null)
            {
                UpdateLogToDb(entity);
            }

            return pendingLogQueue.Count != 0;
        }

        /// <summary>
        /// 若返回值为false：该函数无需要处理的事务，线程可以挂起
        /// 若返回值为true：该函数还需要处理事务
        /// </summary>
        /// <returns></returns>
        private bool ReadSendingLogs()
        {
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == serviceThreadId);
            
            if (!SendingQueue.IsEmpty)
            {
                return false;
            }
            
            // read send now table
            int index = 0;
            for (; index < (int) LogSendStrategy.Max; index++)
            {
                var strategy = GetStrategy(index);
                if (strategy == null)
                {
                    continue;
                }

                if (!ReadSendingLogs(index, strategy))
                {
                    break;
                }
            }

            // no valid entity in database
            if (SendingQueue.Count == 0)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        ///  false: cache queue full
        ///  true: 
        /// </summary>
        /// <param name="category"></param>
        /// <param name="strategy"></param>
        /// <returns></returns>
        private bool ReadSendingLogs(int category, Strategy strategy)
        {
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == serviceThreadId);
            
            if (SendingQueue.Count >= MaxSendingCacheCount)
            {
                return false;
            }

            // calculate data count we needed when query data from database
            int queryDataCount = MaxSendingCacheCount - SendingQueue.Count;
            
            // read multiple data from database
            string singleSql = $"SELECT * FROM {strategy.TableName} LIMIT 0,{queryDataCount}";
            var datas = DatabaseManager.Instance.ExecuteReader(singleSql,out int filedCount);
            int dataCount = filedCount == 0 ? 0 : datas.Count / filedCount;
            int dataQuerySuccess = 0;
            for (int index = 0; SendingQueue.Count < MaxSendingCacheCount && index < dataCount;index++)
            {
                // add offset to read the data properly
                var entity = GetTableEntity(datas,index*filedCount);
                entity.Category = category;
                SendingQueue.Enqueue(entity);
                dataQuerySuccess++;
            }
            
            // database contains valid log data
            // if current device info do not send success
            // we must send device info first
            if (dataQuerySuccess > 0 && category == (int)LogSendStrategy.DeviceInit)
            {
                return true;
            }

            return SendingQueue.Count < MaxSendingCacheCount;
        }

        private Strategy GetStrategy(int category)
        {
            if (LogConfigContainer.TryGetValue(category, out var item))
            {
                return item;
            }

            return null;
        }

        /// <summary>
        /// 缓存队列的数据更新到DB
        /// </summary>
        private int UpdateLogToDb(TableEntity entity)
        {
            // 检查是否需要过滤日志
            if (ignoreEventCodes.Contains(entity.event_code))
            {
                return 1;
            }

            var database = DatabaseManager.Instance;
            
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == serviceThreadId);
            var strategy = GetStrategy(entity.Category);
            if (strategy == null)
            {
                // unhandled category
                Error($"Unhandled entity category {entity.Category}");
                return -1;
            }

            // reach database queue count limited
            if (strategy.DBDataCount >= strategy.MaxDbDataCount)
            {
                // delete db data in head
                string deleteSql = database.CreateDeleteTopSql(DeleteDataCount, strategy.TableName, nameof(TableEntity.ID));
                //写入DB
                int deletedCount = database.ExecuteNoNQuery(deleteSql);
                if (deletedCount > 0)
                {
                    strategy.DBDataCount -= deletedCount;
                }
                
                statisticData.IncreaseDbFullCount((LogSendStrategy)entity.Category,1);
            }
            
            string sql = database.CreateAddSql(entity, strategy.TableName);
            if (string.IsNullOrEmpty(sql))
            {
                return 0;
            }
            
            //写入DB
            int result = database.ExecuteNoNQuery(sql);
            if (result > 0)
            {
                strategy.DBDataCount += result;
            }
            else
            {
                statisticData.IncreaseSaveDbFailedCount((LogSendStrategy)entity.Category,1);
            }

            return result;
        }

        private TableEntity GetTableEntity(List<object> dataList,int indexOffset = 0)
        {
            TableEntity tableEntity = new TableEntity();
            tableEntity.ID = Convert.ToInt64(dataList[indexOffset + 7]);
            tableEntity.event_code = dataList[indexOffset +0].ToString();
            tableEntity.event_type = dataList[indexOffset +1].ToString();
            tableEntity.event_name = dataList[indexOffset +2].ToString();
            tableEntity.game_cd = InitInfo.GameCd;;
            tableEntity.create_ts = dataList[indexOffset +4].ToString();
            var decodedEventValue = Uri.UnescapeDataString(dataList[indexOffset + 5].ToString());
            tableEntity.event_value = decodedEventValue;
            tableEntity.client_session_id = dataList[indexOffset +6].ToString();
            return tableEntity;
        }

        private void DeleteDataInSql(Strategy strategy, RequestIdentifier identifier)
        {
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == serviceThreadId);
            //此处删除需要修改删除方式，否则一直都是第一条数据
            int count = DatabaseManager.Instance.DeleteSql(identifier.DbId, strategy.TableName);
            // sync db data count with database
            if (count > 0)
            {
                strategy.DBDataCount -= count;
            }
        }

        /// <summary>
        /// Post成功回调
        ///  callback in Unity main thread
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="jsonData"></param>
        private void OnGetIpAddressComplete(RequestIdentifier identifier,string jsonData)
        {
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == unityThreadId);
            
            var strategy = GetStrategy(identifier.Category);
            var currentEntity = strategy.CurrentEntity;
            strategy.CurrentEntity = null;

           SendingQueue.TryPeek(out var entity);
           if (entity != currentEntity)
           {
               Error("Fetal error,Ip address request entity not on the top of sending queue");
               return;
           }
            
            // get ip address success
            if (identifier.ErrorCode == PostDataSuccess)
            {
                SendingQueue.TryDequeue(out entity);
                
                if (!string.IsNullOrEmpty(jsonData))
                {
                    var ipAddressDic = Json.Deserialize(jsonData) as Dictionary<string, object>;
                    var ipAddress = ipAddressDic.ReadValue<string>("ip");
                    PlayerPrefs.SetString("IPAddress", ipAddress);
                    InitInfo.DeviceInfo.ip = ipAddress;
                }


                SendDeviceInfoEntity();
            }
            else if(currentEntity.CurrentRetryCount == 0)
            {
                SendingQueue.TryDequeue(out entity);
                
                SendDeviceInfoEntity();
            }
            else
            {
                // retry send data 
                currentEntity.CurrentRetryCount--;
            }
        }
        
        /// <summary>
        /// Post成功回调
        ///  callback in Unity main thread
        /// </summary>
        /// <param name="identifier"></param>
        private void OnWebRequestPostComplete(RequestIdentifier identifier)
        {
#if !ULOG_SIM_NET
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == unityThreadId);
#endif
            
            CompletedTask.Enqueue(identifier);

            U3DDHCoreThread.Instance.eventSignal.Set();
        }

        private void RetrySendFlexibleLog(ref RequestIdentifier identifier, TableEntity entity)
        {
            //Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == unityThreadId);
            
            if (entity.Category != (int) LogSendStrategy.Flexible)
            {
                return;
            }

            if (identifier.ErrorCode == PostDataSuccess)
            {
                return;
            }

            if (entity.CurrentRetryCount <= 0)
            {
                // will delete data in the database 
                identifier.ForceDeleteSql = true;
                return;
            }
            
            entity.CurrentRetryCount--;
        }
        
        private bool OnPostDataCompleted()
        {
            Assert.IsTrue(Thread.CurrentThread.ManagedThreadId == serviceThreadId);
            
            if (CompletedTask.IsEmpty)
            {
                return false;
            }

            if (!CompletedTask.TryDequeue(out var identifier))
            {
                return true;
            }

            bool result = !CompletedTask.IsEmpty;
            Debug($"Bi response code {identifier.ErrorCode}");
            
            var strategy = GetStrategy(identifier.Category);
            // post data success
            if (identifier.ErrorCode == PostDataSuccess)
            {
                SendingQueue.TryDequeue(out var entity);
                Assert.IsTrue(entity.ID == identifier.DbId);
                statisticData.IncreaseSendSuccessCount((LogSendStrategy)identifier.Category,1);
                // delete record from database
                DeleteDataInSql(strategy,identifier);
                // release sending lock
                strategy.CurrentEntity = null;
                return result;
            }

            // connect with server success but error occured
            // directly drop data
            if (identifier.CheckIsInteralError())
            {
                SendingQueue.TryDequeue(out var entity);
                Assert.IsTrue(entity.ID == identifier.DbId);
                statisticData.IncreaseDropDataCount((LogSendStrategy)identifier.Category,1);
                DeleteDataInSql(strategy, identifier);
                // release sending lock
                strategy.CurrentEntity = null;
                return result;
            }

            SendingQueue.TryPeek(out var topEntity);
            
            statisticData.IncreaseSendFailedCount((LogSendStrategy)identifier.Category,1);
            
            RetrySendFlexibleLog(ref identifier,topEntity);

            if (identifier.ForceDeleteSql)
            {
                SendingQueue.TryDequeue(out var entity);
                Assert.IsTrue(entity.ID == identifier.DbId);
                statisticData.IncreaseDropDataCount((LogSendStrategy)identifier.Category,1);
                DeleteDataInSql(strategy, identifier);
            }
            
            // release sending lock
            strategy.CurrentEntity = null;
            
            return result;
        }
}
#endif
}