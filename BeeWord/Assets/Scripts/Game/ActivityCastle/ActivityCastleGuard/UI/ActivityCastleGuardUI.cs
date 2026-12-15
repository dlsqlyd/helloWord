using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Spine.Unity;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using System;
using System.Collections.Generic;
using BGame.Battle;

namespace Slot.Game
{
	public class ActivityCastleGuardUI : ActivityCastleGuardUIBase
	{
        public override bool FullScreen => false;

        public CommonRes1Obj ResTicket;
        public UISpineRoleObject CharacterSpine;
        public UIPreRewardsObj RewardsObj;

        private ActivityCastleDataHub dataHub => DataCenter.ActivityCastleData;

        private int joinCastleId;
        private ActivityCastleFightCfg castleCfg;
        private MonsterCfg monsterPetCfg;

        private Action ticketBtnCallBack;
        private GameObject pet1SpineGo;
        private GameObject pet2SpineGo;

        private MonsterCfg monsterCfg;
        private List<MonsterCfg> monsterPetCfgs;

        public override void Init()
        {
            base.Init();
            RewardsObj.Init();
            RewardsObj.baseUI = this;
            ResTicket.SetBaseUI(this);
            ResTicket.Init();
            ResTicket.e_iconBtn.AddClickListener(OnClickTicketAdd);

            monsterPetCfgs = new List<MonsterCfg>();
        }

        public override void Refresh()
        {
            joinCastleId = (int)uiParams[0];
            ticketBtnCallBack = (Action)uiParams[1];
            castleCfg = ConfigCenter.ActivityCastleFightCfgColl.GetDataById(joinCastleId);
            ResTicket.Refresh();
            RefreshTexts();
            RefreshCfg();
            RefreshMonster();
            RefreshMonsterPet();
            RefreshPreRewards();
            RefreshCostNode();
            RefreshPower();
        }

        private void RefreshTexts()
        {
        //     e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText11);
        //     e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText3);
        //     e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter1);
        }

        private void RefreshCfg()
        {
            monsterPetCfgs.Clear();
            var monsterIds = castleCfg.MonsterId;
            monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterIds[0]);

            for (int i = 1; i < monsterIds.Count; i++)
            {
                int monsterId = monsterIds[i];
                var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
                monsterPetCfgs.Add(cfg);
            }
        }

        private void RefreshPower()
        {
            if (monsterCfg == null) return;
            var template = ConfigCenter.TemplateCfgColl.GetDataById(monsterCfg.AttrbTemp);
            if (template == null) return;

            Dictionary<int, long> attrs = new Dictionary<int, long>();
            var AttrConfigs = ConfigCenter.AttributesCfgColl.DataItems;
            int count = AttrConfigs.Count;
            for (int i = 0; i < count; i++)
            {
                AttributesCfg cfg = AttrConfigs[i];
                string attrFieldName = FirstLetterToUpper(cfg.Attrib);
                int attrId = cfg.Id;
                long value = GetConfigAttrValue(template, attrFieldName);
                attrs.Add(attrId, value);
            }

            long power = BattleCalcUtils.GetExtraAttrs(attrs);
            e_bossPowerTxt.text = GameUtils.Num2Str(power);
        }

        private string FirstLetterToUpper(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            if (str.Length > 1)
            {
                return char.ToUpper(str[0]) + str.Substring(1);
            }

            return str.ToUpper();
        }

        public long GetConfigAttrValue<T>(T config, string propertyName)
        {
            var type = config.GetType();

            var property = type.GetProperty(propertyName);
            if (ReferenceEquals(null, property))
            {
                return 0;
            }

            var fieldValue = property.GetValue(config, null);
            if (ReferenceEquals(null, fieldValue))
            {
                return 0;
            }

            return long.Parse(fieldValue.ToString());
        }


        private void RefreshCostNode()
        {
            int remainFreeTime = dataHub.GetRemainFreeTime();
            if (remainFreeTime > 0)
            {
                ResTicket.SetId(ItemConst.ActCastleTicket);
                // ResTicket.e_itemNumTxt.text = $"<color={GameConst.Green2Golor}>{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips4)}</color>";
            }
            else
            {
                ResTicket.SetData(ItemConst.ActCastleTicket, dataHub.needCostTicket, this);
            }
        }

        private void RefreshMonster()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(castleCfg.BossName);
            CharacterSpine.SetAnimation(0, "idle", true);
            CharacterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(castleCfg.BossShow.ToArray()), castleCfg.BossFlyShow);
            CharacterSpine.SetShadowActive(true);
        }

        private void RefreshMonsterPet()
        {
            e_petOneRtf.SetActive(false);
            e_petTwoRtf.SetActive(false);
            for (int i = 0; i < monsterPetCfgs.Count; i++)
            {
                var cfg = monsterPetCfgs[i];
                string model = cfg.Model;
                if (i == 0)
                {
                    LoadPetSpine(pet1SpineGo, e_petOneRtf, model, cfg);
                }
                else if (i == 1)
                {
                    LoadPetSpine(pet2SpineGo, e_petTwoRtf, model, cfg);
                }
            }
        }

        private void RefreshPreRewards()
        {
            RewardsObj.RefreshRewards(castleCfg.GuardReward);
        }

        private void OnClickTicketAdd()
        {
            ticketBtnCallBack?.Invoke();
            CloseUI();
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
            for (int i = 0; i < e_petOneRtf.childCount; i++)
            {
                Destroy(e_petOneRtf.GetChild(i).gameObject);
            }

            for (int i = 0; i < e_petTwoRtf.childCount; i++)
            {
                Destroy(e_petTwoRtf.GetChild(i).gameObject);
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


        protected override void OnCloseBtn()
        {
            CloseUI();
        }

     /*   protected override void OnCostIconBtn()
        {
            string rewardName = GameUtils.GetRewardNameAndDesc(ItemConst.ActCastleTicket, (int)RewardType.Item, out string rewardDesc);
            var cfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.ActCastleTicket);
            var pos = e_costIconBtn.transform.position;
            var tipPos = new Vector3(pos.x, pos.y - 1, pos.z);

            var tipsData = new CommonIconTipsUI.IconTipsData()
            {
                Num = 0,
                Name = rewardName,
                Desc = rewardDesc,
                Pos = tipPos,
                ItemCfg = cfg
            };
            CommonPopUIController.Instance.OpenIconTips(tipsData);
        }*/

        protected override void OnChallengeBtn()
        {
            if (ActivityController.Instance.CheckCastleCanHaveTicket(true))
            {
                ActivityController.Instance.SendInitMonsterCastle(dataHub.ActId, joinCastleId);
            }
        }

        public override void InitEventListener()
        {
            ResTicket.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspInitMonsterCastle, HandleRspInitMonsterCastle);
        }

        public override void RemoveEventListener()
        {
            ResTicket.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspInitMonsterCastle, HandleRspInitMonsterCastle);
        }

        private void HandleRspInitMonsterCastle(IMessage message)
        {
            var data = message as RspInitMonsterCastle;
            if (data.Status != 0) return;

            DataCenter.ActivityCastleData.curFightCastleId = data.JoinCastleId;
            ActivityController.Instance.StartCastlePVEBattle(data.JoinCastleId);

        }

    }
}
