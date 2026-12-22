#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using SP.Framework;
using TMPro;
using Slot.Data;
using Qd.Proto;
using Google.Protobuf;
using UnityEngine.UI;
using BGame.Battle;
using Slot.Config;
using Slot.Game.Match3;
using System;
using System.Collections.Generic;
using System.Text;

namespace Slot.Game
{
    public class GmSendUI : BaseUI
    { 

        public TextMeshProUGUI desc;
        public TextMeshProUGUI sendText;
        public TMP_InputField inputField1;
        public TMP_InputField inputField2;
        public TMP_InputField inputField3;
        public TMP_Dropdown dropdown;
        public UIClickEvent bgBtn;
        public UIClickEvent sendBtn;

        private const int FormationHeroStar = 1; // GM发送到城墙占位的英雄统一使用的星级

        private readonly List<string> formationPositionNames = new List<string>(); // 占位下拉选项文本

        private Gm gm;

        public override void Init()
        {
            bgBtn.AddClickListener(() =>
            {
                CloseUI();
            });

            sendBtn.AddClickListener(() =>
            {
                if (gm.localGmType == GMLocalType.SendHeroToFormation)
                {
                    OnSendHeroToFormationClick();
                    return;
                }

                if (gm.localGmType == GMLocalType.AddMatchSteps)
                {
                    OnAddMatchStepsClick();
                    return;
                }

                if (gm.gmType == GMType.ChangeBattleMode)
                {

                    BattleDataManager.Instance.BattleMode = (BattleMode)Convert.ToInt32(inputField1.text);
                    ManagerCenter.UiMgr.CloseUI(GmController.Instance.GmUiPath);
                    CloseUI();
                }
                else
                {
                    GmController.Instance.SendGm(gm.gmType, GetGmParam());
                }
            });
            dropdown.onValueChanged.AddListener((index) =>
            {
                // 本地gm的占位下拉只表达目标站位 不回填输入框
                if (gm.localGmType != GMLocalType.None)
                    return;
                inputField1.text = gm.configIdList[index];
            });
        }

        public override void Refresh()
        {
            int gmIndex = (int)uiParams[0];
            gm = DataCenter.GmData.gmList[gmIndex];
            gm.BuildConfigData();
            desc.text = gm.gmDesc;
            if (gm.localGmType != GMLocalType.None)
                sendText.text = "发送";
            else if (gm.gmType == GMType.ChangeBattleMode)
                sendText.text = "确认";
            else
                sendText.text = "发送gm";
            inputField1.gameObject.SetActive(gm.customParamNum >= 1);
            inputField2.gameObject.SetActive(gm.customParamNum >= 2);
            inputField3.gameObject.SetActive(gm.customParamNum >= 3);
            inputField1.text = "";
            inputField2.text = "";
            inputField3.text = "";

            if (gm.localGmType == GMLocalType.SendHeroToFormation)
            {
                RefreshFormationPositionDropdown();
                return;
            }

            if (gm.localGmType == GMLocalType.AddMatchSteps)
            {
                dropdown.gameObject.SetActive(false);
                return;
            }

            if (gm.configNameList.Count == 0)
            {
                dropdown.gameObject.SetActive(false);
                return;
            }

            dropdown.gameObject.SetActive(true);
            dropdown.ClearOptions();
            dropdown.AddOptions(gm.configNameList);
            inputField1.text = gm.configIdList[0];
        }


        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGm, HandleGm);
        }

        // 按Const配置的上阵位数量构建占位下拉 站位数量由策划在Const里自由配置
        private void RefreshFormationPositionDropdown()
        {
            int positionCount = FormationUtils.GetConfiguredPositionCount();
            formationPositionNames.Clear();
            for (int i = 0; i < positionCount; i++)
                formationPositionNames.Add($"占位{i + 1}");

            dropdown.gameObject.SetActive(true);
            dropdown.ClearOptions();
            dropdown.AddOptions(formationPositionNames);
            dropdown.SetValueWithoutNotify(0);
        }

        // 本地执行 把输入框中的HeroMerge英雄送到下拉选中的城墙占位
        private void OnSendHeroToFormationClick()
        {
            if (!int.TryParse(inputField1.text, out int heroMergeId) || heroMergeId <= 0)
            {
                GameUtils.ShowToast("请输入有效的英雄HeroMerge配置id");
                return;
            }
            if (ConfigCenter.HeroMergeCfgColl?.GetDataById(heroMergeId) == null)
            {
                GameUtils.ShowToast($"英雄HeroMerge配置不存在 Id={heroMergeId}");
                return;
            }

            int positionIndex = dropdown.value;
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world?.Sim != null && world.Sim.SimBattleMode == BattleMode.PVELineMain)
            {
                if (!BattleController.Instance.GmSetAdventureFormationHero(positionIndex, heroMergeId, FormationHeroStar))
                    return;
                GameUtils.ShowToast($"已把英雄{heroMergeId}送入占位{positionIndex + 1}");
                return;
            }

            MainMatchUI matchUI = ManagerCenter.UiMgr.GetUI(MatchController.MatchMainUIPath) as MainMatchUI;
            if (matchUI == null)
            {
                GameUtils.ShowToast("当前不在三消布阵界面或冒险战斗中");
                return;
            }

            if (!MatchController.Instance.GmSetAdventureFormationHero(positionIndex, heroMergeId, FormationHeroStar))
                return;
            matchUI.RefreshFormationSlotByGm(positionIndex);
            GameUtils.ShowToast($"已把英雄{heroMergeId}布置到占位{positionIndex + 1}");
        }

        // 本地增加当前棋盘步数 通过棋盘既有事件刷新界面
        private void OnAddMatchStepsClick()
        {
            if (inputField1 == null)
            {
                UnityEngine.Debug.LogError("GM增加三消步数缺少inputField1绑定", this);
                GameUtils.ShowToast("GM步数输入框缺失");
                return;
            }
            if (!int.TryParse(inputField1.text, out int additionalSteps) || additionalSteps <= 0)
            {
                GameUtils.ShowToast("请输入要增加的步数 正整数");
                return;
            }

            MainMatchUI matchUI = ManagerCenter.UiMgr?.GetUI(MatchController.MatchMainUIPath) as MainMatchUI;
            GameManager gameManager = GameManager.GetInstance;
            if (matchUI == null || matchUI.closed || !matchUI.isActiveAndEnabled
                || gameManager == null || !gameManager.isActiveAndEnabled)
            {
                GameUtils.ShowToast("当前不在三消界面");
                return;
            }
            if (!gameManager.CanAcceptInput)
            {
                GameUtils.ShowToast("请等待三消棋盘恢复可操作后再增加步数");
                return;
            }
            if (additionalSteps > int.MaxValue - gameManager.RemainingMatchSteps)
            {
                GameUtils.ShowToast("增加后的剩余步数超出整数上限");
                return;
            }

            if (!gameManager.GmAddRemainingMatchSteps(additionalSteps))
                return;
            GameUtils.ShowToast($"已增加{additionalSteps}步 当前剩余{gameManager.RemainingMatchSteps}步");
        }

        private string GetGmParam()
        {
            string param1 = inputField1.text;
            string param2 = inputField2.text;
            string param3 = inputField3.text;
            if(gm.gmType == GMType.AddHero || gm.gmType == GMType.AddBattleCar)
            {
                if (string.IsNullOrEmpty(param1))
                    return "";
                if(string.IsNullOrEmpty(param2))
                    return param1;
                long num = long.Parse(param2);
                StringBuilder result = new StringBuilder();
                for(long i = 0;i<num;i++)
                {
                    result.Append(param1+","); 
                }
                result = result.Remove(result.Length - 1,1); 
                return result.ToString();
            } 
            
            if (string.IsNullOrEmpty(param1))
            {
                return "";
            }
            if (string.IsNullOrEmpty(param2))
            {
                return param1;
            }
            if (string.IsNullOrEmpty(param3))
            {
                return param1 + ":" + param2;
            }
            return param1 + ":" + param2 + ":" + param3;
        }

        private void HandleGm(IMessage message)
        {
            CloseUI();
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGm, HandleGm);
        }
    }
}

#endif  // [disabled]
