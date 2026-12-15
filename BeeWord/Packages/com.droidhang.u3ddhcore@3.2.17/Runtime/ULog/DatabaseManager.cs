#if !UNITY_WEBGL
using System.Data;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DH.Log;
using DHFramework;
using Mono.Data.Sqlite;
using UnityEngine;
#endif
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace DH.Log
{
    /// <summary>
    /// sql操作封装
    /// </summary>
    internal class DatabaseManager
    {
        #region Instance
        
        public static DatabaseManager Instance
        {
            get { return Nested.instance; }
        }

        private DatabaseManager()
        {
            
        }
        
        private class Nested
        {
            internal static readonly DatabaseManager instance = new DatabaseManager();
            
            static Nested()
            {
                
            }
        }
        
        #endregion
        
        internal enum TicksType
        {
            S, //秒
            MS, //毫秒
            NS //纳秒
        }

#if !UNITY_WEBGL
        //数据库存放路径
#if UNITY_EDITOR
        private string DBPath = System.IO.Path.Combine($"{Application.persistentDataPath}/DHLog.db");
#elif UNITY_STANDALONE_WIN
        private string DBPath = System.IO.Path.Combine($"{DHUtility.Path.GetRegularPath(AppDomain.CurrentDomain.BaseDirectory)}/DHLog.db");
#else
        private string DBPath = System.IO.Path.Combine($"{Application.persistentDataPath}/DHLog.db");
#endif
        private string DBConStr = @"Data Source = {0};Pooling = true;"; //Pooling = true;FailIfMissing = false

        //数据库连接
        private SqliteConnection DBConnection;
        //数据库命令
        private SqliteCommand DBCommand;
        //数据库读取
        private SqliteDataReader Reader;
        
        
        private StringBuilder TableFiledName = new StringBuilder();
        private StringBuilder TableFiledValue = new StringBuilder();

        private List<object> ObjDataList = new List<object>();
        // cache filed count
        private int filedCount;
        private List<string> Col = new List<string>();
        private List<string> ColType = new List<string>();
        
        /// <summary>
        /// 初始化建表建库
        /// </summary>
        internal void Initialize()
        {
            ULogClient.Debug($"DBManager init path is->{Application.persistentDataPath},DBPath is->{DBPath}");
            //文件夹检测和创建
#if UNITY_EDITOR
            if (!Directory.Exists(Application.streamingAssetsPath))
            {
                Directory.CreateDirectory(Application.streamingAssetsPath);
            }
            if (!Directory.Exists(Application.persistentDataPath))
            {
                Directory.CreateDirectory(Application.persistentDataPath);
            }
#endif

            
            //DB检测和创建
            if (!File.Exists(DBPath))
            {
                GetDBPathFile();
            }
            //版本号变更会删除文件重新创建
            else if (false)
            {
                // 测试代码，后续功能使用
#pragma warning disable CS0162
                //删除老数据库文件
                File.Delete(DBPath);
                //重新创建数据库
                GetDBPathFile();
#pragma warning restore CS0162
            }else
            {
                //检测是否有表以及是否完整
                if (TableExists())
                {
                    ULogClient.Debug("DB have table is completed}");
                }
                else
                {
                    //删除老数据库文件
                    File.Delete(DBPath);
                    //重新创建数据库
                    GetDBPathFile();
                }
                //检测数据库是否损坏
            }
        }
        
        /// <summary>
        /// 检测表是否存在以及完整
        /// </summary>
        /// <returns></returns>
        internal bool TableExists()
        {
            object count = 0;
            SqliteDataReader reader = null;
            string sql = "SELECT COUNT(*) AS cnt FROM sqlite_master WHERE type = 'table'";
            reader = ExecuteSearch(sql);
            //如果有表
            if (reader != null)
            {
                while (reader.Read())
                {
                    count = reader.GetValue(0);
                }
                int tableCount = Enum.GetValues(typeof(LogSendStrategy)).Length - 1;
                //且完整，才会返回真
                return Convert.ToInt32(count) == tableCount;
            }
            //否则重建库
            return false;
        }
        
        /// <summary>
        /// 关闭数据库连接
        /// </summary>
        internal void Release()
        {
            DBCommand?.Dispose();
            DBCommand = null;
            Reader?.Dispose();
            Reader = null;
            DBConnection?.Dispose();
            DBConnection = null;
            ULogClient.Debug("DataBase close success");
        }

        /// <summary>
        /// 删除Sql构造(根据时间戳ID删除最早的一条)
        /// </summary>
        /// <param name="sqlModel">表类</param>
        /// <typeparam name="T">表模板</typeparam>
        /// <returns>构造好的删除Sql语句</returns>
        internal string DeleteSql<T>(T sqlModel,string tableName) where T : BaseModel
        {
            //{0}表名 {1}要删除的键值和值 {2}对应的键值值 根据主键时间戳，排序后删除最早的，如要删除最晚的把ASC改为DESC即可
            string baseDelete =
                "DELETE FROM \"{0}\" WHERE {1} IN (SELECT {1} FROM {0} ORDER BY {1} ASC LIMIT 0,1)";
            
            //string baseDelete =
                //"DELETE FROM \"{0}\" WHERE {1} IN (SELECT {1} FROM {0} ORDER BY {1} DESC LIMIT 1)";
            
            Type modelType = sqlModel.GetType();
            //string[] arrStr = modelType.Name.Split(new char[] {'.'});
            //表名获取
            //string tableName = arrStr[arrStr.Length - 1];
            FieldInfo[] pPoints = GetEntityProperties(modelType);
            FieldInfo item = null;
            for (int i = 0; i < pPoints.Length; i++)
            {
                item = pPoints[i];
                //Debug.Log($"item.Name is->{item.Name}");
                if (item.Name.Equals("ID"))
                {
                    return string.Format(baseDelete, tableName, item.Name, $"\"{item.Name}\"");
                }
            }

            return string.Empty;
        }

        internal int DeleteSql(long id, string tableName)
        {
            var sql = CreateDeleteSql(id, tableName);
            return ExecuteNoNQuery(sql);
        }

        /// <summary>
        /// 更新sql构造
        /// </summary>
        /// <param name="sqlModel">原表</param>
        /// <param name="sqlChangeModel">更新表</param>
        /// <typeparam name="T">表模板</typeparam>
        /// <returns></returns>
        // internal string UpdateSql<T>(T sqlModel, T sqlChangeModel) where T : BaseModel
        // {
        //     //string sql = "UPDATE "Send" SET "ID" = '1616746535', "event_code" = '2100210013', "event_type" = 'error', "event_name" = 'fb_login', "event_value" = 'testvalue1616746535' WHERE "ID" = '1616746536';"
        //     string baseUpdate =
        //         "UPDATE \"{0}\" SET {1} WHERE {2} IN (SELECT {3} FROM {0} ORDER BY {3} ASC LIMIT 1)";
        //     Type modelType = sqlModel.GetType();
        //     Type modelChangeType = sqlChangeModel.GetType();
        //     string[] arrStr = modelType.Name.Split(new char[] {'.'});
        //     string tableName = arrStr[arrStr.Length - 1];
        //     PropertyInfo[] pPoints = GetEntityProperties(modelType);
        //     PropertyInfo item = null;
        //     PropertyInfo changeItem = null;
        //     string itemValue = string.Empty;
        //     string itemChangeValue = string.Empty;
        //     StringBuilder updateSet = new StringBuilder();
        //     for (int i = 0; i != pPoints.Length; i++)
        //     {
        //         item = pPoints[i];
        //         changeItem = modelChangeType.GetProperty(item.Name);
        //         itemValue = item.GetValue(sqlModel, null).ToString();
        //         itemChangeValue = changeItem.GetValue(sqlChangeModel, null).ToString();
        //         if (!itemValue.Equals(itemChangeValue))
        //         {
        //             //此处最后一个参数的时候需要不加逗号
        //             if (i == pPoints.Length - 1)
        //             {
        //                 updateSet.Append($"\"{item.Name}\" = \'{itemChangeValue}\'");
        //             }
        //             else
        //             {
        //                 updateSet.Append($"\"{item.Name}\" = \'{itemChangeValue}\',");
        //             }
        //         }
        //     }
        //
        //     string updateSql = string.Empty;
        //     if (updateSet.Length > 0)
        //     {
        //         updateSql = string.Format(baseUpdate, tableName,
        //             updateSet, "ID", "ID");
        //         return updateSql;
        //     }
        //
        //     return updateSql;
        // }

        public SqliteDataReader CreateTable(TableEntity tableMode,string tableName)
        {
            Type tableType = tableMode.GetType();
            //string[] arrStr = tableType.Name.Split(new char[] {'.'});
            //表名获取
            //string tableName = arrStr[arrStr.Length - 1];
            FieldInfo[] pPoints = GetEntityProperties(tableType);
            FieldInfo item = null;
            
            Col?.Clear();
            ColType?.Clear();
            
            for (int i = 0; i < pPoints.Length; i++)
            {
                item = pPoints[i];
                Col.Add(item.Name);
                //和数据库属性对接
                if (item.FieldType == typeof(string))
                {
                    ColType.Add("VARCHAR");
                }
                else if (item.FieldType == typeof(int))
                {
                    ColType.Add("INTEGER");
                }
                else if (item.FieldType == typeof(long))
                {
                    ColType.Add("INTEGER");
                }
            }
            
            // string tableSql = "
            // CREATE TABLE Send  
            // (  
            //     ID INTEGER NOT NULL,  
            //     event_code VARCHAR NOT NULL,  
            //     event_type VARCHAR NOT NULL,  
            //     event_name VARCHAR NOT NULL,
            //     game_cd VARCHAR NOT NULL,
            //     create_ts VARCHAR NOT NULL,  
            //     event_value VARCHAR,
            //     uuid VARCHAR NOT NULL,
            //     CONSTRAINT ID_PK PRIMARY KEY (ID)  
            // ); ";
            
            
            //拼接创表Sql
            string sql = "CREATE TABLE " + tableName + " (" + Col[0] + " " + ColType[0] + " NOT NULL";
            
            if (Col.Count != ColType.Count)
            {
                throw new SqliteException("columns.Length != colType.Length");
            }
            for (int i = 1; i < Col.Count; ++i)
            {
                //event_value可为空
                if (Col[i].Equals("event_value"))
                {
                    sql += ", " + Col[i] + " " + ColType[i];
                }
                else
                {
                    sql += ", " + Col[i] + " " + ColType[i] + " NOT NULL";
                }
            }

            sql += " ,CONSTRAINT ID_PK PRIMARY KEY (ID)";
            sql += ")";
            
            ULogClient.Debug($"CreateTable sql is->{sql}");
            
            
            return ExecuteSearch(sql);
        }

        
        /// <summary>
        /// 打开数据库建立连接
        /// </summary>
        internal void OpenDB(string sql, Action<SqliteCommand> cmdCallBack, params SqliteParameter[] sqliteParameters)
        {
            if (DBConnection == null || DBConnection.State != ConnectionState.Open)
            {
                string conStr = string.Format(DBConStr, DBPath);
                DBConnection = new SqliteConnection(conStr);
                DBConnection.Open();
            }
            
            using (DBCommand = DBCommand ?? new SqliteCommand(DBConnection))
            {
                try
                {
                    //连接赋值
                    DBCommand.Connection = DBConnection;
                    DBCommand.CommandText = sql;
                    DBCommand.Parameters.AddRange(sqliteParameters);
                    cmdCallBack?.Invoke(DBCommand);
                }
                catch (SqliteException ex)
                {
                    ULogClient.Error($"OpenDB errorLog:{sql} ex:{ex}");
                }
            }
   
        }
        
        
        /// <summary>
        /// 执行查询语句
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="sqliteParameters"></param>
        /// <returns></returns>
        internal SqliteDataReader ExecuteSearch(string sql, params SqliteParameter[] sqliteParameters)
        {
            SqliteDataReader reader = null;
            string conStr = string.Format(DBConStr, DBPath);
            try
            {
                var con = new SqliteConnection(conStr);
                //打开数据库
                con.Open();
                var cmd = new SqliteCommand(con);
                //连接赋值
                cmd.Connection = con;
                cmd.CommandText = sql;
                reader = cmd.ExecuteReader();
            }
#pragma warning disable CS0168
            catch (SqliteException ex)
            {
                //异常处理
            }
#pragma warning restore CS0168
            return reader;
        }

        /// <summary>
        /// 获取数据库表条数
        /// </summary>
        /// <param name="sql">查询sql</param>
        /// <param name="sqliteParameters"></param>
        /// <returns>当前表有多少条数据</returns>
        internal int ExecuteCount(string sql, params SqliteParameter[] sqliteParameters)
        {
            int count = 0;
            int index = 0;
            OpenDB(sql, (cmd) =>
            {
                try
                {
                    var reader =cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        count = reader.GetInt32(index);
                        index++;
                    }
                }
                catch (SqliteException ex)
                {
                    ULogClient.Error($"ExecuteCount errorLog:{sql} ex:{ex}");
                }
                
            }, sqliteParameters);
            return count;
        }

        /// <summary>
        /// 同步执行非查询语句，增删改
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="sqliteParameters"></param>
        /// <returns></returns>
        internal int ExecuteNoNQuery(string sql, params SqliteParameter[] sqliteParameters)
        {
            int query = 0;
            OpenDB(sql, (cmd) =>
            {
                try
                {
                    query = cmd.ExecuteNonQuery();
                }
                catch(SqliteException ex)
                {
                    //数据库写入失败或异常返回-1错误码
                    query = -1;
                    ULogClient.Error($"ExecuteNoNQuery errorLog:{sql} ex:{ex}");
                }
            }, sqliteParameters);
            return query;
        }

        /// <summary>
        /// 异步执行非查询语句，增删改
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="sqliteParameters"></param>
        /// <returns></returns>
        internal async Task<int> ExecuteNoNQueryAsync(string sql, params SqliteParameter[] sqliteParameters)
        {
            string conStr = string.Format(DBConStr, DBPath);
            using (DBConnection = DBConnection ?? new SqliteConnection(conStr))
            {
                DBConnection?.Open();
                using (DBCommand = DBCommand ?? new SqliteCommand(DBConnection))
                {
                    //连接赋值
                    DBCommand.Connection = DBConnection;
                    DBCommand.CommandText = sql;
                    DBCommand.Parameters.AddRange(sqliteParameters);
                    return await DBCommand.ExecuteNonQueryAsync();
                }
            }
        }

        /// <summary>
        /// 返回第一行第一列的数据
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="sqliteParameters"></param>
        /// <returns></returns>
        internal object ExcuteScalar(string sql, params SqliteParameter[] sqliteParameters)
        {
            object obj = null;
            OpenDB(sql, (cmd) =>
            {
                obj = cmd.ExecuteScalar();
            }, sqliteParameters);
            return obj;
        }

        /// <summary>
        /// 读取数据库数据
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="sqliteParameters"></param>
        /// <returns></returns>
        internal List<object> ExecuteReader(string sql, out int filedCount, params SqliteParameter[] sqliteParameters)
        {
            //每次重置数据
            ObjDataList.Clear();

            filedCount = 0;
            
            OpenDB(sql, (cmd) =>
            {
                try
                {
                    var cmdReader = cmd.ExecuteReader();
                    while (cmdReader.Read())
                    {
                        this.filedCount = cmdReader.FieldCount;
                        for (int i = 0; i < cmdReader.FieldCount; i++)
                        {
                            ObjDataList.Add(cmdReader[i]);
                        }
                    }
                }
                catch (SqliteException ex)
                {
                    ULogClient.Error($"ExecuteReader errorLog:{sql} ex:{ex}");
                }
            }, sqliteParameters);

            filedCount = this.filedCount;

            return ObjDataList;
        }

        private void GetDBPathFile()
        {
            TableEntity tableEntity = new TableEntity();
            foreach (var value in Enum.GetValues(typeof(LogSendStrategy)))
            {
                //不用Max做表
                if (Convert.ToInt32(value) == (int)LogSendStrategy.Max)
                {
                    continue;
                }
                
                var reader = CreateTable(tableEntity, value.ToString());
                if (reader != null)
                {
                    ULogClient.Debug($"Create {value} table success");
                }
            }
        }

        /// <summary>
        /// 添加sql构造
        /// </summary>
        /// <param name="sqlModel">表类</param>
        /// <param name="tableName"></param>
        /// <returns>构造好的sql添加语句</returns>
        internal string CreateAddSql(TableEntity sqlModel,string tableName)
        {
            //{0}表名 {1}列名 {2}对应值   此处的\"\"可以转义字符双引号，以便sql正确
            string baseAdd = "INSERT OR REPLACE INTO \"{0}\" ({1}) SELECT {2}";
            Type modelType = sqlModel.GetType();
            //string[] arrStr = modelType.Name.Split(new char[] {'.'});
            //表名获取
            //string tableName = arrStr[arrStr.Length - 1];
            TableFiledName.Clear();
            TableFiledValue.Clear();
            FieldInfo[] pPoints = GetEntityProperties(modelType);
            FieldInfo item = null;
            //清理上次拼接的字符串
            for (int i = 0; i != pPoints.Length; ++i)
            {
                item = pPoints[i];
                //不添加主键
                //if (item.Name != "ID")
                //{
                //引号转义
                TableFiledName.Append($"\"{item.Name}\",");
                //event_value为Json格式需要单引号进行拼接
                if (item.Name.Equals("event_value"))
                {
                    string itemJson = DHUtility.Json.ToJson(sqlModel);
                    var encodeValue = EscapeString(itemJson);
                    TableFiledValue.Append($"\'{encodeValue}\',");
                }
                else
                {
                    TableFiledValue.Append($"\"{item.GetValue(sqlModel)}\",");
                }
            }
            
            string tableNameStr = TableFiledName.ToString().Substring(0, TableFiledName.ToString().Length - 1);
            string tableValueStr =
                TableFiledValue.ToString().Substring(0, TableFiledValue.ToString().Length - 1);
            return string.Format(baseAdd, tableName, tableNameStr, tableValueStr);
        }
        
        private const int EscapeTreshold = 256;
        private static string EscapeString(string originalString)
        {
            if (originalString.Length < EscapeTreshold)
                return Uri.EscapeDataString(originalString);
            else
            {
                int loops = originalString.Length / EscapeTreshold;
                StringBuilder sb = new StringBuilder(loops);

                for (int i = 0; i <= loops; i++)
                    sb.Append(i < loops ?
                        Uri.EscapeDataString(originalString.Substring(EscapeTreshold * i, EscapeTreshold)) :
                        Uri.EscapeDataString(originalString.Substring(EscapeTreshold * i)));
                return sb.ToString();
            }
        }
        
        private static string CreateDeleteSql(long id,string tableName)
        {
            string sql = "DELETE FROM \"{0}\" WHERE ID IN (SELECT {1} FROM {0} LIMIT 0,1)";
            string formatSql = string.Format(sql, tableName, id, tableName);
            return formatSql;
        }
        
        /// <summary>
        /// 删除Sql构造(根据时间戳ID删除最早的一条)
        /// </summary>
        /// <param name="sqlModel">表类</param>
        /// <typeparam name="T">表模板</typeparam>
        /// <returns>构造好的删除Sql语句</returns>
        internal string CreateDeleteTopSql(int count,string tableName,string key)
        {
            //{0}表名 {1}要删除的键值和值 {2}对应的键值值 根据主键时间戳，排序后删除最早的，如要删除最晚的把ASC改为DESC即可
            string sql =
                $"DELETE FROM \"{tableName}\" WHERE {key} IN (SELECT {key} FROM {tableName} ORDER BY {key} ASC LIMIT 0,{count})";
            return sql;
        }
#endif


        /// <summary>
        /// 返回当前时间戳
        /// </summary>
        /// <param name="type">返回类型，秒，毫秒，纳秒</param>
        /// <param name="time">可选传入的时间</param>
        /// <returns>返回的时间戳</returns>
        private static DateTime StartTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        internal static long GetGameTime(TicksType type, DateTime ? time = null)
        {
            //以UTC时间为准
            //算出时间差
            long tick = Int64.MinValue;
            TimeSpan timeSpan;
            //是否有传参，有则用传入的时间，否则使用UTC时间
            if (time.HasValue)
            {
                timeSpan = (time.Value - StartTime);
            }
            else
            {
                timeSpan = (DateTime.UtcNow - StartTime);
            }
            switch (type)
            {
                case TicksType.S:
                    tick = Convert.ToInt64(timeSpan.TotalSeconds);
                    //tick /= 10000000;
                    break;
                case TicksType.MS:
                    tick = Convert.ToInt64(timeSpan.TotalMilliseconds);
                    //tick /= 10000;
                    break;
                case TicksType.NS:
                    //纳秒级(1tick = 100ns)
                    //此处是以Ticks为最小单位获取的时间戳，C#中并无纳秒级的API，故而此处转换的并非真正的纳秒
                    tick = timeSpan.Ticks * 100;
                    //tick *= 100;
                    break;
            }

            return tick;
        }

        private static FieldInfo[] entityProperties;

        internal static FieldInfo[] GetEntityProperties(Type type)
        {
            if (entityProperties != null)
            {
                return entityProperties;
            }

            entityProperties = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
            return entityProperties;
        }
    }   
}