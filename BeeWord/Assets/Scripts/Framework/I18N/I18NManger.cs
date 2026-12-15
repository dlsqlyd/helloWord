using DH;
using System;
using DH.Config;
using DHFramework.Localization;

namespace SP.Framework
{
    public class I18NManager : IManager
    {
        private const string saveLangageKey = "I18NConst.saveLangageKey";

        public string CurLanguageName { get; private set; }

        private Action refreshUiTextAction;

        public void Init(Action refreshUiTextAction)
        {
            CurLanguageName = Localization.GetCurrentLanguage();
#if UNITY_WEBGL || WECHAT_MINI
            CurLanguageName = "cn";
#endif
            DataTableManager.LanguageChanged(CurLanguageName);

            this.refreshUiTextAction = refreshUiTextAction;
        }

        public void SwitchLanguage(string languageName)
        {
            CurLanguageName = languageName;

            Localization.ChangeLanguage(languageName, null);

            DataTableManager.LanguageChanged(languageName);

            refreshUiTextAction?.Invoke();

#if BEEWORD_DH_ONLINE
            var updateConfig = new UsdkUpdatedConfig
            {
                language = CurLanguageName,
            };

            Usdk.UpdateInitData(updateConfig);
#endif
        }
    }
}