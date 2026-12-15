using System.Collections.Generic;

namespace DH.ComponentUI
{
    public class UComponentI18NConfig
    {
        public static readonly Dictionary<string, UComponentI18NItem> KeyMap = new ()
            {
                {"AnnounceTitle", new UComponentI18NItem() {I18NKey = "ConSettingBtn10", Default = "公告"}},
                {"UserTitle", new UComponentI18NItem() {I18NKey = "ConSettingBtn13", Default = "用户协议"}},
                {"PrivacyTitle", new UComponentI18NItem() {I18NKey = "ConSettingBtn12", Default = "隐私协议"}},
            };
    }

    public class UComponentI18NItem
    {
        public string I18NKey;
        public string Default = string.Empty;
    }
}