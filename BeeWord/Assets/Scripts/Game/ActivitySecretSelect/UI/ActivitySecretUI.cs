using SP.Framework;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ActivitySecretUI : BaseUI
	{
        private ActivityType actType;
        public override bool NeedRelease => false;
		public TagGroup tagGroup;
        public UIObject e_SummonObj; //root/content/e_tower_obj
		public UIObject e_GiftObj; //root/content/e_invasion_obj
		public UIClickEvent e_closeBtn; //root/content/e_close_btn

		protected  void OnCloseBtn()
		{
			CloseUI(true);
		}

		public override void Init()
		{
            actType = DataCenter.ActivitySecretData.ActType;
			tagGroup.SetClickCallback(i =>
			{
				if (i == 2)
				{
					/*if (GameUtils.CheckModuleIsOpen((int)FunctionType.Shadow))
					{
						ActivityShadowController.Instance.SendSyncShadow(DataCenter.ActivityShadowData.ActId, true);
					}*/
				}
			});

			e_closeBtn.AddClickListener(OnCloseBtn);
        }

		public override void Refresh()
		{
			SetTag(); 
			tagGroup.SetLightingIdx(0);
		}

		void SetTag()
		{

		}

		public override void InitEventListener()
		{
			base.InitEventListener();
			DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay,OnCrossDay);	

		}

		public override void RemoveEventListener()
		{
			base.RemoveEventListener();            
			DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay,OnCrossDay);

		}


		void OnCrossDay()
		{
			if (!gameObject.activeSelf) return;

			if (e_SummonObj.gameObject.activeSelf)
			{
                e_SummonObj.Refresh();
            }

            if (e_GiftObj.gameObject.activeSelf)
            {
                e_GiftObj.Refresh();
            }
		}

    }
}
