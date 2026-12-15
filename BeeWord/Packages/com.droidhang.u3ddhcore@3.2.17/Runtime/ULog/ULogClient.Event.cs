using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DH.Log
{
    public partial class ULogClient
    {
        // This field appears to be unused, but it is here for other project
        #pragma warning disable CS0219

        #region MyRegion

        /// <summary>
        /// 域名解析失败结构体
        /// </summary>
        public sealed class DNSFail
        {
            //域名
            public string domain;

            //域名解析耗时
            public long resolve_time;

            //超时:time_out，没有解析出ip:noip
            public string error_type;

            //错误堆栈信息等
            public string extra;
        }

        /// <summary>
        /// 网关连接成功结构体
        /// </summary>
        public sealed class GateSuccess
        {
            public static string eventCode = "2100210002";
            public static string eventType = "event";
            public static string eventName = "gate_success";


            //访问地址(网关域名:端口)
            public string domain;

            //域名解析耗时(ms),获取不到则为-1
            public long resolve_time;

            //客户端真正连接的IP地址，即域名解析地址,获取不到则为空
            public string connect_ip;

            //连接耗时(ms)，取不到则为-1
            public long connect_time;

            //错误堆栈信息等，没有则为空
            public string extra;
        }

        /// <summary>
        /// 网关连接失败结构体
        /// </summary>
        public sealed class GateFail
        {
            public static string eventCode = "2100410002";
            public static string eventType = "error";

            public static string eventName = "gate_fail";

            //访问地址(网关域名:端口)
            public string domain;

            //域名解析耗时(ms),获取不到则为-1
            public long resolve_time;

            //客户端真正连接的IP地址，即域名解析地址,获取不到则为空
            public string connect_ip;

            //连接耗时(ms)，取不到则为-1
            public long connect_time;

            //连接超时: timeout、网络错误: network_error，没有则为空
            public string error_type;

            //错误堆栈信息等，没有则为空
            public string extra;
        }

        /// <summary>
        /// CDN资源下载失败结构体
        /// </summary>
        public sealed class CDNFail
        {
            public static string eventCode = "2100410003";
            public static string eventType = "error";

            public static string eventName = "cdn_fail";

            //使用的协议，http/https
            public string url_protocal;

            //CDN资源host，比如: clifile.dhgames.cn
            public string url_host;

            //CDN资源url path，比如: /dh_ad2/7161c8d5990e3c41c6ebd93dbb954f44
            public string url_path;

            //客户端正真连接的IP地址，即域名解析地址
            public string connect_ip;

            //域名解析耗时(ms),获取不到则为-1
            public long resolve_time;

            //连接耗时(ms),获取不到则为-1
            public long connect_time;

            //下载耗时(ms),获取不到则为-1
            public long download_time;

            //updat_filelist: 更新客户端需要的json文件，res：更新需要的资源文件
            public string res_type;

            //连接超时: timeout、网络错误: network_error
            public string error_type;

            //资源真实路径
            public string realpath;

            //新版本1.1.1
            public string new_version;

            //比如错误堆栈信息
            public string extra;
        }

        /// <summary>
        /// CDN资源下载成功结构体
        /// </summary>
        public sealed class CDNSuccess
        {
            public static string eventCode = "2100210003";
            public static string eventType = "event";

            public static string eventName = "cdn_success";

            //使用的协议，http/https
            public string url_protocal;

            //CDN资源host，比如: clifile.dhgames.cn
            public string url_host;

            //CDN资源url path，比如: /dh_ad2/7161c8d5990e3c41c6ebd93dbb954f44
            public string url_path;

            //客户端正真连接的IP地址，即域名解析地址
            public string connect_ip;

            //域名解析耗时(ms),获取不到则为-1
            public long resolve_time;

            //连接耗时(ms),获取不到则为-1
            public long connect_time;

            //下载耗时(ms),获取不到则为-1
            public long download_time;

            //updat_filelist: 更新客户端需要的json文件，res：更新需要的资源文件
            public string res_type;

            //资源真实路径
            public string realpath;

            //新版本1.1.1
            public string new_version;

            //比如错误堆栈信息
            public string extra;
        }

        /// <summary>
        /// 其他网络失败日志结构体
        /// </summary>
        public sealed class NetFail
        {
            public static string eventCode = "2100410007";
            public static string eventType = "error";
            public static string eventName = "net_fail";
            public string protocal; //使用的协议，http/https
            public string host; //连接地址
            public string port; //连接的端口
            public string connect_ip; //客户端正真连接的IP地址，即域名解析地址
            public long connect_time; //连接耗时(ms),获取不到则为-1
            public string errortype; // 失败类型
            public string extra; //额外信息，用于项目组打自己想要的东西，比如错误堆栈信息
        }

        /// <summary>
        /// 客户端更新失败结构体
        /// </summary>
        public sealed class ClientUpdateFail
        {
            public static string eventCode = "2100410004";
            public static string eventType = "error";
            public static string eventName = "update_fail";
            public long total_time; // 总更新时间(ms)
            public long total_size; // 总大小,单位Byte，没有则为-1
            public long download_size; //已下载大小,单位Byte
            public long total_files; //总更新文件数
            public long download_files; //已下载文件数
            public string error; //更新失败原因说明，文件资源下载失败，网络不可用等等
            public string new_version; //新版本
        }

        /// <summary>
        /// 客户端更新成功结构体
        /// </summary>
        public sealed class ClientUpdateSuccess
        {
            public static string eventCode = "2100210004";
            public static string eventType = "event";
            public static string eventName = "update_success";
            public long total_time; // 总更新时间(ms)
            public long total_size; // 总大小,单位Byte，没有则为-1
            public long total_files; //总更新文件数
            public string new_version; //新版本
            public long repair;
        }

        /// <summary>
        /// 主场景切换成功结构体
        /// </summary>
        public sealed class SceneSuccess
        {
            public static string eventCode = "2100210005";
            public static string eventType = "event";
            public static string eventName = "scene";
            public long enter_usetime; // 从启动app到进入主场景总耗时(ms)
            public bool has_update; //是否有更新：0：没有，1：有
            public int login_type; //0 点击图标进去 1 推送消息进入
        }

        /// <summary>
        /// 主场景切换失败结构体
        /// </summary>
        public sealed class SceneFail
        {
            public static string eventCode = "2100410005";
            public static string eventType = "error";
            public static string eventName = "scene_fail";
            public string name;
            public string error;
        }

        /// <summary>
        /// 开场动画结构体
        /// </summary>
        public sealed class OpenAnimation
        {
            public static string eventCode = "2100210014";
            public static string eventType = "event";
            public static string eventName = "open_animation";
            public int cost_time; //观看动画时长（单位：毫秒）
            public bool is_skipped; //0 跳过 1观看完成
        }

        /// <summary>
        /// 模拟战斗结构体
        /// </summary>
        public sealed class MockBattle
        {
            public static string eventCode = "2100210015";
            public static string eventType = "event";
            public static string eventName = "mock_battle";
            public int guide_id; //开场战斗引导id
        }

        /// <summary>
        /// 新手引导结构体
        /// </summary>
        public sealed class Guide
        {
            public static string eventCode = "1100410015";
            public static string eventType = "game";
            public static string eventName = "guide";
            public string guide_id; //新手任务节点
            public string sub_guide_id; //（可选）若存在子任务节点记录
        }

        /// <summary>
        /// 未触发新手引导
        /// </summary>
        public sealed class NoTriggeredGuide
        {
            public static string eventCode = "2100410008";
            public static string eventType = "error";
            public static string eventName = "no_triggered_guide";
            public int guide_id; //新手任务节点
            public int sub_guide_id; //（可选）若存在子任务节点记录
            public int error_type; //未触发原因
        }

        /// <summary>
        /// 命令超时结构体
        /// </summary>
        public sealed class CmdTimeout
        {
            public static string eventCode = "2100410006";
            public static string eventType = "error";
            public static string eventName = "cmd_timeout";
            public string cmd; // 命令,仅包含"字母数字_/."
            public long usetime; // 消耗时间(ms)
            public string error_type; // 错误类型
            public string extra; // 异常信息
        }

        /// <summary>
        /// 账号登录完成结构体
        /// </summary>
        public sealed class AcctLoginEnd
        {
            public static string eventCode = "2100210009";
            public static string eventType = "event";
            public static string eventName = "acct_login_end";
            public string cost_time; //登录账号耗时（点击登录到完成登录耗时）毫秒
        }

        /// <summary>
        /// 礼包结构体
        /// </summary>
        public sealed class PackageStruct
        {
            public string store_id; // 礼包id
            public string sense_id; // 1分页点击，2主动弹出，3点icon跳转展示
        }

        #endregion

        #region Game custom event

        /// <summary>
        /// 项目自定义事件，需要去BI申请配置，默认发送策略 Flexible
        /// </summary>
        /// <param name="eventCode"></param>
        /// <param name="event_type"></param>
        /// <param name="eventName"></param>
        /// <param name="eventValue"></param>
        internal void CustomEvent(string eventCode, string event_type, string eventName, string eventValue)
        {
        }

        #endregion

        #region Client Click Event

        /// <summary>
        /// 点击分享、关注（Facebook/Twitter/微信公众号/微博/贴吧）按钮时上报
        /// </summary>
        /// <param name="eventCode"></param>
        /// <param name="eventName"></param>
        /// <param name="eventValue"></param>
        internal void ClickEvent(string eventCode, string eventName, string eventValue)
        {
            string eventType = "click";
        }

        #endregion

        #region Network Event

        internal void DNSParseError(DNSFail eventValue)
        {
            string eventValueJson = JsonUtility.ToJson(eventValue);

            Debug($"DNSParseError json->{eventValueJson}");
        }

        /// <summary>
        /// 网关连接成功
        /// </summary>
        /// <param name="eventValue"></param>
        internal void ConnectGateSuccess(GateSuccess eventValue)
        {
            string eventValueJson = JsonUtility.ToJson(eventValue);
            Debug($"ConnectGateSuccess json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson, CacheSendStrategy.Send);
        }

        /// <summary>
        /// 网关连接失败
        /// </summary>
        /// <param name="eventValue"></param>
        internal void ConnectGateFail(GateFail eventValue)
        {
            string eventValueJson = JsonUtility.ToJson(eventValue);
            Debug($"ConnectGateFail json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// CDN资源下载失败
        /// </summary>
        /// <param name="eventValue"></param>
        internal void CDNTestFail(CDNFail eventValue)
        {
            string eventValueJson = JsonUtility.ToJson(eventValue);
            Debug($"CDNTestFail json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// CDN资源下载成功
        /// </summary>
        /// <param name="eventValue"></param>
        internal void CDNTestSuccess(CDNSuccess eventValue)
        {
            string eventValueJson = JsonUtility.ToJson(eventValue);
            Debug($"CDNTestSuccess json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 其他网络失败日志
        /// </summary>
        /// <param name="eventValue"></param>
        internal void CDNNetworkFail(NetFail eventValue)
        {
            string eventValueJson = JsonUtility.ToJson(eventValue);
            Debug($"CDNNetworkFail json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        #endregion

        #region Client Update

        /// <summary>
        /// 客户端更新失败
        /// </summary>
        /// <param name="eventValue"></param>
        internal void ClientUpdateFailFunc(ClientUpdateFail eventValue)
        {
            string eventValueJson = JsonUtility.ToJson(eventValue);
            Debug($"ClientUpdateFail json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 客户端更新成功
        /// </summary>
        /// <param name="eventValue"></param>
        internal void ClientUpdateSuccessFunc(ClientUpdateSuccess eventValue)
        {
            string eventValueJson = JsonUtility.ToJson(eventValue);
            Debug($"ClientUpdateSuccess json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        #endregion

        #region Scene Change event

        /// <summary>
        /// 进入主场景成功
        /// </summary>
        /// <param name="useTime"></param>
        /// <param name="hasUpdate"></param>
        /// <param name="loginType"></param>
        internal void EnterMainScene(long useTime, bool hasUpdate, int loginType)
        {
            SceneSuccess scene = new SceneSuccess();
            scene.enter_usetime = useTime;
            scene.has_update = hasUpdate;
            scene.login_type = loginType;
            string eventValueJson = JsonUtility.ToJson(scene);
            Debug($"EnterMainScene json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 场景切换失败
        /// </summary>
        /// <param name="sceneName"></param>
        /// <param name="error"></param>
        internal void SceneChangeFail(string sceneName, string error)
        {
            SceneFail scene = new SceneFail();
            scene.name = sceneName;
            scene.error = error;
            // string eventCode = "2100410005";
            // string eventType = "error";
            // string eventName = "scene_fail";
            string eventValueJson = JsonUtility.ToJson(scene);
            Debug($"SceneChangeFail json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 开场动画
        /// </summary>
        /// <param name="useTime"></param>
        /// <param name="isSkipped"></param>
        internal void OpenAnimationFunc(int useTime, bool isSkipped)
        {
            OpenAnimation animation = new OpenAnimation();
            animation.cost_time = useTime;
            animation.is_skipped = isSkipped;
            // string eventCode = "2100210014";
            // string eventType = "event";
            // string eventName = "open_animation";
            string eventValueJson = JsonUtility.ToJson(animation);
            Debug($"OpenAnimation json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 模拟战斗
        /// </summary>
        /// <param name="guideId"></param>
        internal void MockBattleFunc(int guideId)
        {
            MockBattle mockBattle = new MockBattle();
            mockBattle.guide_id = guideId;
            // string eventCode = "2100210015";
            // string eventType = "event";
            // string eventName = "mock_battle";
            string eventValueJson = JsonUtility.ToJson(mockBattle);
            Debug($"MockBattle json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 新手引导
        /// </summary>
        /// <param name="guideId"></param>
        /// <param name="subGuideId"></param>
        internal void TriggeredGuide(string guideId, string subGuideId)
        {
            Guide guide = new Guide();
            guide.guide_id = guideId;
            guide.sub_guide_id = subGuideId;
            // string eventCode = "1100410015";
            // string eventType = "game";
            // string eventName = "guide";
            string eventValueJson = JsonUtility.ToJson(guide);
            Debug($"TriggeredGuide json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 未触发新手引导
        /// </summary>
        /// <param name="guideId"></param>
        /// <param name="subGuideId"></param>
        /// <param name="errorType"></param>
        internal void NoTriggeredGuideFunc(int guideId, int subGuideId, int errorType)
        {
            NoTriggeredGuide noTriggeredGuide = new NoTriggeredGuide();
            noTriggeredGuide.guide_id = guideId;
            noTriggeredGuide.sub_guide_id = subGuideId;
            noTriggeredGuide.error_type = errorType;
            // string eventCode = "2100410008";
            // string eventType = "error";
            // string eventName = "no_triggered_guide";
            string eventValueJson = JsonUtility.ToJson(noTriggeredGuide);
            Debug($"NoTriggeredGuide json->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        #endregion

        #region Fatal Event

        /// <summary>
        /// lua的crash日志
        /// </summary>
        /// <param name="crashInfo"></param>
        internal void LuaTraceback(string crashInfo)
        {
            string eventCode = "2100310001";
            string eventType = "fatal";
            string eventName = "lua traceback";
            string eventValueJson = crashInfo;
            Debug($"LuaTraceback ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 本地的crash日志
        /// </summary>
        /// <param name="crashInfo"></param>
        internal void CrashDetail(string crashInfo)
        {
            string eventCode = "2100310002";
            string eventType = "fatal";
            string eventName = "kscrash detail";
            string eventValueJson = crashInfo;
            Debug($"CrashDetail ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        internal void CmdTimeoutFunc(string cmd, long useTime, string errorType, string extra)
        {
            CmdTimeout cmdTimeout = new CmdTimeout();
            cmdTimeout.cmd = cmd;
            cmdTimeout.usetime = useTime;
            cmdTimeout.error_type = errorType;
            cmdTimeout.extra = extra;
            // string eventCode = "2100410006";
            // string eventType = "error";
            // string eventName = "cmd_timeout";
            string eventValueJson = JsonUtility.ToJson(cmdTimeout);
            Debug($"CmdTimeout ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        #endregion

        #region Client Event

        /// <summary>
        /// 客户端启动
        /// </summary>
        /// <param name="eventValue"></param>
        internal void ClientLaunch(string eventValue)
        {
            string eventCode = "2100210006";
            string eventType = "event";
            string eventName = "client_launch";
            string eventValueJson = eventValue;
            Debug($"ClientLaunch ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// Loading界面结束
        /// </summary>
        /// <param name="eventValue"></param>
        internal void ClientLoadingInterfaceEnd(string eventValue)
        {
            string eventCode = "2100410006";
            string eventType = "error";
            string eventName = "loading_interface_end";
            string eventValueJson = eventValue;
            Debug($"ClientLoadingInterfaceEnd ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 点击登录账号
        /// </summary>
        /// <param name="eventValue"></param>
        internal void AcctLoginStart(string eventValue)
        {
            string eventCode = "2100210008";
            string eventType = "event";
            string eventName = "acct_login_start";
            string eventValueJson = eventValue;
            Debug($"AcctLoginStart ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 账号登录完成
        /// </summary>
        /// <param name="eventValue"></param>
        internal void AcctLoginEndFunc(AcctLoginEnd eventValue)
        {
            // string eventCode = "2100210009";
            // string eventType = "event";
            // string eventName = "acct_login_end";
            string eventValueJson = JsonUtility.ToJson(eventValue);
            Debug($"AcctLoginEnd ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventValue"></param>
        internal void ClickStartButton(string eventValue)
        {
            string eventCode = "2100210010";
            string eventType = "event";
            string eventName = "click_start_button";
            string eventValueJson = eventValue;
            Debug($"ClickStartButton ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        #endregion

        #region Package Event

        /// <summary>
        /// 礼包展示
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="senseId"></param>
        internal void ShowPackage(string storeId, string senseId)
        {
            PackageStruct packageStruct = new PackageStruct();
            packageStruct.store_id = storeId;
            packageStruct.sense_id = senseId;
            string eventCode = "2100210011";
            string eventType = "event";
            string eventName = "show_package";
            string eventValueJson = JsonUtility.ToJson(packageStruct);
            Debug($"ShowPackage ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 礼包点击购买
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="senseId"></param>
        internal void ClickPackage(string storeId, string senseId)
        {
            PackageStruct packageStruct = new PackageStruct();
            packageStruct.store_id = storeId;
            packageStruct.sense_id = senseId;
            string eventCode = "2100210013";
            string eventType = "event";
            string eventName = "click_package";
            string eventValueJson = JsonUtility.ToJson(packageStruct);
            Debug($"ClickPackage ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        /// <summary>
        /// 礼包成功购买
        /// </summary>
        /// <param name="storeId"></param>
        /// <param name="senseId"></param>
        internal void BuyPackage(string storeId, string senseId)
        {
            PackageStruct packageStruct = new PackageStruct();
            packageStruct.store_id = storeId;
            packageStruct.sense_id = senseId;
            string eventCode = "2100210012";
            string eventType = "event";
            string eventName = "buy_package";
            string eventValueJson = JsonUtility.ToJson(packageStruct);
            Debug($"BuyPackage ->{eventValueJson}");
            //EventInfo(eventCode, eventType, eventName, eventValueJson);
        }

        #endregion

#pragma warning restore CS0219
    }
}