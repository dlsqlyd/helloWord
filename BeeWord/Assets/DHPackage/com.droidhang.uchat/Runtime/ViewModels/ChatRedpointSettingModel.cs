using System.Collections;
using System.Collections.Generic;
using DH.UIFramework.ViewModels;
using UnityEngine;

namespace DH.UChat
{
    //TODO 
    public class ChatRedPointSettingModel : ViewModelBase
    {
        private Dictionary<string, int> RedSettingValueDefaultData;

        public ChatRedPointSettingModel()
        {
            InitRedSetting();
            InitMessageSet();
        }
        
        public void InitRedSetting()
        {
            RedSettingValueDefaultData = new Dictionary<string, int>
            {
                {"UChatRedSetting1_1",  0},
                {"UChatRedSetting1_2",  0},
                {"UChatRedSetting2_1",  0},
                {"UChatRedSetting2_2",  0},
                {"UChatRedSetting3_1",  1},
            };
        }

        public void InitMessageSet()
        {
            
        }

        public bool TipPrivateChatMessage()
        {
            // var redSettingKey = GetPrivateChatSettingKey();
            // var defaultValue = GetRedSettingValueDefault(redSettingKey);
            // var redSettingValue = PlayerPrefs.GetInt(redSettingKey, defaultValue);
            //
            // return redSettingValue == 1;
            return true;
        }

        public bool TipChannelChatMessage()
        {
            //TODO
            return true;
        }

        public string GetPrivateChatSettingKey()
        {
            return "UChatRedSetting3_1";
        }

        public int GetRedSettingValueDefault(string key)
        {
            RedSettingValueDefaultData.TryGetValue(key, out var value);

            return value;
        }
    }
}
