using UnityEngine;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Google.Protobuf;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using UnityEngine.UI;
using SP.Base;
using UIStateObj = UIState;
using BGame.Battle;

namespace Slot.Game
{
    public class ActivityGuardsUI : BaseUI
    {
        public override bool FullScreen => false;
        public override bool NeedRelease => false;
        public TextMeshProUGUI UnlockText;
        public GameObject totalGo;
        public Transform monsterNode;
        public RectTransform petNode;
        public RectTransform petNode2;
        public TextMeshProUGUI monsterNameTxt;
        public TextMeshProUGUI timeTxt;
        public TextMeshProUGUI killTxt;
        public TextMeshProUGUI challengeTxt;
        public TextMeshProUGUI firstLevelTxt;
        public TextMeshProUGUI firstNameTxt;
        public TextMeshProUGUI firstGuildTxt;
        public TextMeshProUGUI secondLevelTxt;
        public TextMeshProUGUI secondNameTxt;
        public TextMeshProUGUI secondGuildTxt;
        public TextMeshProUGUI thirdLevelTxt;
        public TextMeshProUGUI thirdNameTxt;
        public TextMeshProUGUI thirdGuildTxt;
        public TextMeshProUGUI exclusiveTxt;
        public TextMeshProUGUI sharedTxt;
        public TextMeshProUGUI exclusiveAvailableBtnTxt;
        public TextMeshProUGUI sharedAvailableBtnTxt;
        public TextMeshProUGUI exclusiveRecivedBtnTxt;
        public TextMeshProUGUI sharedRecivedBtnTxt;
        public UIClickEvent firstHeadBtn;
        public UIClickEvent secondHeadBtn;
        public UIClickEvent thirdHeadBtn;
        public UIClickEvent helpBtn;
        public UIClickEvent backBtn;
        public UIClickEvent leftArrowBtn;
        public UIClickEvent rightArrowBtn;
        public UIClickEvent challengeBtn;
        public UIClickEvent exclusiveRewardBtn;
        public UIClickEvent sharedRewardBtn;
        public CircleImage firstHeadImg;
        public CircleImage secondHeadImg;
        public CircleImage thirdHeadImg;
        public Image exclusiveRewardImg;
        public Image sharedRewardImg;
        public REScrollRectCommon exclusiveCom;
        public REScrollRectCommon sharedCom;
        public UIStateObj firstState;
        public UIStateObj secondState;
        public UIStateObj thirdState;
        public UIStateObj exclusiveState;
        public UIStateObj sharedState;
        public UIStateObj passState;
        public Image challengeRedPoint;
        public Image exclusiveRewardRedPoint;
        public Image sharedRewardRedPoint;
        public Image leftArrowRedPoint;
        public Image rightArrowRedPoint;
        public UISpineRoleObject characterSpine;
        public Transform safePanel;
        public TextMeshProUGUI FirstRank;
        public TextMeshProUGUI SecondRank;
        public TextMeshProUGUI ThirdRank;
        public TextMeshProUGUI FirstNoneText;
        public TextMeshProUGUI SecondNoneText;
        public TextMeshProUGUI ThirdNoneText;

        private ActivityGuardsDataHub data => DataCenter.GuardData;
        private int curLevelId;
        private ActGruadsCfg actGuardsCfg;
        private List<MonsterCfg> monsterPetCfgs;
        private bool exclusiveRewardAccepted;
        private bool sharedRewardAccepted;
        private int sid;
        private readonly int intervalTime = 10; //10秒请求一次

        private GameObject pet1SpineGo;
        private GameObject pet2SpineGo;

        public override void Init()
        {
            exclusiveCom.baseUI = this;
            sharedCom.baseUI = this;
            firstHeadBtn.AddClickListener(() => OnClickShowPlayerInfo(1));
            secondHeadBtn.AddClickListener(() => OnClickShowPlayerInfo(2));
            thirdHeadBtn.AddClickListener(() => OnClickShowPlayerInfo(3));
            helpBtn.AddClickListener(OnClickHelp);
            backBtn.AddClickListener(()=>{CloseUI(true);});
            leftArrowBtn.AddClickListener(OnLeftArrow);
            rightArrowBtn.AddClickListener(OnRightArrow);
            challengeBtn.AddClickListener(OnChallenge);
            exclusiveRewardBtn.AddClickListener(OnExclusiveReward);
            sharedRewardBtn.AddClickListener(OnSharedReward);
            exclusiveCom.SetOnInstantiateCellAction(OnExclusiveRewardInit);
            exclusiveCom.SetRefreshAction(OnExclusiveRewardRefresh);
            sharedCom.SetOnInstantiateCellAction(OnSharedRewardInit);
            sharedCom.SetRefreshAction(OnSharedRewardRefresh);
            var pos = safePanel.localPosition;
            safePanel.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);

            monsterPetCfgs = new List<MonsterCfg>();
        }

        public override void Refresh()
        {
            RefreshTexts();

            curLevelId = Mathf.Min(data.ChallengeId, ConfigCenter.ActGruadsCfgColl.DataItems[ConfigCenter.ActGruadsCfgColl.Count - 1].Id);
            RefreshPanel();
            CreateTimeSchedule();
        }

        private void RefreshTexts()
        {
            // FirstRank.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips20, 1);
            // SecondRank.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips20, 2);
            // ThirdRank.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips20, 3);

            // FirstNoneText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips7);
            // SecondNoneText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips7);
            // ThirdNoneText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips7);

            // exclusiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips10);
            // sharedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips11);
            // killTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips18);
        }

        private void OnExclusiveRewardInit(BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            cell.SetParentUI(this);
            cell.InitShowTipsClickListener();
        }

        private void OnExclusiveRewardRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            cell.Refresh(actGuardsCfg.VipReward[idx], exclusiveRewardAccepted);
        }

        private void OnSharedRewardInit(BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            cell.SetParentUI(this);
            cell.InitShowTipsClickListener();
        }

        private void OnSharedRewardRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            cell.Refresh(actGuardsCfg.ProcessReward[idx], sharedRewardAccepted);
        }

        private void OnClickHelp()
        {
     
        }

        private void OnLeftArrow()
        {
            curLevelId--;
            RefreshPanel();
        }

        private void OnRightArrow()
        {
            curLevelId++;
            RefreshPanel();
        }

        private void OnChallenge()
        {
            if (data.ChallengeTimes <= 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText15));
            }
            else
            {
                GuardsController.Instance.StartGuardsChallenge();
            }
        }

        private void OnClickShowPlayerInfo(int rank)
        {
            if (!data.RankDic.TryGetValue(curLevelId, out List<NormalRankInfo> value)) return;
            if (value.Count < rank) return;
            var playerInfo = value[rank - 1];
            GameUtils.OpenPlayerSimpleInfo(playerInfo.RoleDigest.RoleId);
        }

        private void OnExclusiveReward()
        {
            if (data.ExclusiveReward[curLevelId] == 0)
            {
                GuardsController.Instance.SendReqDrawFirstPassReward(curLevelId);
            }
            else
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips12));
            }
        }

        private void OnSharedReward()
        {
            if (data.SharedReward[curLevelId] == 0)
            {
                GuardsController.Instance.SendReqDrawProcessReward(curLevelId);
            }
            else
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips14));
            }
        }

        private bool CheckIsFirstPassPlayer(out int rankCount)
        {
            bool bFirstPassPlayer = false;
            rankCount = 0;
            if (data.RankDic.TryGetValue(curLevelId, out List<NormalRankInfo> ranks))
            {
                rankCount = ranks.Count;
                for (int i = 0; i < rankCount; i++)
                {
                    var rank = ranks[i];
                    if (rank.RoleDigest.RoleId == DataCenter.RoleData.CurRole.Id)
                    {
                        bFirstPassPlayer = true;
                        break;
                    }
                }
            }

            return bFirstPassPlayer;
        }

        public void CreateTimeSchedule()
        {
            if (sid > 0)
            {
                RETime.Instance.UnSchedule(sid);
                sid = 0;
            }

            sid = RETime.Instance.CreateSchedule(() =>
            {
                if (gameObject.activeSelf)
                {
                    GuardsController.Instance.SendReqSyncRankEnterPage();
                }
            }, intervalTime, true);
        }

        public void RefreshPanel()
        {
            totalGo.gameObject.SetActive(true);
            RefreshCfg();
            RefreshTime();
            RefreshRank();
            RefreshMonster();
            RefreshMonsterPet();
            RefreshArrow();
            RefreshPassState();
            RefreshExclusiveReward();
            RefreshSharedReward();
            RefreshRedPoint();
        }

        private void RefreshCfg()
        {
            actGuardsCfg = ConfigCenter.ActGruadsCfgColl.GetDataById(curLevelId);
            monsterPetCfgs.Clear();
            var monsterIds = actGuardsCfg.MonsterId;
            for (int i = 1; i < monsterIds.Count; i++)
            {
                int monsterId = monsterIds[i];
                var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
                monsterPetCfgs.Add(cfg);
            }
            // UnlockText.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss5), actGuardsCfg.PlayerLevel);
        }

        private void RefreshTime()
        {
            string strTime = GameUtils.FormatTime(data.Cd);
            // timeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss1, strTime);
        }

        public void RefreshRank()
        {
            firstState.SetState("none");
            secondState.SetState("none");
            thirdState.SetState("none");
            if (!data.RankDic.TryGetValue(curLevelId, out List<NormalRankInfo> value))
            {
                return;
            }

            if (value.Count >= 1)
            {
                var playerInfo = value[0];
                
                firstState.SetState("have");
                GameUtils.SetPlayerInfo(this, playerInfo.RoleDigest, firstHeadImg, firstNameTxt, firstLevelTxt);
                string guildName = playerInfo.RoleDigest.GuildName;
                int title = playerInfo.RoleDigest.Title;
                if (title == 0)
                {
                    firstGuildTxt.gameObject.SetActive(false);
                }
                else
                {
                    firstGuildTxt.gameObject.SetActive(true);
                    GameUtils.SetTitle(this, title, firstGuildTxt);
                }
            }

            if (value.Count >= 2)
            {
                var playerInfo = value[1];
                secondState.SetState("have");
                GameUtils.SetPlayerInfo(this, playerInfo.RoleDigest, secondHeadImg, secondNameTxt, secondLevelTxt);
                string guildName = playerInfo.RoleDigest.GuildName;
                int title = playerInfo.RoleDigest.Title;
                if (title == 0)
                {
                    secondGuildTxt.gameObject.SetActive(false);
                }
                else
                {
                    secondGuildTxt.gameObject.SetActive(true);
                    GameUtils.SetTitle(this, title, secondGuildTxt);
                }
            }

            if (value.Count >= 3)
            {
                var playerInfo = value[2];
                thirdState.SetState("have");
                thirdNameTxt.text = playerInfo.RoleDigest.Name;
                GameUtils.SetPlayerInfo(this, playerInfo.RoleDigest, thirdHeadImg, thirdNameTxt, thirdLevelTxt);
                string guildName = playerInfo.RoleDigest.GuildName;
                int title = playerInfo.RoleDigest.Title;
                if (title == 0)
                {
                    thirdGuildTxt.gameObject.SetActive(false);
                }
                else
                {
                    thirdGuildTxt.gameObject.SetActive(true);
                    GameUtils.SetTitle(this, title, thirdGuildTxt);
                }
            }
        }

        private void RefreshMonster()
        {
            monsterNameTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, actGuardsCfg.BossLevelShow)} {ConfigCenter.GetGlobalString(actGuardsCfg.BossName)}";
            characterSpine.SetAnimation(0, "idle", true); 
            characterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(actGuardsCfg.BossShow.ToArray()), actGuardsCfg.BossFlyShow);
            characterSpine.SetShadowActive(true);
        }

        private void RefreshMonsterPet()
        {
            petNode.SetActive(false);
            petNode2.SetActive(false);
            for (int i = 0; i < monsterPetCfgs.Count; i++)
            {
                var cfg = monsterPetCfgs[i];
                string model = cfg.Model;
                if (i == 0)
                {
                    LoadPetSpine(pet1SpineGo, petNode, model, cfg);
                }
                else if(i == 1)
                {
                    LoadPetSpine(pet2SpineGo, petNode2, model, cfg);
                }
            }
        }

        public void RefreshArrow()
        {
            leftArrowBtn.gameObject.SetActive(true);
            rightArrowBtn.gameObject.SetActive(true);
            var minId = ConfigCenter.ActGruadsCfgColl.DataItems[0].Id;
            var maxId = ConfigCenter.ActGruadsCfgColl.DataItems[ConfigCenter.ActGruadsCfgColl.Count - 1].Id;
            if (curLevelId == minId)
            {
                leftArrowBtn.gameObject.SetActive(false);
            }

            if (curLevelId == maxId)
            {
                rightArrowBtn.gameObject.SetActive(false);
            }
        }

        public void RefreshPassState()
        {
            if (curLevelId < data.ChallengeId)
            {
                passState.SetState("kill");
            }
            else if (curLevelId == data.ChallengeId)
            {
                if (DataCenter.RoleData.RoleLv < actGuardsCfg.PlayerLevel)
                    passState.SetState("preview");
                else
                {
                    passState.SetState("challenge");
                    var maxChallengeNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_gruads_daily_times).Value;
                    // challengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText5, data.ChallengeTimes, maxChallengeNum);
                }
            }
            else
            {
                passState.SetState("preview");
                UnlockText.gameObject.SetActive(false);
            }
        }

        public void RefreshExclusiveReward()
        {
            if (data.ExclusiveReward[curLevelId] >= 1)
            {
                exclusiveState.SetState("accepted");
                exclusiveRewardAccepted = true;
                 exclusiveRecivedBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips12);
            }
            else
            {
                exclusiveState.SetState("available");
                exclusiveRewardAccepted = false;
                if (data.ExclusiveReward[curLevelId] == 0)
                {
                    GameUtils.SetGrey(exclusiveRewardImg, 0);
                    ColorUtility.TryParseHtmlString("#efd584ff", out Color color);
                    exclusiveAvailableBtnTxt.color = color;
                    // exclusiveAvailableBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
                }
                else
                {
                    GameUtils.SetGrey(exclusiveRewardImg, 10);
                    ColorUtility.TryParseHtmlString("#BCBCBCFF", out Color color);
                    exclusiveAvailableBtnTxt.color = color;
                    // exclusiveAvailableBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips17);
                    bool bFirstPassPlayer = CheckIsFirstPassPlayer(out int rankNum);
                    if (rankNum == DataCenter.GuardData.passNum && !bFirstPassPlayer)
                    {
                        exclusiveState.SetState("accepted");
                        exclusiveRewardAccepted = true;
                        // exclusiveRecivedBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips13);
                    }
                }
            }

            exclusiveCom.RefillCells(actGuardsCfg.VipReward.Count);
        }

        public void RefreshSharedReward()
        {
            if (data.SharedReward[curLevelId] >= 1)
            {
                sharedState.SetState("accepted");
                sharedRewardAccepted = true;
                sharedRecivedBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips12);
            }
            else
            {
                sharedState.SetState("available");
                sharedRewardAccepted = false;
                if (data.SharedReward[curLevelId] == 0)
                {
                    GameUtils.SetGrey(sharedRewardImg, 0);
                    ColorUtility.TryParseHtmlString("#efd584ff", out Color color);
                    sharedAvailableBtnTxt.color = color;
                    // sharedAvailableBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
                }
                else
                {
                    GameUtils.SetGrey(sharedRewardImg, 10);
                    ColorUtility.TryParseHtmlString("#BCBCBCFF", out Color color);
                    sharedAvailableBtnTxt.color = color;
                    // sharedAvailableBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips17);
                }
            }

            sharedCom.RefillCells(actGuardsCfg.ProcessReward.Count);
        }

        public void RefreshRedPoint()
        {
            challengeRedPoint.gameObject.SetActive(false);
            exclusiveRewardRedPoint.gameObject.SetActive(false);
            sharedRewardRedPoint.gameObject.SetActive(false);
            leftArrowRedPoint.gameObject.SetActive(false);
            rightArrowRedPoint.gameObject.SetActive(false);

            if (data.ChallengeRedPoint())
            {
                challengeRedPoint.gameObject.SetActive(true);
            }

            if (data.ExclusiveReward[curLevelId] == 0)
            {
                exclusiveRewardRedPoint.gameObject.SetActive(true);
            }

            if (data.SharedReward[curLevelId] == 0)
            {
                sharedRewardRedPoint.gameObject.SetActive(true);
            }

            foreach (var item in data.ExclusiveReward)
            {
                if (item.Key < curLevelId && item.Value == 0)
                {
                    leftArrowRedPoint.gameObject.SetActive(true);
                }

                if (item.Key > curLevelId && item.Value == 0)
                {
                    rightArrowRedPoint.gameObject.SetActive(true);
                }
            }

            foreach (var item in data.SharedReward)
            {
                if (item.Key < curLevelId && item.Value == 0)
                {
                    leftArrowRedPoint.gameObject.SetActive(true);
                }

                if (item.Key > curLevelId && item.Value == 0)
                {
                    rightArrowRedPoint.gameObject.SetActive(true);
                }
            }
        }

        #region 加载宠物

        private void LoadPetSpine(GameObject spineGo, RectTransform parentTf, string mode, MonsterCfg cfg)
        {
            parentTf.gameObject.CheckSetActive(true);
            for (int i = 0; i < parentTf.childCount; i++)
            {
                Destroy(parentTf.GetChild(i).gameObject);
            }

            if (spineGo != null)
            {
                ReleaseGameObject(spineGo);
                spineGo = null;
            }

            string uipath = string.Format(GameConst.MonsterUISpinesPath, mode);
            InstantiateGameObjectAsync(uipath, parentTf, (go) =>
            {
                if (go == null)
                {
                    return;
                }

                if (spineGo != null)
                {
                    ReleaseGameObject(spineGo);
                    spineGo = null;
                }

                spineGo = go;
                spineGo.name = mode;
            });
        }

        private void ClearPetsObject()
        {
            for (int i = 0; i < petNode.childCount; i++)
            {
                Destroy(petNode.GetChild(i).gameObject);
            }

            for (int i = 0; i < petNode2.childCount; i++)
            {
                Destroy(petNode2.GetChild(i).gameObject);
            }

            if (pet1SpineGo != null)
            {
                ReleaseGameObject(pet1SpineGo);
                pet1SpineGo = null;
            }

            if (pet2SpineGo != null)
            {
                ReleaseGameObject(pet2SpineGo);
                pet2SpineGo = null;
            }
        }


        #endregion

        public override void OnClose()
        {
            if (sid > 0)
            {
                RETime.Instance.UnSchedule(sid);
                sid = 0;
            }

            ClearPetsObject();
        }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncRankEnterPage, HandleRspSyncRankEnterPage);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFirstPassReward, HandleRspDrawFirstPassReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawProcessReward, HandleRspDrawProcessReward);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncRankEnterPage, HandleRspSyncRankEnterPage);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFirstPassReward, HandleRspDrawFirstPassReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawProcessReward, HandleRspDrawProcessReward);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }

        private void HandleRspSyncRankEnterPage(IMessage message)
        {
            var data = message as RspSyncRankEnterPage;
            if (data.Status != 0)
            {
                return;
            }
            totalGo.gameObject.SetActive(true);
            RefreshPanel();
        }

        private void HandleRspDrawFirstPassReward(IMessage message)
        {
            var data = message as RspDrawFirstPassReward;
            if (data.Status != 0)
            {
                return;
            }

            GameUtils.ShowServerRewards(data.Rewards);
            RefreshPanel();
        }

        private void HandleRspDrawProcessReward(IMessage message)
        {
            var data = message as RspDrawProcessReward;
            if (data.Status != 0)
            {
                return;
            }

            GameUtils.ShowServerRewards(data.Rewards);
            RefreshPanel();
        }


        private void HandleActivityEnd(int actId)
        {
            if (actId != data.ActId || ManagerCenter.UiMgr.messageBoxUI.canvas.enabled) return;

            string strContent = "";//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityEnd);
            var boxParam = new MessageBoxParam(strContent, MessageBoxType.OkOnly, () =>
            {
                CloseUI();
            });
            ManagerCenter.UiMgr.ShowMessageBox(boxParam);
        }
    }
}