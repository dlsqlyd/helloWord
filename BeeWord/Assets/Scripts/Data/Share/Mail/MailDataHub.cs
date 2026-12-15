using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System;
using System.IO;
using Newtonsoft.Json;
using Google.Protobuf.Collections;

namespace Slot.Data
{
    public class MailRewardData
    {
        [JsonProperty(PropertyName = "type")]
        public int Type;
        [JsonProperty(PropertyName = "id")]
        public int Id;
        [JsonProperty(PropertyName = "count")]
        public long Count;
        // [JsonProperty(PropertyName = "pet_ext")]
        // public PetRewardOpt Pet_Ext;
    }

    public class MailDataHub : BaseData
    {
        public List<MailMgr> MailDataList { get; private set; }
        public int NewMailNum = 0;
        private Dictionary<int, int> mailDataIndexDic = new Dictionary<int, int>();
        private Dictionary<int, List<MailRewardData>> mailRewardDic = new Dictionary<int, List<MailRewardData>>();
        private HashSet<int> oldMailIdCache = new();

        protected override void ClearData()
        {
            mailDataIndexDic.Clear();
            mailRewardDic.Clear();
            if (MailDataList != null)
                MailDataList.Clear();
        }

        public override void HandleSync(RspSync syncData)
        {
            HandleAllMail(syncData.MailMgr);
            oldMailIdCache.Clear();
            foreach (var mailMgr in MailDataList)
            {
                oldMailIdCache.Add(mailMgr.Id);
            }
            RefreshMailRedPoint();
        }

        public void HandleAllMail(RepeatedField<MailMgr> mailMgrList)
        {
            ClearData();
            if (MailDataList == null)
                MailDataList = new List<MailMgr>();
            else
                MailDataList.Clear();
            for (int i = 0; i < mailMgrList.Count; i++)
            {
                var data = mailMgrList[i];
                MailDataList.Add(data);
                SetMailRewardDicFromJson(data);
            }

            MailDataSort();
        }

        public void MailDataSort()
        {
            var comparison = new Comparison<MailMgr>(CompareItem);
            if (MailDataList.Count > 0)
            {
                MailDataList.Sort(comparison);
            }

            mailDataIndexDic.Clear();
            List<MailMgr> temp = new List<MailMgr>();
            for (int i = 0; i < MailDataList.Count; i++)
            {
                var data = MailDataList[i];
                if (mailDataIndexDic.ContainsKey(data.Id))
                {
                    continue;
                }

                mailDataIndexDic.Add(data.Id, i);
                temp.Add(MailDataList[i]);
            }

            MailDataList = temp;
        }

        public bool HasNewMail()
        {
            foreach (var mailMgr in MailDataList)
            {
                if (!oldMailIdCache.Contains(mailMgr.Id))
                {
                    return true;
                }
            }
            return false;
        }

        public void SeenNewMail()
        {
            oldMailIdCache.Clear();
            foreach (var mailMgr in MailDataList)
            {
                oldMailIdCache.Add(mailMgr.Id);
            }
        }

        private int CompareItem(MailMgr obj1, MailMgr obj2)
        {
            if (obj1 == obj2)
            {
                return -1;
            }

            bool obj1IsReward = obj1.Type == 0;
            bool obj2IsReward = obj2.Type == 0;
            bool obj1IsRead = obj1.ReadFlag == 1;
            bool obj2IsRead = obj2.ReadFlag == 1;
            bool obj1IsGetReward = obj1.RewardFlag == 1 || obj1IsReward;
            bool obj2IsGetReward = obj2.RewardFlag == 1 || obj2IsReward;

            if (obj1IsRead == obj2IsRead)
            {
                if (obj1IsGetReward == obj2IsGetReward)
                {
                    if (obj1.SendTime > obj2.SendTime)
                    {
                        return -1;
                    }
                    else
                    {
                        return 1;
                    }
                }
                else
                {
                    if (obj1IsGetReward)
                    {
                        return 1;
                    }
                    else
                    {
                        return -1;
                    }
                }
            }
            else
            {
                if (obj1IsRead)
                {
                    return 1;
                }
                else
                {
                    return -1;
                }
            }
        }

        public MailMgr GetMailDataByIndex(int index)
        {
            if (DataUtils.IsNull(MailDataList))
            {
                return null;
            }

            if (index < MailDataList.Count)
            {
                return MailDataList[index];
            }

            return null;
        }

        public List<MailRewardData> GetMailReward(int id)
        {
            if (!mailRewardDic.TryGetValue(id, out List<MailRewardData> data))
            {
                return null;
            }

            return data;
        }

        public void SetMailRewardDicFromJson(MailMgr mail)
        {
            if (!string.Equals(mail.Affix, "[]"))
            {
                string str = mail.Affix.Replace("num", "count");

                if (!mailRewardDic.ContainsKey(mail.Id))
                {
                    using (JsonTextReader jsonTextReader = new JsonTextReader(new StringReader(str)))
                    {
                        var serializer = new JsonSerializer();
                        var rewards = serializer.Deserialize<List<MailRewardData>>(jsonTextReader);
                        List<MailRewardData> newRewards = new List<MailRewardData>();
                        for (int i = 0; i < rewards.Count; i++)
                        { 
                            var data = rewards[i];
                            // if (data.Type == (int)RewardType.Sprit)
                            // {
                            //     for (int j = 0; j < data.Count; j++)
                            //     {
                            //         newRewards.Add(CreateMailRewardData(data, 1));
                            //     }
                            // }
                            // else if (data.Type == (int)RewardType.Artifact)
                            // {
                            //     for (int j = 0; j < data.Count; j++)
                            //     {
                            //         newRewards.Add(CreateMailRewardData(data, 1));
                            //     }
                            // }
                            // else
                            // {
                                newRewards.Add(CreateMailRewardData(data, data.Count));
                            // }
                        }
                        mailRewardDic.Add(mail.Id, newRewards);
                    }
                }
            }
        }

        private MailRewardData CreateMailRewardData(MailRewardData data, long count)
        {
            MailRewardData mailRewardData = new MailRewardData();
            mailRewardData.Type = data.Type;
            mailRewardData.Id = data.Id;
            mailRewardData.Count = count;

            // if (!DataUtils.IsNull(data.Pet_Ext))
            // {
            //     var petReward = new PetRewardOpt();
            //     petReward.BuffLv = data.Pet_Ext.BuffLv;
            //     petReward.Exp = data.Pet_Ext.Exp;
            //     mailRewardData.Pet_Ext = petReward;
            // }
            return mailRewardData;
        }

        public List<int> GetRewardMailIdList()
        {
            var idList = new List<int>();
            for (int i = 0; i < MailDataList.Count; i++)
            {
                var data = MailDataList[i];
                if (data.Type == 1 && data.RewardFlag == 0)
                {
                    idList.Add(data.Id);
                }
            }

            return idList;
        }

        public List<int> GetCanDelMailIdList()
        {
            var idList = new List<int>();
            for (int i = 0; i < MailDataList.Count; i++)
            {
                var data = MailDataList[i];
                if ((data.Type == 0 && data.ReadFlag == 1) || data.Type == 1 && data.RewardFlag == 1)
                {
                    idList.Add(data.Id);
                }
            }

            return idList;
        }

        public string GetLanguageMail(string curLanguageName, string str)
        {
            string[] strtmps = str.Split('"');

            if (strtmps.Length > 7)
            {
                switch (curLanguageName)
                {
                    case "en":
                        return strtmps[3];
                    case "cn":
                        return strtmps[7];
                    case "ko":
                        return strtmps[11];
                    case "ja":
                        return strtmps[15];
                    case "zh":
                        return strtmps[19];
                }

                return "";
            }
            else if (strtmps.Length > 3)
            {
                return strtmps[3];
            }

            return "";
        }

        public bool GetRedPoint()
        {
            int redPointCount = GetRedCount();
            return redPointCount > 0;
        }

        private int GetRedCount()
        {
            var redPointCount = 0;
            if (MailDataList == null || MailDataList.Count <= 0)
            {
                return redPointCount;
            }

            foreach (var mail in MailDataList)
            {
                if (mail.Type == 1 && mail.RewardFlag == 1) continue;
                if (mail.ReadFlag == 1) continue;
                redPointCount++;
            }
            return redPointCount > 99 ? 99 : redPointCount;
        }
        
        private void RefreshMailRedPoint()
        {
            if (GetRedPoint())
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.HasUnreadMail);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.HasUnreadMail);
            }
        }

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNewMail, HandleNewMail);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailRead, HandleMailRead);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailReward, HandleMailReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailDel, HandleMailDel);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNewSysMail, HandleNewSysMail);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailSync, HandleAllMailSync);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNewMail, HandleNewMail);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailRead, HandleMailRead);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailReward, HandleMailReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailDel, HandleMailDel);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNewSysMail, HandleNewSysMail);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailSync, HandleAllMailSync);
        }

        private void HandleAllMailSync(IMessage message)
        {
            var data = message as RspMailSync;
            if (data.Status == 0)
            {
                HandleAllMail(data.MailMgr);
                if (data.Rewards != null)
                {
                    DataUtils.AddReward(data.Rewards);
                }
                RefreshMailRedPoint();
            }
        }


        private void HandleNewSysMail(IMessage message)
        {
            var data = message as RspNewSysMail;
            int count = data.Affix + data.Text;
        }

        private void HandleNewMail(IMessage message)
        {
            var data = message as RspNewMail;
            var dataList = data.Mails;
            for (int i = 0; i < dataList.Count; i++)
            {
                var dataValue = dataList[i];
                MailMgr cache = new MailMgr();
                cache.Id = (int)dataValue.Id;
                cache.Type = dataValue.Type;
                cache.CfgId = dataValue.CfgId;
                cache.Args = dataValue.Args;
                cache.Title = dataValue.Title;
                cache.Content = dataValue.Content;
                cache.Affix = dataValue.Affix;
                cache.ReadFlag = dataValue.ReadFlag;
                cache.RewardFlag = dataValue.RewardFlag;
                cache.FavoriteFlag = dataValue.FavoriteFlag;
                cache.SendTime = dataValue.SendTime;
                cache.ExpireTime = dataValue.ExpireTime;
                cache.AffixExpireTime = dataValue.AffixExpireTime;
                cache.ReadTime = dataValue.ReadTime;
                cache.AffixTime = dataValue.AffixTime;
                NewMailNum = NewMailNum + 1;
                if (MailDataList == null)
                    MailDataList = new List<MailMgr>();
                MailDataList.Add(cache);
                SetMailRewardDicFromJson(cache);
            }
            MailDataSort();
            RefreshMailRedPoint();
        }

        private void HandleMailRead(IMessage message)
        {
            var data = message as RspMailRead;
            if (data.Status == 0)
            {
                var mailId = data.MailId;

                if (mailDataIndexDic.TryGetValue(mailId, out int index))
                {
                    if (MailDataList[index].ReadFlag == 0)
                    {
                        MailDataList[index].ReadFlag = 1;
                        if (MailDataList[index].Type == 1 && MailDataList[index].RewardFlag == 0)
                        {
                            return;
                        }
                    }
                }
                RefreshMailRedPoint();
            }
        }

        private void HandleMailReward(IMessage message)
        {
            var data = message as RspMailReward;
            if (data.Status == 0)
            {
                var mailIds = data.MailIds;
                for (int i = 0; i < mailIds.Count; i++)
                {
                    int index = 0;
                    if (mailDataIndexDic.TryGetValue(mailIds[i], out index))
                    {
                        var mail = MailDataList[index];
                        mail.RewardFlag = 1;
                    }
                }

                DataUtils.AddReward(data.Rewards);
                RefreshMailRedPoint();
            }
        }

        private void HandleMailDel(IMessage message)
        {
            var data = message as RspMailDel;
            if (data.Status == 0)
            {
                var mailIds = data.MailIds;
                var cacheList = new List<MailMgr>();
                for (int i = 0; i < mailIds.Count; i++)
                {
                    var mailId = mailIds[i];
                    oldMailIdCache.Remove(mailId);
                    if (mailDataIndexDic.TryGetValue(mailId, out int index))
                    {
                        mailDataIndexDic.Remove(mailId);
                        if (mailRewardDic.ContainsKey(mailId))
                        {
                            mailRewardDic.Remove(mailId);
                        }
                    }
                }

                for (int i = 0; i < MailDataList.Count; i++)
                {
                    var cacheData = MailDataList[i];
                    if (mailDataIndexDic.ContainsKey(cacheData.Id))
                    {
                        cacheList.Add(cacheData);
                    }
                }

                MailDataList = cacheList;

                MailDataSort();
                RefreshMailRedPoint();
            }
        }
    }
}