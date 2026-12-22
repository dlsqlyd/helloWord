#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using System;
using Qd.Proto;
using System.Collections.Generic;
using DHFramework;
using Slot.Data;
using Slot.Config;
using SP.Framework;
using SP.Base;
using UnityEngine.UI;
#if BEEWORD_DH_ONLINE
using UChat;
#endif

namespace Slot.Game
{
    /// <summary>
    // CH：chat端
    // C：unity客户端
    // S：服务端

    // 启动时 ch调用接口 注册回调到C端

    // 分享后回调roleid 给CH
    // CH通过roleid向C端拉取数据， C端向S请求后并返回（如果C端内存有直接返回内存数据）
    // 如果有进度更新也走一遍上面的逻辑

    // 互助： CH调用C端接口 向S端请求 C端收到后 通知CH （如果C端内存有直接返回内存数据）

    // 查看帮助记录： CH调用C端接口 向S端请求 C端收到后 通知CH 

    // 点击打开互助列表 CH调用C端接口 打开界面
    /// </summary>
    public static class ChatGuildBridge
    {
       
        public static Action<long> dirtyCallback; //数据改变（返回id） 然后通过GetGuildHelpData拉取全量数据
        public static Action<List<Qd.Proto.RoleDigest>> queryCallback; //查询帮助的人
        private static int HelpLimit = -1;//最大助力上线

        public static void SetDirtyCallback(Action<long> callback)
        {
            dirtyCallback = callback;
        }

        public static void SetQueryCallback(Action<List<Qd.Proto.RoleDigest>> callback)
        {
            queryCallback = callback;
        }

        /// <summary>
        /// 打开公会互助列表界面
        /// </summary>
        public static void OpenGuildHelpListLayer()
        {

        }
        
        /// <summary>
        /// 查询帮助自己的人（queryCallback返回）
        /// </summary>
        public static void GetGuildHelpQuery()
        {

        }

        /// <summary>
        /// 公会帮助互助请求（返回dirtyCallback）//暂时只支持单个 不支持批量
        /// </summary>
        /// <param name="roleId"></param> 帮助的对象的角色ID
        public static void ClickGuildHelpShare(int roleId)
        {

        }

       /* /// <summary>
        /// 分享的公会互助数据最新数据（返回helpDataCallback）
        /// </summary>
        /// <param name="roleId"></param> 分享人角色ID
        public static ForgeShareRoleDigest GetGuildHelpData(int roleId)
        {
            return null;
        }*/

        /// <summary>
        /// 获取竞技场段位对应的图片资源
        /// </summary>
        /// <param name="score">在RoleDigest 由服务端提供给聊天模块</param> 
        public static Sprite GetArenaLv(int score)
        {
            return null;
        }

        /// <summary>
        /// 获取功能id
        /// </summary>
        public static int GetModuleId()
        {
            return (int)FunctionType.Chat;
        }
        
        /// <summary>
        /// 获取自己当前锻造台等级
        /// </summary>
        public static int GetSelfForgeLv()
        {
            return 0;
        }

        public static int GetHelpLimit()
        {
            return 0;
        }      

        /// <summary>
        /// 获取玩家头像
        /// </summary>
        /// <param name="headIconImg">Image</param> 
        /// <param name="headId">在RoleDigest 由服务端提供给聊天模块</param> 
        public static void SetRoleHead(CircleImage headIconImg, int headId)
        {
            try
            {
                if (headId < 0)
                {
                    return;
                }                
                var cfg = ConfigCenter.HeadIconCfgColl.GetDataById(headId);
                if (cfg == null)
                {
                    RELog.LogError("no this headid = " + headId);
                    return;
                }

                if (headIconImg.sprite)
                {
                    ManagerCenter.ResMgr.Release(headIconImg.sprite);
                }
                
                var spritePath = string.Format(GameConst.IconHeadPath, $"head_1"/*cfg.HeadIcon*/); // TODO:聊天换头像
                ManagerCenter.ResMgr.LoadSpriteAsync(spritePath, (Sprite sprite) => {
                    if (!GameUtils.IsNull(headIconImg))
                    {
                        headIconImg.sprite = sprite;
                    }
                });
            }
            catch (Exception e)
            {
                RELog.LogError(e.Message);
            }
        }

        /// <summary>
        /// 获取玩家头像
        /// </summary>
        /// <param name="headIconImg">Image</param> 
        /// <param name="headId">在RoleDigest 由服务端提供给聊天模块</param> 
        public static void SetRoleHead(Image headIconImg, int headId)
        {
            try
            {
                if (headId < 0)
                {
                    return;
                }
                var cfg = ConfigCenter.HeadIconCfgColl.GetDataById(headId);
                if (cfg == null)
                {
                    RELog.LogError("no this headid = " + headId);
                    return;
                }

                // if (!ReferenceEquals(null, headIconImg.sprite))
                // {
                //     ManagerCenter.ResMgr.Release(headIconImg.sprite);
                // }

                var spritePath = string.Format(GameConst.IconHeadPath, $"head_1"/*cfg.HeadIcon*/); // TODO:聊天换头像
                ManagerCenter.ResMgr.LoadSpriteAsync(spritePath, (Sprite sprite) => {
                    if (!GameUtils.IsNull(headIconImg))
                    {
                        headIconImg.color = Color.white;
                        headIconImg.sprite = sprite;
                    }
                });
            }
            catch (Exception e)
            {
                RELog.LogError(e.Message);
            }
        }


        /// <summary>
        /// 获取玩家称号显示文本
        /// </summary>
        /// <param name="titleId">在RoleDigest 由服务端提供给聊天模块</param> 
        /// <param name="titleQlt"></param> 
        public static string GetRoleTitle(int titleId, out int titleQlt)
        {
            titleQlt = 0;
            return "";
        }

        public static void RefreshRedPoint(bool flag)
        {

        }

#if BEEWORD_DH_ONLINE
        public static void OnChannelRedPointRefresh(ChannelType channelId, bool redPoint)
        {
            if(channelId == ChannelType.Team)
            {
               
            }
        }
#endif
    }
}
#endif  // [disabled]
