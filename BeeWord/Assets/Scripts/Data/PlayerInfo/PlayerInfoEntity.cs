using System.Collections.Generic;
using Qd.Proto;

namespace Slot.Data
{
    public class PlayerInfoEntity
    {
        public int roleId { get; private set; }
        public Qd.Proto.RoleDigest roleInfo { get; private set; }
        public CampDigestDetail campDigestDetail { get; private set; }
        public Dictionary<int, long> roleAttrs { get; private set; }
        public Dictionary<int, int> roleDress { get; private set; }

        public long arenaScore { get; private set; }
        public int towerLv { get; private set; }
        public int ServerId { get; private set; }
        public int HeroId { get; private set; }
        public int WeaponId { get; private set; }
        public long Power { get; private set; }
        public long TopArenaScore { get; private set; }

        public bool IsRobot { get; private set; }

        //巅峰竞技场数据

        public PlayerInfoEntity()
        {
            roleId = 0;
            arenaScore = 0;
            TopArenaScore = 0;
            roleInfo = new Qd.Proto.RoleDigest();
            campDigestDetail = new CampDigestDetail();
            roleAttrs = new Dictionary<int, long>();
            roleDress = new Dictionary<int, int>();
        }

        public PlayerInfoEntity(int roleId) : this()
        {
            this.roleId = roleId;
        }

        public PlayerInfoEntity(Qd.Proto.RoleDigest roleInfo) : this()
        {
            SetRoleInfo(roleInfo);
        }

        public PlayerInfoEntity(Qd.Proto.RoleDigest roleInfo, int towerLv) : this()
        {
            this.towerLv = towerLv;
            SetRoleInfo(roleInfo);
        }

        public PlayerInfoEntity(Qd.Proto.RoleDigest roleInfo, int towerLv, CampDigestDetail detail) : this()
        {
          
            this.towerLv = towerLv;
            SetRoleInfo(roleInfo);
            SetDetailInfo(detail);
        }

        public PlayerInfoEntity(Qd.Proto.RoleDigest roleInfo, long arenaScore) : this()
        {
          
            this.arenaScore = arenaScore;
            SetRoleInfo(roleInfo);
        }

        public PlayerInfoEntity(Qd.Proto.RoleDigest roleInfo, long arenaScore, CampDigestDetail detail) : this()
        {
            this.arenaScore = arenaScore;
            SetRoleInfo(roleInfo);
            SetDetailInfo(detail);
        }

        public PlayerInfoEntity(Qd.Proto.RoleDigest roleInfo, CampDigestDetail detail) : this()
        {
            SetRoleInfo(roleInfo);
            SetDetailInfo(detail);
        }

        public void SetRoleInfo(Qd.Proto.RoleDigest roleInfo)
        {
            this.roleId = roleInfo.RoleId;
            this.roleInfo = roleInfo;
            this.ServerId = roleInfo.Sid;
            if (Power == 0) this.Power = roleInfo.Power;
        }

        public void SetDetailInfo(CampDigestDetail detail)
        {
            campDigestDetail = detail;
            this.roleId = detail.RoleId;
            roleInfo.RoleId = detail.RoleId;
            if (Power == 0) this.Power = detail.Power;
            HeroId = 1;
            var weaponInfo = detail.WeaponInfo;
            WeaponId = (weaponInfo != null && weaponInfo.Count >= 1) ? weaponInfo[HeroId].CurWeapon : 0;

            if (detail.Leader?.Attrs != null)
            {
                this.roleAttrs.Clear();
                foreach (var item in detail.Leader.Attrs)
                {
                    this.roleAttrs.Add(item.Key, item.Value);
                }
            }
        }

        public void SetRoleAttrs(Dictionary<int, long> roleAttrs)
        {
            this.roleAttrs = roleAttrs;
        }

        public void SetRoleDress(Dictionary<int, int> roleDress)
        {
            this.roleDress = roleDress;
        }


        public void SetArenaScore(long arenaScore)
        {
            this.arenaScore = arenaScore;
        }

        public void SetTopArenaScore(long topArenaScore)
        {
            TopArenaScore = topArenaScore;
        }

        public long GetAttrValueById(int id)
        {
            if (roleAttrs.TryGetValue(id, out long value))
            {
                return value;
            }

            return 0;
        }

        public void SetServerId(int serverId)
        {
            this.ServerId = serverId;
            roleInfo.Sid = serverId;
        }

        public void SetIsRobot(bool isRobot)
        {
            IsRobot = isRobot;
        }
    }
}