using System.Collections.Generic;

public class UChatI18NConfig
{
    public static readonly Dictionary<string, UChatI18NItem> KeyMap = new Dictionary<string, UChatI18NItem>()
    {
        {"World", new UChatI18NItem(){I18NKey = "ConfChat27", Default = "世界频道"}},
        {"Team", new UChatI18NItem(){I18NKey = "ConfChat34", Default = "合作房间"}},
        {"Guild", new UChatI18NItem(){I18NKey = "ConfChat28", Default = "联盟频道"}},
        {"Private", new UChatI18NItem(){I18NKey = "ConfChat31", Default = "私聊"}},
        {"TabWorld", new UChatI18NItem(){I18NKey = "ConfChat33", Default = "世界"}},
        {"TabTeam", new UChatI18NItem(){I18NKey = "ConfChat37", Default = "合作"}},
        {"TabPrivate", new UChatI18NItem(){I18NKey = "ConfChat31", Default = "私聊"}},
        {"TabGuild", new UChatI18NItem(){I18NKey = "ConfChat45", Default = "联盟"}},


        {"NoChatContent", new UChatI18NItem(){I18NKey = "ConfChat1", Default = "暂时没有聊天消息~"}},
        {"OnCopyContentSuccess", new UChatI18NItem(){I18NKey = "ConfChat10", Default = "复制成功"}},
        {"OnReportMessageSuccess", new UChatI18NItem(){I18NKey = "ConfChat9", Default = "举报信息已提交"}},
        {"Send", new UChatI18NItem(){I18NKey = "ConfChat26", Default = "发送"}},
        {"InputFieldPlaceholder", new UChatI18NItem(){I18NKey = "ConfChat12", Default = "请输入聊天内容"}},
        {"NotInGuild", new UChatI18NItem(){I18NKey = "ConfChat29", Default = "还没有加入公会"}},
        {"NoInputContent", new UChatI18NItem(){I18NKey = "ConfChat24", Default = "输入的内容不能为空"}},
        {"ChatTimeLimit", new UChatI18NItem(){I18NKey = "ConfChat23", Default = "在{0:N1}后再发送"}},
        {"JoinRoomTitle", new UChatI18NItem(){I18NKey = "ConfChat34", Default = "合作房间"}},
        {"ClickJoinRoom", new UChatI18NItem(){I18NKey = "ConfCoopTips9", Default = "加入房间"}},
        {"RoomExpired", new UChatI18NItem(){I18NKey = "ConfCoopTips15", Default = "房间已过期"}},
        
        //举报界面
        {"TipSelectReason", new UChatI18NItem(){I18NKey = "ConfChat25", Default = "请选择一个举报的理由"}},
        {"ReportTitle", new UChatI18NItem(){I18NKey = "ConfChat2", Default = "REPORT"}},
        {"JunkAds", new UChatI18NItem(){I18NKey = "ConfChat3", Default = "Junk advertising"}},
        {"AttackAndAbuse", new UChatI18NItem(){I18NKey = "ConfChat4", Default = "Malicious attack and abuse"}},
        {"Swiping", new UChatI18NItem(){I18NKey = "ConfChat5", Default = "Malicious screen swiping"}},
        {"Illegal", new UChatI18NItem(){I18NKey = "ConfChat6", Default = "Illegal information"}},
        {"Obscene", new UChatI18NItem(){I18NKey = "ConfChat7", Default = "Obscene pornography"}},
        {"Other", new UChatI18NItem(){I18NKey = "ConfChat8", Default = "Other reasons"}},
        {"Confirm", new UChatI18NItem(){I18NKey = "ConfOk", Default = "Confirm"}},
        {"ConfOk", new UChatI18NItem(){I18NKey = "ConfOk", Default = "Confirm"}},
        {"ConfCancel", new UChatI18NItem(){I18NKey = "ConfCancel", Default = "Cancel"}},
        
        //屏蔽列表
        {"BlockTitle", new UChatI18NItem(){I18NKey = "ConfChat35", Default = "屏蔽列表"}},
        {"CancelBlock", new UChatI18NItem(){I18NKey = "ConfChat32", Default = "取消屏蔽"}},
        {"NoBlockContent", new UChatI18NItem(){I18NKey = "ConfChat44", Default = "当前没有屏蔽的玩家~"}},
        
        {"-2", new UChatI18NItem(){I18NKey = "ConfChat13", Default = "网络超时，请稍候再试~~"}},
        {"-1", new UChatI18NItem(){I18NKey = "ConfChat14", Default = "ErrFail 错误"}},
        {"-1003", new UChatI18NItem(){I18NKey = "ConfChat15", Default = "参数错误"}},
        {"-1005", new UChatI18NItem(){I18NKey = "ConfChat16", Default = "服务繁忙"}},
        {"-1006", new UChatI18NItem(){I18NKey = "ConfChat17", Default = "内部错误"}},
        {"-1007", new UChatI18NItem(){I18NKey = "ConfChat18", Default = "解析请求错误"}},
        {"-205000", new UChatI18NItem(){I18NKey = "", Default = "私聊检查失败，无法与对方私聊"}},
        {"-205001", new UChatI18NItem(){I18NKey = "ConfChat38", Default = "无法私聊，你屏蔽了对方"}},
        {"-205002", new UChatI18NItem(){I18NKey = "ConfChat39", Default = "无法私聊，对方屏蔽了你"}},
        {"-205003", new UChatI18NItem(){I18NKey = "ConfChat19", Default = "聊天登陆访问逻辑服失败"}},
        {"-205004", new UChatI18NItem(){I18NKey = "ConfChat20", Default = "进入的聊天频道不存在"}},
        {"-205005", new UChatI18NItem(){I18NKey = "ConfChat21", Default = "进入的聊天频道已满，不能加入"}},
        {"-205006", new UChatI18NItem(){I18NKey = "ConfChat22", Default = "非法文本"}},
        {"-205008", new UChatI18NItem(){I18NKey = "ConfChat40", Default = "系统维护中，给您带来的不便敬请谅解"}},
        {"-205009", new UChatI18NItem(){I18NKey = "", Default = "在{0:N1}后再发送"}},
        {"-205010", new UChatI18NItem(){I18NKey = "ConfChat30", Default = "被禁言"}},
        
        {"SwitchChannelTitle", new UChatI18NItem(){I18NKey = "", Default = "切换频道"}},
        {"System", new UChatI18NItem(){I18NKey = "", Default = "系统"}},
        {"ChannelGroupTab", new UChatI18NItem(){I18NKey = "", Default = "频道{0}-{1}"}},
        {"ChannelBlockItem", new UChatI18NItem(){I18NKey = "", Default = "屏蔽{0}频道"}},
        {"ChatServerDisconnect", new UChatI18NItem(){I18NKey = "ConfChat41", Default = "聊天服务器已断开，重新打开聊天界面重试"}},
        {"BackBottom", new UChatI18NItem(){I18NKey = "", Default = "回到底部"}},
        {"NewMessageCount", new UChatI18NItem(){I18NKey = "", Default = "未读消息{0}条"}},
        {"AtMeTip", new UChatI18NItem(){I18NKey = "", Default = "有人@我"}},
        {"ShareBattleReport", new UChatI18NItem(){I18NKey = "", Default = "我分享了一场战斗"}},
        {"Checkout", new UChatI18NItem(){I18NKey = "", Default = "点击查看"}},
        {"JoinGuildTip", new UChatI18NItem(){I18NKey = "", Default = "欢迎大家加入我们的盟会~~"}},
        {"BlockSuccess", new UChatI18NItem(){I18NKey = "ConfChat42", Default = "拉入黑名单成功"}},
        {"UnBlockSuccess", new UChatI18NItem(){I18NKey = "ConfChat43", Default = "取消成功"}},
        {"NetworkError", new UChatI18NItem(){I18NKey = "", Default = "网络错误，请稍候再试~~"}},
        {"ServerGreen", new UChatI18NItem(){I18NKey = "", Default = "畅通"}},
        {"ServerRed", new UChatI18NItem(){I18NKey = "", Default = "爆满"}},
        {"ServerMaintain", new UChatI18NItem(){I18NKey = "", Default = "维护"}},
    };
}

public class UChatI18NItem
{
    public string I18NKey;
    public string Default = string.Empty;
}