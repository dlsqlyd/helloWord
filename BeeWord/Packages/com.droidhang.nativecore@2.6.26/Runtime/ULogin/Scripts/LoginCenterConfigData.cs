using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Scripting;

/*
 * 通用配置，专用于新版本登陆中心配置获取功能
 * 对应开发文档：https://dhgames2011.feishu.cn/docx/LKGMdZrNEo7lffxfrzycgSdvn0c
 */
namespace DH.NativeCore
{
    [Preserve]
    public sealed class ReqFullCfg
    {
        /// <summary>
        /// 热更新版本号
        /// </summary>
        public string vsn;
        /// <summary>
        /// 包大版本号
        /// </summary>
        public string appVsn;
        public int sid;
        public string appName;
        /// <summary>
        /// 1整包 0默认
        /// </summary>
        public int fullPack;
    }

    [Preserve]
    public sealed class Version
    {
        public string vsn;
        public string md5;
    }

    [Preserve]
    public sealed class RspFullCfg
    {
        /// <summary>
        /// 错误状态码，0表示获取vsn成功
        /// </summary>
        public int errno;
        /// <summary>
        /// 错误详细信息
        /// </summary>
        public string errmsg;
        /// <summary>
        /// 热更新版本信息
        /// </summary>
        public Version vsn;
        /// <summary>
        /// Windows平台整包更新版本信息，适用于PC端启动器逻辑
        /// </summary>
        public Version full_vsn;
        /// <summary>
        /// 热更新CDN
        /// </summary>
        public string[] cdnUrl;
        /// <summary>
        /// 商城链接
        /// </summary>
        public string storeUrl;
        /// <summary>
        /// 是否关闭Apk下载
        /// </summary>
        public bool disableApkDownload;
        /// <summary>
        /// 集群类型
        /// 为2表示提审;
        /// </summary>
        public int cluster_type;
        /// <summary>
        /// 若不为空，表示需要切换新的统一域名
        /// </summary>
        public string cluster_addr;
        /// <summary>
        /// 自定义测速文件
        /// </summary>
        public string speedCheckFile;
        /// <summary>
        /// 如果不为空则替换本地配置
        /// </summary>
        public string upay_addr;
        public string uchat_addr;
        public string community_srv_new_addr;
        public string community_web_new_addr;
        public string aics_ws_addr;
        public string aics_http_addr;
        public string aics_webview_addr;
        public string survey_webview_addr;
        public string ugate_addr;
    }

    [Preserve]
    public sealed class ReqServers
    {
        /// <summary>
        /// 项目组使用时不需要填充，USDK内部自动填充
        /// </summary>
        public string appName;
        public long account;
        /// <summary>
        /// 项目组使用时不需要填充，USDK内部自动填充
        /// </summary>
        public int cluster_type;
    }

    [Preserve]
    public sealed class RspServers
    {
        public int errno;
        public string errmsg;
        public Server[] servers;
        public RoleDigest[] roles;
        public bool in_white_list;
        /// <summary>
        /// 维护是否开启
        /// </summary>
        public bool maintain_open;
        /// <summary>
        /// 维护结束时间
        /// </summary>
        public long maintain_finish_time;
    }

    [Preserve]
    public sealed class Server
    {
        public int sid;
        public string name;
        /// <summary>
        /// 开服时间
        /// </summary>
        public UInt32 ctime;
        /// <summary>
        ///  0 维护 1 流畅 2 拥挤 3 爆满
        /// </summary>
        public UInt32 status;
        /// <summary>
        /// -9 ih保留 0 正常 1 新服 2 推荐 3 新推荐服
        /// </summary>
        public int recommend;
        /// <summary>
        /// 战区id
        /// </summary>
        public int bdid;
    }

    [Preserve]
    public sealed class RoleDigest
    {
        /// <summary>
        /// 账号
        /// </summary>
        public int account;
        /// <summary>
        /// 角色id
        /// </summary>
        public int roleId;
        /// <summary>
        /// 区服ID
        /// </summary>
        public int sid;
        /// <summary>
        /// 名称
        /// </summary>
        public string name;
        /// <summary>
        /// 头像
        /// </summary>
        public int logo;
        /// <summary>
        /// 角色经验
        /// </summary>
        public long exp;
        /// <summary>
        /// 角色vip经验
        /// </summary>
        public int vexp;
        /// <summary>
        /// 创角色时间
        /// </summary>
        public int ctime;
        /// <summary>
        /// 上次登陆时间
        /// </summary>
        public int last_online_time;
        /// <summary>
        /// 上次下线时间
        /// </summary>
        public int last_offline_time;
        /// <summary>
        /// 头像框
        /// </summary>
        public int head_frame;
        /// <summary>
        /// 等级
        /// </summary>
        public int lv;
    }

    [Preserve]
    public sealed class ReqNotice
    {
        /// <summary>
        /// 项目组使用时不需要填充，USDK内部自动填充
        /// </summary>
        public int language;
        /// <summary>
        /// 历史公告md5
        /// </summary>
        public string md5;
        /// <summary>
        /// 包名，项目组使用时不需要填充，USDK内部自动填充
        /// </summary>
        public string appName;
        /// <summary>
        /// 为2表示提审，项目组使用时不需要填充，USDK内部自动填充
        /// </summary>
        public int cluster_type;
    }

    [Preserve]
    public sealed class RspNotice
    {
        public int errno;
        public string errmsg;
        /// <summary>
        /// 0:公告未修改,返回的notice和md5都为空。1:公告有修改，返回notice和对应的md5
        /// </summary>
        public int status;
        /// <summary>
        /// 公告内容
        /// </summary>
        public string notice;
        /// <summary>
        /// 该公告对应的md5
        /// </summary>
        public string md5;
        /// <summary>
        /// 包名
        /// </summary>
        public string appName;
    }
}
