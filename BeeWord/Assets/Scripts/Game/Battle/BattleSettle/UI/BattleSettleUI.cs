using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleSettleUI : BattleSettleUIBase
	{
		public override bool FullScreen => false;
		public GameObject e_rewardGo;
		private List<CommonItemObj> _commonItemObjs = new();
		private List<RewardData> rewardL;
		private bool isGotoMain;
		public override void Refresh()
		{
			base.Refresh();
			string titleTxt = uiParams[0] as string;
			string topTips = uiParams[1] as string;
			rewardL = uiParams[2] as List<RewardData>;
			isGotoMain = (bool)uiParams[3];
			MergeAndSortReward();

			e_topTipsTxt.text = topTips;
			GameUtils.SetLanImage(this, e_titleImg, "reward_img_title");
			// e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill16);

			for (int i = 0; i < rewardL.Count; i++)
			{
				CommonItemObj obj = GetCommonItemObj(i);
				obj.SetData(rewardL[i]);
				obj.gameObject.CheckSetActive(true);
			}

			//隐藏多余的
			for (int i = rewardL.Count; i < _commonItemObjs.Count; i++)
			{
				_commonItemObjs[i].gameObject.CheckSetActive(false);
			}

			//播放音效
			ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiGetreward);
		}

		void MergeAndSortReward()
		{
			Dictionary<int, RewardData> rewardDic = new Dictionary<int, RewardData>();
			foreach (var reward in rewardL)
			{
				if (!rewardDic.TryAdd(reward.Id, reward))
					rewardDic[reward.Id].Count += reward.Count;
			}
			rewardL.Clear();
			foreach (var kv in rewardDic)
			{
				rewardL.Add(kv.Value);
			}
			rewardL.Sort((a, b) =>
			{
				var aQlt = GameUtils.GetRewardQlt(a);
				var bQlt = GameUtils.GetRewardQlt(b);
				if (aQlt != bQlt)
				{
					return aQlt - bQlt;
				}
				if (a.Count != b.Count)
				{
					return (int)(b.Count - a.Count);
				}
				return a.Id - b.Id;
			});
		}

		private CommonItemObj GetCommonItemObj(int index)
		{
			if (index >= _commonItemObjs.Count)
			{
				GameObject go = Instantiate(e_rewardGo, e_contentRtf, false);
				CommonItemObj obj = go.GetComponent<CommonItemObj>();
				obj.SetParentUI(this);
				_commonItemObjs.Add(obj);
			}
			return _commonItemObjs[index];
		}

		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
			if (isGotoMain)
				DungeonController.Instance.GotoMainBattle();
		}
	}
}
