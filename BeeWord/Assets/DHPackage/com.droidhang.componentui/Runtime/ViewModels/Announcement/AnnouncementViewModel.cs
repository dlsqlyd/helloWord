using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DH.UIFramework.Commands;
using DH.UIFramework.ViewModels;
using DHFramework;
using DHFramework.Localization;

namespace DH.ComponentUI
{
    public class AnnouncementViewModel : ViewModelBase
    {
        public List<AnnouncementEntity> AnnouncementList
        {
            get => announcementList;
            set
            {
                Set(ref announcementList, value);
                OnSetAnnouncementList();
            }
        }

        public AnnouncementEntity CurrentAnnouncementItem
        {
            get => currentAnnouncementItem;
            set
            {
                if (currentAnnouncementItem == value)
                {
                    return;
                }
                
                if (currentAnnouncementItem != null)
                {
                    currentAnnouncementItem.OnUnSelected();
                }
                
                Set(ref currentAnnouncementItem, value);
                
                if (currentAnnouncementItem != null)
                {
                    currentAnnouncementItem.OnSelected();

                    if (LastReadTime < currentAnnouncementItem.time)
                    {
                        LastReadTime = (int)currentAnnouncementItem.time;
                    }
                    
                    componentUIAdapter.DispatchAnnouncementRedPoint(HasUnreadAnnouncement());
                }
            }
        }

        public SimpleCommand CloseDlgCmd
        {
            get => closeDlgCmd;
            set => Set(ref closeDlgCmd, value);
        }

        public SimpleCommand NextNoticeCmd
        {
            get => nextNoticeCmd;
            set => Set(ref nextNoticeCmd, value);
        }
    
        public string AnnouncementMd5
        {
            get => announcementMd5;
            set => announcementMd5 = value;
        }
        
        public int AnnouncementTotalDays
        {
            get => DHUnityUtil.PlayerPrefs.GetInt("AnnouncementTotalDays", 0);
            set => DHUnityUtil.PlayerPrefs.SetInt("AnnouncementTotalDays", value);
        }

        public int LastReadTime
        {
            get => DHUnityUtil.PlayerPrefs.GetInt("LastReadAnnouncementTime", 0);
            set => DHUnityUtil.PlayerPrefs.SetInt("LastReadAnnouncementTime", value);
        }

        private AnnouncementEntity currentAnnouncementItem;

        private bool isPulled = false;
        private int localizationId = 0;
        private string announcementMd5 = "";
        private List<AnnouncementEntity> announcementList;
        private IComponentUIAdapter componentUIAdapter;
        private SimpleCommand closeDlgCmd;
        private SimpleCommand nextNoticeCmd;
        private long newestAnnouncementTime = 0;
        private int curIndex = 0;
        
        public void Init(IComponentUIAdapter adapter)
        {
            componentUIAdapter = adapter;
            isPulled = false;

            localizationId = (int)DHUtility.GetGameTime(DHUtility.TicksType.NS);
            Localization.RegisterLocalize(localizationId, ResetNotice);
            
            CloseDlgCmd = new SimpleCommand(() =>
            {
                componentUIAdapter.CloseAnnouncementDlg();
                componentUIAdapter.PlayClickSound();
            });
            
            NextNoticeCmd = new SimpleCommand(SetNextAnnounce);
        }

        public void Release()
        {
            Localization.UnRegisterLocalize(localizationId);
            AnnouncementMd5 = "";
            AnnouncementList = null;
        }
        
        public async UniTask Open(bool openUIForLogin)
        {
            if (!openUIForLogin && isPulled)
            {
                componentUIAdapter.OpenAnnouncementDlg(this);
                return;
            }

            var code = await RequestAnnouncement();

            if (code == 0)
            {
                if (!openUIForLogin || newestAnnouncementTime > LastReadTime || CheckAnnouncementAutoOpen() )
                {
                    componentUIAdapter.OpenAnnouncementDlg(this);
                }
            }
            else
            {
                componentUIAdapter.OnRequestAnnounceError();
            }
        }
        
        public async UniTask<int> RequestAnnouncement()
        {
#if BEEWORD_DH_ONLINE
            var languageCode = Localization.GetCurrentLanguageNumber();
            var data = await Usdk.GetNotice(languageCode, AnnouncementMd5);
         
            if (data.errno == 0)
            {
                isPulled = true;
                
                //0:公告未修改,返回的notice和md5都为空。1:公告有修改，返回notice和对应的md5
                if (data.status == 1)
                {
                    var jsonText = data.notice;
                    var rspList = DHUtility.Json.ToObject<List<AnnouncementEntity>>(jsonText);

                    if (rspList == null)
                    {
                        DHLog.Debug($"[Notice] noticeList is Empty");
                        return 0;
                    }

                    AnnouncementMd5 = data.md5;
                    AnnouncementList = rspList;
                }
                else
                {
                    DHLog.Debug($"[Notice] noticeList status is not 1 : {data.status}");
                }

                return 0;
            }
            
            DHLog.Debug($"[Notice] noticeList request Error : {data.errno}");
            return data.errno;
#else
            return -1;
#endif
        }

        public bool HasUnreadAnnouncement()
        {
            var exist = false;

            if (AnnouncementList != null)
            {
                foreach (var noticeEntity in announcementList)
                {
                    if (!noticeEntity.IsRead())
                    {
                        exist = true;
                    }
                }
            }

            return exist;
        }

        private bool CheckAnnouncementAutoOpen()
        {
            var timeSpan = DateTime.UtcNow - new DateTime(1970, 1, 1);

            if (timeSpan.TotalDays - AnnouncementTotalDays >= 1)
            {
                AnnouncementTotalDays = (int)timeSpan.TotalDays;
                return true;
            }

            return false;
        }

        private async UniTask ResetNotice()
        {
            isPulled = false;
            AnnouncementList = null;
        }
        
        private void OnSetAnnouncementList()
        {
            if (announcementList != null && announcementList.Count > 0)
            {
                newestAnnouncementTime = (long)LastReadTime;

                var curTime = DHUtility.GetGameTime(DHUtility.TicksType.S);
                for (int i = announcementList.Count - 1; i >= 0; --i)
                {
                    var entity = announcementList[i];

                    if (entity.end_time < curTime)
                    {
                        announcementList.RemoveAt(i);
                        continue;
                    }
                    
                    if (entity.time > newestAnnouncementTime)
                    {
                        newestAnnouncementTime = entity.time;
                    }
                }

                if (announcementList.Count > 0)
                {
                    foreach (var entity in announcementList)
                    {
                        entity.Init(this);
                    }
                    
                    announcementList[^1].IsLastItem = true;
                }
                
                if (CurrentAnnouncementItem == null)
                {
                    CurrentAnnouncementItem = announcementList[0];
                    curIndex = 0;
                }
            }
        }

        private void SetNextAnnounce()
        {
            if(announcementList != null && announcementList.Count > 1)
            {
                ++curIndex;
                curIndex %= announcementList.Count;
                CurrentAnnouncementItem = announcementList[curIndex];
            }
        }
    }
}
