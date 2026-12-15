using System.Collections.Generic;
using BGame.Battle;

namespace BattleData
{
    //战斗模块轻量数据结构
    //public struct HeroSimpleItem
    //{ 
    //    public int Id;
    //    public int Lv;
    //    public string Name;
    //}

    //public struct CarSimpleItem
    //{ 
    //    public int Id;
    //    public int Lv;
    //}

    //单个玩家列表信息
    //public struct RoleDigest{
    //   public int RoleId;// 玩家id
    //   public string Name;//名字
    //   public long Power;//战力
    //   public int Avatar;//头像
    //   public int LeaderLv;//主角等级
    //   public string GuildName;//公会名字
    //   public int GuildLogo;//公会头像
    //   public int Title;//称号
    //   public int Sid;//区服id
    //}

    //玩家当前战斗整容信息
    //public struct CampDigestDetail{
    //   public CarSimpleItem Car;//当前上战战车
    //   public List<HeroSimpleItem> Heroes;//当前上战英雄列表,k-英雄配置表id
    //   public Dictionary<int, HeroSimpleItem> HeroMaps;//当前上战英雄列表,k-英雄配置表id
    //   public long HeroTotalHp;//英雄加成血量
    //   public long BattleCarHp;//战车总血量加成
    //}
    public struct HeroSimpleItem
    { 
        public JInt Id;
        public JInt Lv;
        public string Name;
    }

    public struct CarSimpleItem
    { 
        public JInt Id;
        public JInt Lv;
    }

    //单个玩家列表信息
    public struct RoleDigest{
       public JInt RoleId;// 玩家id
       public string Name;//名字
       public JLong Power;//战力
       public JInt Avatar;//头像
       public JInt LeaderLv;//主角等级
       public string GuildName;//公会名字
       public JInt GuildLogo;//公会头像
       public JInt Title;//称号
       public JInt Sid;//区服id
    }

    //玩家当前战斗整容信息
    public struct CampDigestDetail{
       public CarSimpleItem Car;//当前上战战车
       public List<HeroSimpleItem> Heroes;//当前上战英雄列表,k-英雄配置表id
       public Dictionary<int, HeroSimpleItem> HeroMaps;//当前上战英雄列表,k-英雄配置表id
       public JLong HeroTotalHp;//英雄加成血量
       public JLong BattleCarHp;//战车总血量加成
    }

   /// <summary>
   /// 玩家信息
   /// </summary>
    //public struct MatchRolePer 
    //{
    //   public long Score;//积分
    //   public bool IsRobot;//是否是机器人
    //   public RoleDigest RoleDigest;//玩家信息
    //   public CampDigestDetail CampDigest; //阵容信息
    //}  
    public struct MatchRolePer {
       public JLong Score;//积分
       public bool IsRobot;//是否是机器人
       public RoleDigest RoleDigest;//玩家信息
       public CampDigestDetail CampDigest; //阵容信息
    }  

    //public class BattleGMData
    //{
    //    public BGame.Battle.GMMonsterGeneraState MGeneraState;
    //    public bool IsMonNoHurt;

    //    public void Clear()
    //    {
    //        MGeneraState = BGame.Battle.GMMonsterGeneraState.Normal;
    //        IsMonNoHurt = false;
    //    }
    //}

    //public class AIData 
    //{
    //     public AIData(CAMP_TYPE camp, int teamId)
    //     {
    //        Camp = camp;
    //        TeamId = teamId;
    //     }
    //     public BGame.Battle.CAMP_TYPE Camp;
    //     public int TeamId;
    //     public List<HeroSimpleItem> RandomCards = new List<HeroSimpleItem>();
    //}
       public class AIData {
         public AIData(CAMP_TYPE camp, JInt teamId)
         {
            Camp = camp;
            TeamId = teamId;
         }
         public BGame.Battle.CAMP_TYPE Camp;
         public JInt TeamId;
         public List<HeroSimpleItem> RandomCards = new List<HeroSimpleItem>();
     
    }
}

