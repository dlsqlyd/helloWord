using System.Collections.Generic;
using DH.UIFramework.Observables;
using GuildJob = global::UChat.RoleDigest.Types.GuildJob;

namespace DH.UChat
{
    public class RoleDigestDataModel : ObservableObject
    {
        public long Id // roleID
        {
            get => id;
            set => Set(ref id, value);
        }
        public string Server // Sid
        {
            get => server;
            set => Set(ref server, value);
        }
        
        public string Name // 昵称
        {
            get => name;
            set => Set(ref name, value);
        }
        
        public long Level // 等级
        {
            get => level;
            set => Set(ref level, value);
        }
        
        public string Icon // 头像
        {
            get => icon;
            set => Set(ref icon, value);
        }
        
        public GuildJob Job // 公会职位
        {
            get => job;
            set => Set(ref job, value);
        }
        
        public string Frame // 头像框
        {
            get => frame;
            set => Set(ref frame, value);
        }

        public long FrameEndTime
        {
            get => frameEndTime;
            set => Set(ref frameEndTime, value);
        }

        public string GuildName
        {
            get => guildName;
            set => Set(ref guildName, value);
        }
        
        public string Title // 头衔、称号
        {
            get => title;
            set => Set(ref title, value);
        }

        // 支持自定义扩展
        public string Expend
        {
            get => expand;
            set => Set(ref expand, value);
        }

        // 包含公会简称的名称
        public string NameWithGuildSimpleName
        {
            get => nameWithGuildSimpleName;
            set => Set(ref nameWithGuildSimpleName, value);
        }

        public bool Downloaded
        {
            get;
            set;
        }
        
        public long UpdateTime
        {
            get;
            set;
        }

        public long ReferenceCnt
        {
            get;
            set;
        }
        
        private long id; // roleID
        private string server; // server
        private string name; // 昵称
        private long level; // 等级
        private string icon; // 头像
        private GuildJob job; // 公会职位
        private string frame; // 头像框
        private long frameEndTime; // 头像框结束时间
        private string title; // 头衔、称号
        private string guildName; // 公会名字
        private string expand; // 自定义扩展
        private string nameWithGuildSimpleName; // 带公会简称的玩家昵称
        private int referenceCnt;

        public RoleDigestDataModel()
        {
            Downloaded = false;
            UpdateTime = 0;
            ReferenceCnt = 0;
        }

        public void CopyPbData(global::UChat.RoleDigest roleDigest)
        {
            Id = roleDigest.Id;
            Server = roleDigest.Server;
            Name = roleDigest.Name;
            Level = roleDigest.Level;
            Icon = roleDigest.Icon;
            Job = roleDigest.Job;
            Frame = roleDigest.Frame;
            FrameEndTime = roleDigest.FrameEndTime;
            Title = roleDigest.Title;
            GuildName = roleDigest.GuildName;
            Expend = roleDigest.Expand;


            //UnityEngine.Debug.LogError($"CopyPbData:   roleId = {roleDigest.Id}   Name = {roleDigest.Name} Job = {roleDigest.Job}  Expend = {roleDigest.Expand}");

            NameWithGuildSimpleName = string.IsNullOrEmpty(Expend) ? Name : $"[{Expend}]{Name}";
        }
    }
}