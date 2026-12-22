#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using SP.Framework;
using Slot.Data;
using Slot.Config;
using TMPro;
using System.Collections.Generic;
using SP.Base;
using UnityEngine.UI;
using BGame.Battle;
using System;
using BGame.Battle.Client;

namespace Slot.Game
{
    public class BattleGmUI : BaseUI
    {
        public UIClickEvent putSkillButton;
        public TMP_Dropdown putSkillDropdown;
        public TextMeshProUGUI putSkillInputField;

        private List<string> configNameList = new List<string>(); //配置名字列表
        private List<int> configIdList = new List<int>(); //配置id列表
        private int curSelectId;

        public UIClickEvent giveMoneyButton;
        public TMP_InputField giveMoneyInputField;

        public UIClickEvent monsterGenerateButton;
        public List<Toggle> toggles;

        public UIClickEvent pauseGameButton;
        public TextMeshProUGUI pauseGameText;
        public UIClickEvent monsterNoHurtButton;
        public UIClickEvent heroNoHurtButton;
        public TextMeshProUGUI noHurtText;
        public UIClickEvent battleModeButton;
        public UIClickEvent drawCollButton;
        public TextMeshProUGUI drawCallText;
        public UIClickEvent cooperaWaveBtn;
        public TMP_InputField cooperaWaveInputField;
        public UIClickEvent cooperaGoldBtn; 
        public UIClickEvent monsterStopAtkBtn;
        public UIClickEvent closeBtn;
        
        public override void InitEventListener()
        {
            putSkillButton.AddClickListener(OnPutSkillClick);
            pauseGameButton.AddClickListener(OnPauseGameClick);
            giveMoneyButton.AddClickListener(OnGiveMoneyClick);
            monsterGenerateButton.AddClickListener(OnMonsterGeneraClick);
            heroNoHurtButton.AddClickListener(OnHeroNoHurtClick); 
            monsterNoHurtButton.AddClickListener(OnMonsterNoHurtClick); 
            drawCollButton.AddClickListener(OnDrawCollClick);
            cooperaWaveBtn.AddClickListener(OnCooperaWaveBtn); 
            monsterStopAtkBtn.AddClickListener(OnMonsterStopAtkBtn); 
            closeBtn.AddClickListener(OnCloseBtn); 
        }

        private void OnCloseBtn()
        {
            CloseUI();
        }

        private void OnCooperaWaveBtn()
        { 
        }

        private void OnMonsterStopAtkBtn()
        {
            var list = BattleDataManager.Instance.GetWorld().EntityList;
            for (int i = 0; i < list.Count; i++)
            {
                SkillComponent skillComponent = list[i].SkillComponent;
                if (skillComponent != null)
                    skillComponent.AutoUse = false;
            }
            CloseUI();
        }

        private void OnPutSkillClick()
        {
            if (ManagerCenter.UiMgr.GetUI(BattleUIController.BattleSelectUIPath) == null)
            {
                ManagerCenter.UiMgr.ShowToast("当前不在技能三选一界面");
                return;
            }

            int skillId = curSelectId;
            List<int> tempList = new List<int>();
            tempList.Add(skillId);
            tempList.Add(skillId);
            tempList.Add(skillId);
            // AdventureController.Instance.SendRefreshSkillMainLevel(BattleSkillRefreshTyp.FixSkill, tempList);
            CloseUI();
        }

        private void OnPauseGameClick()
        {
            if (BattleDataManager.Instance.m_EntityWorld == null)
            {
                return;
            }
            BattleDataManager.Instance.m_EntityWorld.IsStart = !BattleDataManager.Instance.m_EntityWorld.IsStart;
            RefresPauseText();
            CloseUI();
        }

        private void OnGiveMoneyClick()
        {
            string param1 = giveMoneyInputField.text;
            if (param1 == null || param1 == "")
            {
                param1 = "1000";
            }
            RELog.LogError("====OnGiveMoneyClick num = " + param1);  
            CloseUI();
        }

        private void OnMonsterGeneraClick()
        {
            int index = 0;
            for (int i = 0; i < toggles.Count; i++)
            {
                if (toggles[i].isOn)
                {
                    index = i;
                    break;
                }
            }
            RELog.LogError("====OnMonsterGeneraClick select tag = " + index); 
            EntityWorld entityWorld = BattleDataManager.Instance.m_EntityWorld;
            if (entityWorld != null)    
            {
                entityWorld.SetAllMonsterDead();
            }
            if ((GMMonsterGeneraState)index == GMMonsterGeneraState.OnlyBoss)
                ManagerCenter.UiMgr.ShowToast("下一波次生效");
            CloseUI();
        }
        private void OnHeroNoHurtClick()
        { 
            RefreshHeroNoHurt();
            CloseUI();
        } 

        private void OnMonsterNoHurtClick()
        { 
            RefreshMonsterNoHurt();
            CloseUI();
        } 

        private void OnDrawCollClick()
        {
            ViewBornManager.Instance.isDrawCollisionBody = !ViewBornManager.Instance.isDrawCollisionBody;
            RefreshDrawColl();
            CloseUI();
        }

        private void RefreshDrawColl()
        {
            if (ViewBornManager.Instance.isDrawCollisionBody)
                drawCallText.text = "隐藏碰撞盒";
            else   
                drawCallText.text = "显示碰撞盒"; 
        }       

        private void RefreshHeroNoHurt()
        {
            
        }   

        private void RefreshMonsterNoHurt()
        {
            
        }       

        private void RefresPauseText()
        {
            if (BattleDataManager.Instance.m_EntityWorld == null)
            {
                pauseGameText.text = "暂停游戏";
                return;
            }
            if (BattleDataManager.Instance.m_EntityWorld.IsStart)
                 pauseGameText.text = "暂停游戏";
            else   
                pauseGameText.text = "开始游戏"; 
        }       


        public override void Init()
        {
            BuildSkilllist();
            putSkillDropdown.onValueChanged.AddListener((index) =>
            {
                curSelectId = configIdList[index];
            });

        
        }

        public override void Refresh()
        {
            putSkillDropdown.gameObject.SetActive(true);
            putSkillDropdown.ClearOptions();
            putSkillDropdown.AddOptions(configNameList);            
            if (configIdList.Count > 0)
            {
                putSkillDropdown.SetValueWithoutNotify(0);
                curSelectId = configIdList[0];
            }

            RefreshMonsterNoHurt();
            RefresPauseText();
            RefreshDrawColl();
        }

        private void BuildSkilllist()
        {
            var dataItems = ConfigCenter.SkillGrowCfgColl.DataItems;
            for (int i = 0; i < dataItems.Count; i++)
            {
                var cfg = dataItems[i];
                var skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(cfg.Skill1, 1);                
                if (skillCfg == null)
                    continue;

                var cacheData = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
                string dataName = "NUll";
                if (cacheData != null)
                {
                    dataName = cacheData.SkillName;
                }
                configNameList.Add(dataName);
                configIdList.Add(cfg.Id);
            }
        }
    }
}
#endif  // [disabled]
