#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Slot.Config;
using SP.Base;
using DH.UIFramework.Paths;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Slot.Game
{
	/// <summary> 通用设置Reward数量 </summary>
	public class CommonRewardCountSettingUI : CommonRewardCountSettingUIBase
	{
		public const string Path = "prefabs/ui/common/common_item_multi_ui.prefab";

		public override bool FullScreen => false;
		public TMP_InputField inputField;
		public RewardCell rewardCell;
		private CommonRewardCountSettingInfo info;
		private int closeSid = 0;

		public override void Init()
		{
			base.Init();
			AddInputClick();
			inputField.onEndEdit.AddListener(OnInputSubmit);
			rewardCell.SetParentUI(this);
			rewardCell.InitShowTipsClickListener();


			inputField.onEndEdit.AddListener(onInputEndEdit);
			inputField.onTextSelection.AddListener(onTextSelection);
			inputField.onSelect.AddListener(onSelect);
			inputField.onValueChanged.AddListener(onInputChanged);
		}

		public override void Refresh()
		{
			info = (CommonRewardCountSettingInfo)uiParams[0];
			RefreshTexts();
			RefreshShowReward();
			SetNum();
			RefreshNumShow();
			// SetScheduleCloseTask();
		}

		public override void OnClose()
		{
			RemoveScheduleCloseTask();
			info = null;
		}

		private void RefreshTexts()
		{
			e_titleTxt.text = info.Title;
			e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
			e_cancelBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
		}

		private void RefreshShowReward()
		{
			rewardCell.Refresh(info.RewardData);
		}

		private void SetNum()
		{
			if (info.CurNum < info.MinNum) info.CurNum = info.MinNum;
			if (info.CurNum > info.MaxNum) info.CurNum = info.MaxNum;
			RefreshNumShow();
			e_tipsTxt.text = info.Tips;//每次数字变化都设置一下tips
		}

		private void OnInputSubmit(string value)
		{
			if (int.TryParse(value, out int result))
			{

				info.CurNum = (result - info.MinNum) / info.StepNum * info.StepNum + info.MinNum;
			}
			SetNum();
		}

		protected override void OnInputAddBtn()
		{
			info.CurNum += info.StepNum;
			SetNum();
		}

		protected override void OnInputReduceBtn()
		{
			info.CurNum -= info.StepNum;
			SetNum();
		}

		protected override void OnInputAddMaxBtn()
		{
			info.CurNum = info.MaxNum;
			SetNum();
		}

		protected override void OnInputReduceMinBtn()
		{
			info.CurNum = 1;
			SetNum();
		}

		protected override void OnConfirmBtn()
		{
			info.OnConfirmCallback?.Invoke(info.CurNum);
			CloseUI();
		}

		protected override void OnBgBtn()
		{
			info.OnCancleCallback?.Invoke();
			CloseUI();
		}
		protected override void OnCancelBtn()
		{
			info.OnCancleCallback?.Invoke();
			CloseUI();
		}


		private void RemoveScheduleCloseTask()
		{
			if (closeSid > 0)
			{
				RETime.Instance.UnSchedule(closeSid);
				closeSid = 0;
			}
		}


		private void AddInputClick()
		{
			var eventTrigger = inputField.gameObject.AddComponent<EventTrigger>();
			UnityAction<BaseEventData> selectEvent = OnInputClicked;

			EventTrigger.Entry onClick = new EventTrigger.Entry()
			{
				eventID = EventTriggerType.PointerClick
			};
			onClick.callback.AddListener(selectEvent);
			eventTrigger.triggers.Add(onClick);
		}

		private void OnInputClicked(BaseEventData data)
		{
			e_curNumTxt.gameObject.SetActive(false);
			inputField.text = info.CurNum.ToString();
		}
		private void onTextSelection(string arg0, int arg1, int arg2)
		{
			//Debug.Log("selection");
			e_curNumTxt.gameObject.SetActive(false);
		}

		private void onInputChanged(string arg0)
		{
			e_curNumTxt.gameObject.SetActive(false);
		}

		private void onSelect(string arg0)
		{
			//Debug.Log("Select");
			e_curNumTxt.gameObject.SetActive(false);
		}


		private void onInputEndEdit(string txt)
		{
			if (txt != "")
			{
				int temp = int.Parse(txt);
				info.CurNum = (int)Mathf.Clamp(temp, 1, info.MaxNum);
			}
			inputField.text = "";
			inputField.DeactivateInputField();
			RefreshNumShow();
		}
		
		private void RefreshNumShow()
        {
			e_curNumTxt.gameObject.SetActive(true);
			e_curNumTxt.text = string.Format("{0}/{1}", GameUtils.Num2Str(info.CurNum), GameUtils.Num2Str(info.MaxNum));        }


		// //计时关闭界面
		// private void SetScheduleCloseTask()
		// {
		// 	RemoveScheduleCloseTask();
		// 	if (info is CommonRewardCountSettingScheduleCloseInfo scheduleCloseInfo && scheduleCloseInfo.CloseTime > 0)
		// 	{
		// 		closeSid = RETime.Instance.CreateSchedule(OnScheduleClose, scheduleCloseInfo.CloseTime, false);
		// 	}
		// }
		// private void OnScheduleClose()
		// {
		// 	if (info is CommonRewardCountSettingScheduleCloseInfo scheduleCloseInfo) scheduleCloseInfo.OnScheduleClose();
		// 	this.CloseUI();
		// }

	}
}




#endif  // [disabled]
