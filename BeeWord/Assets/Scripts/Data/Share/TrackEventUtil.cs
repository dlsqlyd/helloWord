namespace Slot.Data
{
    public static class TrackEventUtil
    {
        // 客户端打点
        public static void TrackEvent(string eventName)
        {
#if BEEWORD_DH_ONLINE
            DH.Usdk.ThirdEvent.TrackEvent(eventName, new string[] { DH.Usdk.ThirdEvent.Appsflyer, DH.Usdk.ThirdEvent.Firebase });
#endif
        }

        public const string purchase_1st = "purchase_1st";
        public const string purchase_fashions = "purchase_fashions";
        public const string monthly_card = "monthly_card";
        public const string Eternal_Card = "Eternal_Card";
        public const string first_registration = "first_registration";
        public const string retention_day_1 = "retention_day_1";
        public const string retention_day_3 = "retention_day_3";
        public const string retention_day_5 = "retention_day_5";
        public const string retention_day_7 = "retention_day_7";
        public const string view_10_ads = "view_10_ads";
        public const string view_20_ads = "view_20_ads";
        public const string view_50_ads = "view_50_ads";
        public const string lv_5 = "lv_5";
        public const string lv_10 = "lv_10";
        public const string lv_20 = "lv_20";
        public const string lv_30 = "lv_30";
        public const string lv_40 = "lv_40";
        public const string lv_50 = "lv_50";
    }
}