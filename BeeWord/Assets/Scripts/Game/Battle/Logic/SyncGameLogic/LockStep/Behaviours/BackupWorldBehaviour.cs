using System;
using System.Collections.Generic;
using System.IO;
using Google.Protobuf;
using Qd.Proto;
using System.Linq;

namespace BGame.Battle
{
    /// <summary>
    /// 逻辑世界内容备份 （内存备份 和 数据落地）
    /// </summary>
    public class BackupWorldBehaviour : ISimulativeBehaviour
    {
        Dictionary<int, byte[]> m_DictEntityWorldFrameData;
        Dictionary<int, byte[]> m_DictUIFrameData;
        public List<RspNotifyBattlePush> m_CacheMsgCommands;
        public Simulation Sim { set; get; }
        
        public BackupWorldBehaviour()
        {
            if (m_DictEntityWorldFrameData == null)
                m_DictEntityWorldFrameData = new Dictionary<int, byte[]>();
            if (m_DictUIFrameData == null)
                m_DictUIFrameData = new Dictionary<int, byte[]>();
            if (m_CacheMsgCommands == null)
                m_CacheMsgCommands = new List<RspNotifyBattlePush>();
        }

        //获取真实的回退帧率和数据。
        public byte[] GetEntityWorldFrameByFrameIdx(int frameIdx, out JInt outFrameIdx)
        {
          
            outFrameIdx = frameIdx;
            if (m_DictEntityWorldFrameData.TryGetValue(frameIdx, out byte[] entityWorldFrameData))
            {   
                outFrameIdx = frameIdx;
                return entityWorldFrameData;
            }

            while (!m_DictEntityWorldFrameData.ContainsKey(frameIdx))
            {
                frameIdx -= BattleConst.USE_FRAME_SPEED;
                if (frameIdx < 0)
                {
                    frameIdx = 1;
                    break;
                }
            }
            if (m_DictEntityWorldFrameData.TryGetValue(frameIdx, out byte[] entityWorldFrameData2))
            {   
                outFrameIdx = frameIdx;
                return entityWorldFrameData2;
            }
            return null;
        }

        //清除掉该贞之后的快照
        public void ClearWorldFrameByFrameIdx(int frameIdx)
        {
            try
            {
                //容错。BackupWorldBehaviour.ClearWorldFrameByFrameIdx
                //Collection was modified; enumeration operation may not execute.
                JInt count = m_DictEntityWorldFrameData.Count;
                for(int i = count - 1; i >= 0;i--)
                {
                    var item = m_DictEntityWorldFrameData.ElementAt(i);
                    JInt itemKey = item.Key;
                    if (itemKey > frameIdx)
                    {
                        BattleLog.Log(" ClearWorldFrameByFrameIdx frameid = " + itemKey);
                        m_DictEntityWorldFrameData.Remove(itemKey);
                    }
                } 
            }
            catch(Exception e)
            {
                BattleLog.LogError(e.ToString());
#if BEEWORD_DH_ONLINE
                DH.Log.ULogClient.ReportError("BattleErrorReport","战斗错误上报",$"战斗错误上报:DispatchMsgCommand Exception:{e.ToString()}");
#endif
            }
        }

        public void SetEntityWorldFrameByFrameIdx(int frameIdx, byte[] data)
        {
            if (m_DictEntityWorldFrameData.TryGetValue(frameIdx, out byte[] entityWorldFrameData))
            {
                m_DictEntityWorldFrameData.Remove(frameIdx);
            }
            m_DictEntityWorldFrameData[frameIdx] = data;
        }

        public byte[] GetUIFrameByFrameIdx(int frameIdx)
        {
            if (m_DictUIFrameData.TryGetValue(frameIdx, out byte[] uiFrameData))
                return uiFrameData;
            return null;
        }

        public void SetUIFrameByFrameIdx(int frameIdx, byte[] data)
        {
            if (m_DictUIFrameData.TryGetValue(frameIdx, out byte[] uiFrameData))
            {
                m_DictUIFrameData.Remove(frameIdx);
            }
            m_DictUIFrameData[frameIdx] = data;
        }
        

        public void AddCacheMsgCommand(RspNotifyBattlePush msg)
        {
            msg.IsCache = true;
            m_CacheMsgCommands.Add(msg);
        }

        public List<RspNotifyBattlePush> GetRollbackMsgCommand(int beginFrameId)
        {
            JInt count = m_CacheMsgCommands.Count;
            List<RspNotifyBattlePush> list = new List<RspNotifyBattlePush>();
            for (int i = 0; i < count; i++)
            {
                RspNotifyBattlePush msg = m_CacheMsgCommands[i];        
                if (msg.FrameIndx * -1 > beginFrameId)
                {
                    msg.FrameIndx = msg.FrameIndx * -1;
                    list.Add(msg);
                }
            }
            return list;
        }

        public void Quit()
        {
            if (m_DictEntityWorldFrameData != null)
                m_DictEntityWorldFrameData.Clear();
            if (m_CacheMsgCommands != null)
                m_CacheMsgCommands.Clear();
            m_DictEntityWorldFrameData = null;
            m_CacheMsgCommands = null;
        }

        public void Start()
        {
        }
        
        public void Update()
        {
            if (Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            if (!Sim.GetEntityWorld().IsStart)
                return;
#if !SERVERMODE
            JInt curFrame = Sim.GetEntityWorld().FrameCount;
            JInt hash = 0;
            if (!Sim.IsPlaybacklMode && curFrame > 0 && (curFrame == 1 || curFrame % BattleConst.USE_FRAME_SPEED == 0))
            {
                if (Sim.ChaseFrameId <= 0) //不是追帧状态 才同步指令和快照数据
                {
                    //是否备份数据 
                    byte[] newData = BattleUtils.WriteWorld(Sim.GetEntityWorld());
                    hash = MD5Tool.GetHashMD5(newData);
                   // Slot.Game.BattleController.Instance.SendMsgHashCode(curFrame, hash);
                    SetEntityWorldFrameByFrameIdx(curFrame, newData);
                }
            } 
#endif
        }

//=================落地到本地=================
//         private void ClearEntityWorldFrameDataAt(int frameIdx)
//         {
//             JInt removeIdx = frameIdx - BackUpEntityWorldFrameLength;
//             if (removeIdx >= 0)
//             {
//                 if (m_DictEntityWorldFrameData.TryGetValue(removeIdx, out EntityWorldFrameData entityWorldFrameData))
//                 {
//                     #region Enable Log
//                     if (EnableLog)
//                         SaveLogsToFile(removeIdx, entityWorldFrameData);
//                     #endregion
//                     #region Enable Snap
//                     if (EnableSnap)
//                         SaveEntityWorldSnapshotToFile(removeIdx, entityWorldFrameData);
//                     #endregion
//                     #region Clear FrameData
//                     //entityWorldFrameData.Clear();
//                     #endregion
//                 }
//                 m_DictEntityWorldFrameData.Remove(removeIdx);
//             }
//         }


//         private async void SaveLogsToFile(int frameIdx, EntityWorldFrameData entityWorldFrameData)
//         {
//             string logFolderPath = BattleEntryPoint.PersistentDataPath + "/WorldLogs/" + roomServices.Session.RoomHash;
//             if (!Directory.Exists(logFolderPath))
//             {
//                 Directory.CreateDirectory(logFolderPath);
//             }
//             string entityWorldFrameDataStr = entityWorldFrameData.ToString();
//             string sessionName = roomServices.Session.Name;
//             await System.Threading.Tasks.Task.Run(() =>
//             {
//                 bool skip = false;
//                 if (File.Exists(logFolderPath + "/" + sessionName + ".cache"))
//                 {
//                     string idx = File.ReadAllText(logFolderPath + "/" + sessionName + ".cache");
//                     if (int.TryParse(idx, out JInt cacheIndex))
//                     {
//                         skip = frameIdx <= cacheIndex;
//                     }
//                 }

//                 if (!skip)
//                 {
//                     File.WriteAllText(logFolderPath + "/" + sessionName + ".cache", frameIdx.ToString());
//                     StreamWriter sw = File.AppendText(logFolderPath + "/" + sessionName + ".log");
//                     sw.Write("FrameIdx:" + frameIdx + "\n" + entityWorldFrameDataStr);
//                     sw.Flush();
//                     sw.Close();
//                     sw.Dispose();
//                 }
//             });

//         }
//         private string GetSnapshotFolderPath()
//         {
//             if(string.IsNullOrEmpty(_snapshotFolderPath))
//                 _snapshotFolderPath = BattleEntryPoint.PersistentDataPath + "/WorldSnapshots/" + roomServices.Session.RoomHash + "/" + roomServices.Session.Name;
//             return _snapshotFolderPath;
//         }
//         private async void SaveEntityWorldSnapshotToFile(int frameIdx, EntityWorldFrameData entityWorldFrameData)
//         {
//             try
//             {
//                 if (frameIdx > 0 && (frameIdx % SaveEntityWorldSnapshotFrameLength) == 0)
//                 {
//                     string snapshotFolderPath = GetSnapshotFolderPath();
//                     if (!Directory.Exists(snapshotFolderPath))
//                         Directory.CreateDirectory(snapshotFolderPath);

//                     byte[] binaryWorldFrameData = EntityWorldFrameData.Write(entityWorldFrameData);
//                     await System.Threading.Tasks.Task.Run(() =>
//                     {
//                         using (Stream output = new FileStream($"{snapshotFolderPath}/{frameIdx}{Const.EXTENSION_TYPE_SNAP}", FileMode.OpenOrCreate))
//                         {
//                             output.Write(binaryWorldFrameData, 0, binaryWorldFrameData.Length);
//                         }
//                         // 删除多余的快照文件
//                         string[] snapFiles = Directory.GetFiles(snapshotFolderPath, Const.EXTENSION_TYPE_PATTERN_SNAP);
//                         List<int> fileNameSortList = new List<int>();
//                         foreach (string fileName in snapFiles)
//                         {
//                             JInt fileNameToInt32 = Convert.ToInt32(System.IO.Path.GetFileNameWithoutExtension(fileName));
//                             fileNameSortList.Add(fileNameToInt32);
//                         }
//                         fileNameSortList.Sort((a, b) => b - a);
//                         while (fileNameSortList.Count > MaxSnapFileCount)
//                         {
//                             string snapshotFilePath = Path.Combine(snapshotFolderPath, fileNameSortList[fileNameSortList.Count - 1] + Const.EXTENSION_TYPE_SNAP);
//                             if (File.Exists(snapshotFilePath))
//                                 File.Delete(snapshotFilePath);
//                             fileNameSortList.RemoveAt(fileNameSortList.Count - 1);
//                         }
//                     });
//                 }
//             }
//             catch (Exception e)
//             {
//                 Debug.LogError(e.ToString());
//             }
//         }
    }
}
