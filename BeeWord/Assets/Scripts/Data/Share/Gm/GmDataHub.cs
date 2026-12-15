using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
using Slot.Config;
using UnityEngine;

namespace Slot.Data
{
    // 纯客户端gm类型 不走服务端协议
    public enum GMLocalType
    {
        None = 0, // 非本地gm 走服务端协议
        SendHeroToFormation = 1, // 给指定城墙占位发送英雄
        AddMatchSteps = 2, // 增加当前三消剩余步数
    }

    public class Gm
    {
        public string gmName; // gm显示名字
        public string gmDesc; // gm显示提示
        public GMType gmType; // 前后端约定gm类型
        public int customParamNum; // 需要输入的自定义参数数量
        public GMLocalType localGmType; // 本地gm类型 None表示走服务端协议

        public List<string> configNameList = new List<string>(); //配置名字列表

        public List<string> configIdList = new List<string>(); //配置id列表

        public bool bulidConfigData { get; set; }

        public Gm(string gmName, string gmDesc, GMType gmType, int customParamNum)
        {
            this.gmName = gmName;
            this.gmDesc = gmDesc;
            this.gmType = gmType;
            this.customParamNum = customParamNum;
            bulidConfigData = false;
        }


        public void BuildConfigData()
        {
            if (!bulidConfigData)
            {
                bulidConfigData = true;
                configNameList.Clear();
                configIdList.Clear();
                switch (gmType)
                {
                    case GMType.AddHero:
                        BuildHerolist();
                        break;
                    case GMType.AddItem:
                        BuildItemlist();
                        break;
                    case GMType.AddBattleCar:
                        BuildCarlist();
                        break;
                    case GMType.ClearModData:
                        BuildClearModuleDatalist();
                        break;
                     case GMType.ChangeBattleMode:
                        BuildBattleModelist();
                        break;
                    default:
                        return;
                }
            }
        }

        private void SetTargetList(List<string> list, string data)
        {
            if (data != null)
            {
                list.Add(data);
            }
            else
            {
                list.Add("Null");
            }
        }

        private void BuildCarlist()
        {
            // var dataItems = ConfigCenter.BattleCarCfgColl.DataItems;
            // for (int i = 0; i < dataItems.Count; i++)
            // {
            //     var cfg = dataItems[i];
            //     int id = cfg.Id;
            //     var cacheData = ConfigCenter.BattleCarLanguageCfgColl.GetDataById(id);
            //     string dataName = "NUll";
            //     if (cacheData != null)
            //     {
            //         dataName = cacheData.Name;
            //     }
            //     SetTargetList(configNameList, dataName);
            //     SetTargetList(configIdList, id.ToString());
            // }
        }

        private void BuildHerolist()
        {
            // var dataItems = ConfigCenter.HeroCfgColl.DataItems;
            // for (int i = 0; i < dataItems.Count; i++)
            // {
            //     var cfg = dataItems[i];
            //     int id = cfg.Id;
            //     var cacheData = ConfigCenter.HeroLanguageCfgColl.GetDataById(id);
            //     string dataName = "NUll";
            //     if (cacheData != null)
            //     {
            //         dataName = cacheData.Name;
            //     }
            //     SetTargetList(configNameList, dataName);
            //     SetTargetList(configIdList, id.ToString());
            // }
        }

        private void BuildItemlist()
        {
            var dataItems = ConfigCenter.ItemCfgColl.DataItems;
            for (int i = 0; i < dataItems.Count; i++)
            {
                int id = dataItems[i].Id;
                var cacheData = ConfigCenter.ItemLanguageCfgColl.GetDataById(id);
                string dataName = "NUll";
                if (cacheData != null)
                {
                    dataName = cacheData.Name;
                }

                SetTargetList(configNameList, dataName);
                SetTargetList(configIdList, id.ToString());
            }
        }

        private void BuildOrnamentlist()
        {
            // var dataItems = ConfigCenter.AccessoryCfgColl.DataItems;
            // for (int i = 0; i < dataItems.Count; i++)
            // {
            //     int id = dataItems[i].Id;
            //     var cacheData = ConfigCenter.AccessoryLanguageCfgColl.GetDataById(id);
            //     string dataName = "NUll";
            //     if (cacheData != null)
            //     {
            //         dataName = cacheData.Name;
            //     }
            //     SetTargetList(configNameList, dataName);
            //     SetTargetList(configIdList, id.ToString());
            // }
        }

        private void BuildArtifactlist()
        {
            // var dataItems = ConfigCenter.ArtifactCfgColl.DataItems;
            // for (int i = 0; i < dataItems.Count; i++)
            // {
            //     int id = dataItems[i].Id;
            //     var cacheData = ConfigCenter.ArtifactLanguageCfgColl.GetDataById(id);
            //     string dataName = "NUll";
            //     if (cacheData != null)
            //     {
            //         dataName = cacheData.Name;
            //     }
            //     SetTargetList(configNameList, dataName);
            //     SetTargetList(configIdList, id.ToString());
            // }
        }

        private void BuildClearModuleDatalist()
        {
            var dicDatas = new Dictionary<int, string>()
            {
                { (int)ClearModType.ModActTurkey, "感恩节活动"},
                { (int)ClearModType.ModActSpring, "春节活动"}
            };

            foreach (var item in dicDatas)
            {
                int id = item.Key;
                string dataName = item.Value;

                SetTargetList(configNameList, dataName);
                SetTargetList(configIdList, id.ToString());
            }
        }


        private void BuildBattleModelist()
        {
            var dicDatas = new Dictionary<int, string>()
            {
                { 1, "主线关卡模式"}, //GMBattleMode.OnLinePVP (在线pvp)
                // { 2, "开发者模式1"}, //GMBattleMode.OffLinePVP (离线战斗模式)
                // { 3, "开发者模式2"}, //GMBattleMode.AutoOnLinePVP (在线匹配+自动战斗)
                // { 4, "开发者模式3"}, //GMBattleMode.UnitTestBattle(集成测试战斗)
                // { 5, "开发者模式4"}, //GMBattleMode.NoHeroBattle(调试战斗技能)
                
            };

            foreach (var item in dicDatas)
            {
                int id = item.Key;
                string dataName = item.Value;

                SetTargetList(configNameList, dataName);
                SetTargetList(configIdList, id.ToString());
            }
        }
    }

    public class GmDataHub : BaseData
    {
        /// <summary>
        /// 当前使用的gm类型
        /// </summary>
        public GMType CurGmType { get; private set; }

        public bool SimulateEnvironment => PlayerPrefs.GetInt("simulate_environment", 0) == 1;

        public List<Gm> gmList;

        protected override void InitData()
        {
            gmList = new List<Gm>();

            // 战前布阵与战斗中城墙占位的本地调试入口 不发协议
            var sendHeroToFormation = new Gm("给占位发送英雄", "参数1输入英雄HeroMerge的id\n占位下拉选择目标城墙站位\n战斗中直接替换或填充运行时站位", GMType.AddHero, 1);
            sendHeroToFormation.localGmType = GMLocalType.SendHeroToFormation;
            gmList.Add(sendHeroToFormation);

            // 复用本地GM输入流程 步数由当前三消棋盘持有
            var addMatchSteps = new Gm("增加三消剩余步数", "参数1输入要增加的步数 正整数\n仅当前三消棋盘生效 重开按关卡配置重置", GMType.AddHero, 1);
            addMatchSteps.localGmType = GMLocalType.AddMatchSteps;
            gmList.Add(addMatchSteps);

            // var addHeroGm = new Gm("添加英雄", "参数1输入英雄id\n发送空参数代表获取所有英雄", GMType.AddHero, 1);
            // gmList.Add(addHeroGm);

            var addItemGm = new Gm("添加物品", "参数1输入物品id, 参数2输入物品数量\n发送空参数代表获取所有物品, 每个物品1000个", GMType.AddItem, 2);
            gmList.Add(addItemGm);

            var addEquipt = new Gm("添加装备", "输入装备Id", GMType.AddEquipItem, 1);
            gmList.Add(addEquipt); 

            var skipMainLevel = new Gm("跳关", "参数1输表MainLevel的id", GMType.SkipMainLevel, 1);
            gmList.Add(skipMainLevel);

            // var testGachaShop = new Gm("模拟召唤仅打印数据", "参数1输入Id \n(高级101~110; 神秘201~210), \n参数2抽取次数", GMType.TestGachaShop, 2);
            // gmList.Add(testGachaShop);
            
            var addGem = new Gm("添加宝石", "参数1：宝石ID；参数2：宝石Num", GMType.AddGem, 2);
            gmList.Add(addGem);

            var addCharacterUpGm = new Gm("升级主角等级", "输入玩家要到达的等级", GMType.LeaderUpLv, 1);
            gmList.Add(addCharacterUpGm);

            var getServerTime = new Gm("获取服务器时间", "", GMType.GetTimeStamp, 1);
            gmList.Add(getServerTime);

            var clearModuleData = new Gm("清空模块数据", "参数1输入需要清空的模块类型", GMType.ClearModData, 1);
            gmList.Add(clearModuleData);

            var addTopArenaRobotData = new Gm("添加巅峰机器人", "确认添加巅峰竞技场机器人?", GMType.AddTopBot, 0);
            gmList.Add(addTopArenaRobotData);

            var changeBattleScore = new Gm("添加奖杯","添加赛季奖杯", GMType.ChangeBattleScore,1);
            gmList.Add(changeBattleScore);

            var changeTaskScore = new Gm("添加目标积分", "添加目标积分", GMType.ChangeTaskScore, 1);
            gmList.Add(changeTaskScore);

            var changeRechargeScore = new Gm("添加充值积分", "添加充值积分", GMType.ChangeRechargeScore, 1);
            gmList.Add(changeRechargeScore);
            
            var dailyTask = new Gm("自定义每日任务", "参数：任务id，多个id逗号隔开", GMType.SetDailyTask, 1);
            gmList.Add(dailyTask);
            
            var addEquip = new Gm("添加装备", "装备配置id", GMType.AddEquipItem, 1);
            gmList.Add(addEquip);
            
            var addTaskProgress = new Gm("增加任务进度", "参数1：任务类型；参数2：增加值", GMType.AddTaskValue, 2);
            gmList.Add(addTaskProgress);
            
            var addTask = new Gm("增加任务", "参数1：任务id", GMType.AddTask, 1);
            gmList.Add(addTask);
            
            // var addEquipAttr = new Gm("增加装备属性", "参数1：装备表id；参数2：属性id；参数3：属性值", GMType.AddEquipAttribute, 3);
            // gmList.Add(addEquipAttr);
            var addGlyphs = new Gm("添加符文", "参数1输入符文id, 参数2输入物品数量", GMType.AddGlyphs, 2);
            gmList.Add(addGlyphs);

            var unlockAllDress = new Gm("解锁所有时装", "确认解锁所有时装?", GMType.AddAllDress, 0);
            gmList.Add(unlockAllDress);

            var addSoulGear = new Gm("添加龙魂", "参数1输入龙魂Id, 参数2输入数量，参数3输入等级", GMType.AddDinoSoul, 3);
            gmList.Add(addSoulGear);

            var addTitle = new Gm("添加称号", "参数1输入称号id, 参数2输入物品数量", GMType.AddTitle, 2);
            gmList.Add(addTitle);
        }


        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGm, HandleGm);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGm, HandleGm);
        }

        private void HandleGm(IMessage message)
        {
            var data = message as RspGm;
            if (data.Status == 0)
            {
                // 触发gm使用成功事件
                DataEvent.GmContainer.TriggerEvent(data.Type);
                // 添加奖励
                DataUtils.AddReward(data.Rewards);
            }
        }
    }
}
