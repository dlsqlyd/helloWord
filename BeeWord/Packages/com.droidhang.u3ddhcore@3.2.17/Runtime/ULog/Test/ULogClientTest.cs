using System;
using System.Collections;
using System.Collections.Generic;
using DHFramework;
using LitJson;
using UnityEngine;
using UnityEngine.UI;

namespace DH.Log
{
    public class ULogClientTest : MonoBehaviour

    {
        private Button InitBtn;
        private Button SendBtn;
        private Button CacheSendBtn;
        private Button FlexbieBtn;
        private Button SendManyDataBtn;
        private Button CloseBtn;
        private Button CloseGUILabelBtn;


        private bool sendManyActive;

        private void Awake()
        {
            Bind();
            AddClieckEvent();
        }

        private void Bind()
        {
            InitBtn = transform.Find("InitLog").GetComponent<Button>();
            SendBtn = transform.Find("Send").GetComponent<Button>();
            CacheSendBtn = transform.Find("CacheSend").GetComponent<Button>();
            FlexbieBtn = transform.Find("Flexible").GetComponent<Button>();
            SendManyDataBtn = transform.Find("SendMany").GetComponent<Button>();
            CloseBtn = transform.Find("Close").GetComponent<Button>();
            CloseGUILabelBtn = transform.Find("CloseGUILabel").GetComponent<Button>();
        }

        private void AddClieckEvent()
        {
            SendBtn.onClick.AddListener(() =>
            {
                
            });
            CacheSendBtn.onClick.AddListener(() =>
            {
                
            });
            FlexbieBtn.onClick.AddListener(() =>
            {
                
            });

            SendManyDataBtn.onClick.AddListener(() =>
            {
                sendManyActive = !sendManyActive;
            });

            CloseBtn.onClick.AddListener(() =>
            {
                transform.gameObject.SetActive(false);
            });
            
            CloseGUILabelBtn.onClick.AddListener(() =>
            {
                ULogClient.Instance.GuiLabelActive = !ULogClient.Instance.GuiLabelActive;
            });
            
        }


        private void SendManyLogData()
        {
            if (!sendManyActive)
            {
                return;
            }

            int count = UnityEngine.Random.Range(100, 1000);
            for (int index = 0; index < count; index++)
            {
                int type = UnityEngine.Random.Range(1, (int) LogSendStrategy.Max);
                var data = CreateDataEntity((LogSendStrategy) type);
                LogSendStrategy strategy = (LogSendStrategy) type;

                switch (strategy)
                {
                    case LogSendStrategy.Send:
                        ULogClient.SendEvent(JsonMapper.ToJson(data));
                        break;
                    
                    case LogSendStrategy.DeviceInit:
                        // not support
                        break;
                    
                    case LogSendStrategy.CacheSend:
                        ULogClient.SendCacheEvent(JsonMapper.ToJson(data));
                        break;
                    
                    case LogSendStrategy.Flexible:
                        ULogClient.SendFlexibleEvent(JsonMapper.ToJson(data));
                        break;
                    
                    default:
                        ULogClient.SendFlexibleEvent(JsonMapper.ToJson(data));
                        break;
                }
            }
        }

        #region TestFunctions

        private BIDataEntity CreateDataEntity(LogSendStrategy type)
        {
            BIDataEntity item = new BIDataEntity();
            item.event_code = "2100210012";
            item.event_type = "event";
            item.event_name = "buy_package";
            item.game_cd = "1004";
            item.create_ts = DatabaseManager.GetGameTime(DatabaseManager.TicksType.NS).ToString();
            item.event_value = DHUtility.Json.ToJson(CreateTestEventData(type));
            return item;
        }

        private Dictionary<string, string> CreateTestEventData(LogSendStrategy type)
        {
            Dictionary<string, string> eventValueDic = new Dictionary<string, string>();
            switch (type)
            {
                case LogSendStrategy.Send:
                    eventValueDic["store_id"] = "2002365";
                    eventValueDic["sense_id"] = "3002135";
                    break;
                case LogSendStrategy.CacheSend:
                    eventValueDic["cost_time"] = "1635452369854213";
                    eventValueDic["is_skipped"] = "Yes";
                    break;
                case LogSendStrategy.Flexible:
                    eventValueDic["name"] = "battle";
                    eventValueDic["error"] = "testfunc3";
                    break;
            }

            return eventValueDic;
        }
        
        #endregion
    }
}