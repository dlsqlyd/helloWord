using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class WeaponSummonResultUI : WeaponSummonResultUIBase
	{
        public override bool FullScreen => false;

        public CommonSummonBtnsObj SummonBtnsObj;
        public CommonResObj Res1Obj;
        public CommonResObj Res2Obj;

        private Animator uiAnimator;

        private ContentSizeFitter contentSizeFitter;
        private SummonType curSummonType;
        private List<ResultData> rewardDatas;

        private int sId;

        public override void Init()
        {
            base.Init();
            Res1Obj.SetBaseUI(this);
            Res1Obj.Init();
            Res2Obj.SetBaseUI(this);
            Res2Obj.Init();
            uiAnimator = GetComponent<Animator>();
            contentSizeFitter = e_uscroll.content.GetComponent<ContentSizeFitter>();
            SummonBtnsObj.SetBaseUI(this);
            SummonBtnsObj.Init();
            var parentTf = e_uscroll.content;
            var template = parentTf.GetChild(0).GetComponent<WeaponSummonResultUICell>();
            template.SetParentUI(this);
            template.Init();
            rewardDatas = new List<ResultData>();
        }

        public override void Refresh()
        {
            var rewards = (List<RewardData>)uiParams[0];
            CreateDatas(rewards);
            curSummonType = (SummonType)uiParams[1];
            RefreshPanel();

            ManagerCenter.UiMgr.SetClick(true, "weapon_summon_block");
        }

        public override void LanguageChange()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText39);
            SummonBtnsObj.LanguageChange();
        }

        private void RefreshPanel()
        {
            Res1Obj.Refresh();
            Res2Obj.Refresh();
            RefreshRewards();
            SummonBtnsObj.Refresh(curSummonType, false);
        }

        private void CreateDatas(List<RewardData> rewards)
        {
            rewardDatas.Clear();

            for (int i = 0; i < rewards.Count; i++)
            {
                var reward = rewards[i];
                RewardType rType = reward.Type;
                int rId = reward.Id;
                long rNum = reward.Count;
                var oldReward = rewardDatas.Find(r => rType == RewardType.Item && r.Type == rType && r.Id == rId);
                if (oldReward != null)
                {
                    oldReward.Num += rNum;
                }
                else
                {
                    oldReward = new ResultData(reward.Type, reward.Id, reward.Count);
                    rewardDatas.Add(oldReward);
                }
            }

            rewardDatas.Sort((a, b) =>
            {
                if (a.Quality != b.Quality) return b.Quality.CompareTo(a.Quality);
                if (a.Stage != b.Stage) return a.Stage.CompareTo(b.Stage);
                return b.Id.CompareTo(a.Id);
            });
        }

        private void RefreshRewards()
        {
            e_uscroll.verticalNormalizedPosition = 1;
            var parentTf = e_uscroll.content;
            parentTf.SetShowChild(false);
            var template = parentTf.GetChild(0);
            int chidCount = parentTf.childCount;

            int dataCount = rewardDatas.Count;
            contentSizeFitter.enabled = dataCount > 20; // 超过20个就高度进行自动适配
            if (!contentSizeFitter.enabled)
            {
                e_uscroll.content.sizeDelta = new Vector2(e_uscroll.viewport.rect.width, e_uscroll.viewport.rect.height);
            }

            for (int i = 0; i < dataCount; i++)
            {
                var reward = rewardDatas[i];
                WeaponSummonResultUICell cell;
                if (i >= chidCount)
                {
                    var child = GameObject.Instantiate(template);
                    child.SetParent(parentTf);
                    child.localScale = Vector3.one;
                    child.localPosition = Vector3.zero;
                    cell = child.GetComponent<WeaponSummonResultUICell>();
                    cell.SetParentUI(this);
                    cell.Init();
                }
                else
                {
                    var child = parentTf.GetChild(i);
                    cell = child.GetComponent<WeaponSummonResultUICell>();
                    cell.SetParentUI(this);
                    cell.Init();
                }
                cell.gameObject.SetActive(true);
                bool isNew = DataCenter.WeaponData.SummonNewWeapon.Contains(reward.Id);
                cell.Refresh((int)reward.Type, reward.Id, reward.Num, isNew);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(e_uscroll.content);
        }

        // 进入展示召唤结果流程
        private void ShowResults(IList<int> poolIds, Rewards rewards)
        {
            List<RewardData> rewardDatas = new List<RewardData>();
            var weapons = rewards.Weapon;
            foreach (var weapon in weapons)
            {
                RewardData rewardData = new RewardData(RewardType.Weapon, weapon.Key, weapon.Value.Num);
                rewardDatas.Add(rewardData);
            }

            CreateDatas(rewardDatas);
            RefreshPanel();
            //uiAnimator?.Play(0);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            Res1Obj.InitEventListener();
            Res2Obj.InitEventListener();
            SummonBtnsObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponGaCha, HandleRspWeaponGaCha);
        }

        public override void RemoveEventListener()
        {
            Res1Obj.RemoveEventListener();
            Res2Obj.RemoveEventListener();
            SummonBtnsObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponGaCha, HandleRspWeaponGaCha);
        }

        private void HandleRspWeaponGaCha(IMessage message)
        {
            var data = message as RspWeaponGaCha;
            if (data.Status != 0) return;
            ShowResults(null, data.Rewards);
        }

        public class ResultData
        {
            public RewardType Type;
            public int Id;
            public long Num;
            public int Quality;
            public int Stage;
            public ResultData(RewardType type, int id, long num)
            {
                Type = type;
                Id = id;
                Num = num;
                var cfg = ConfigCenter.WeaponCfgColl.GetDataById(id);
                Quality = cfg.Quality;
                Stage = cfg.Tire;
            }
        }
    }
}
