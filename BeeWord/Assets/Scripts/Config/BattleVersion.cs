//通过配置表自动生成。
using System.Collections.Generic;
public class BattleVersion
{
  //战斗逻辑版本信息
  public static int LOGIC_VERSION = 152;
  //上次逻辑版本的hashCode
  public int LogicHash = 2219;
  //战斗版本信息
  public static int TABLE_VERSION = 535;
  //上次的配置Hash
  public int TableHash = 2174;
  //需要检测hash的配置文件
  public List<string>CheckTables = new List<string>(){"Attributes.json","Skill.json","SkillEffect.json","Const.json","SkillStatus.json","SkillTrigger.json","Bullet.json","Hero.json","Monster.json","Template.json","SkillTrap.json","SkillGrow.json","MainChapter.json","SkillAnimation.json","SkillContract.json","SkillWeapon.json","Weapon.json","WorldBoss.json","GuildBoss.json","TowerFloor.json",};
}
