using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;


namespace Slot.Game
{
	public class GeniusUIGeniusCell : GeniusUIGeniusCellBase
	{
		private	TalentAttributesCfg CurCfg;
		private int CurIdx;
		private GeniusUI GeniusUI;
		public GameObject effect;
		public TMP_InputField numInput;
		
		public override void Init()
		{
			base.Init();
			e_delBtn.AddLongClickListener(OnDelBtn, 0.1f, true);
			e_addBtn.AddLongClickListener(OnAddBtn, 0.1f, true);
			numInput.onEndEdit.AddListener(OnNumInputEndEdit);
			numInput.onSelect.AddListener(OnNumInputSelect);
        }

		public void Refresh(TalentAttributesCfg cfg, int index, GeniusUI geniusUI)
        {
            effect.SetActive(false);
            CurCfg = cfg;
            CurIdx = index;
            GeniusUI = geniusUI;
            e_normalBgImg.gameObject.SetActive(index % 2 == 0);
            RefreshText();
            RefreshBtn();
            if (DataCenter.GeniusData.IsChangeGeniusData(cfg.Id))
            {
                effect.SetActive(true);
                DataCenter.GeniusData.RemoveChangeGeniusData(cfg.Id);
            }
        }

        private void RefreshText()
        {
			if (CurCfg == null)
				return;

            AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(CurCfg.AttributesId);
            baseUI.SetImageSprite(e_attrIconImg, GameConst.IconAttributePath, attributesCfg.Icon);
            AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(CurCfg.AttributesId);
            int geniusNum = DataCenter.GeniusData.GetGeniusCopyNum(CurCfg.Id);
            if (attributesCfg.AttribType == 1)
                e_attrNameTxt.text = string.Format("{0} +{1}", languageCfg.AttribName, geniusNum * CurCfg.AddedValue);
            else
                e_attrNameTxt.text = string.Format("{0} +{1}%", languageCfg.AttribName, geniusNum * CurCfg.AddedValue / 10f);
            if (CurCfg.TalentCost >= 99999)
                e_numTxt.text = geniusNum.ToString();
            else
            {
                e_numTxt.text = string.Format("{0}/{1}", geniusNum, CurCfg.TalentCost);
            }
        }

        public void RefreshSelf()
		{
			if (CurCfg != null)
			{
				Refresh(CurCfg, CurIdx, GeniusUI);
			}
		}

		public void RefreshBtn()
		{
			int curNum = DataCenter.GeniusData.GetGeniusCopyNum(CurCfg.Id);
			SetBtnGrey(e_delBtn, curNum <= 0, false);
			if (CurCfg.TalentCost >= 99999)
				SetBtnGrey(e_addBtn, false, true);
			else
				SetBtnGrey(e_addBtn, curNum >= CurCfg.TalentCost, true);
		}

		private void SetBtnGrey(UIClickEvent click, bool isgrey, bool isAddBtn)
		{
			if (isgrey)
			{
				click.ClearLongClickSId();
				GeniusUI.SetImageSprite(click.GetComponent<Image>(),  GameConst.ImageCommonPath, isAddBtn ? "common_btn_add2" : "common_btn_minus2");
				// click.enabled = false;
			}
			else
			{
				GeniusUI.SetImageSprite(click.GetComponent<Image>(),  GameConst.ImageCommonPath, isAddBtn ? "common_btn_add" : "common_btn_minus");
				// click.enabled = true;
			}                 

		}

        private void OnNumInputSelect(string input)
		{
			numInput.text = e_numTxt.text;
            e_numTxt.text = string.Empty;
            numInput.selectionAnchorPosition = 0;
			numInput.selectionFocusPosition = numInput.text.Length;
        }


        private void OnNumInputEndEdit(string input)
		{
			int curInputNum = 0;
			if (!int.TryParse(input, out curInputNum))
			{
				numInput.text = string.Empty;
                RefreshText();
                return;
			}
            DataCenter.GeniusData.SetGeniusDataToCopy(CurCfg.Id, 0);
            int leftNum = DataCenter.GeniusData.GetTotalGeniusNum() - DataCenter.GeniusData.GetUsedGeniusNumInCopy();
			if (CurCfg.TalentCost >= 99999)
			{
			}
			else
				//当前天赋有最大值上限
				curInputNum = Mathf.Min(curInputNum, CurCfg.TalentCost);
			//不能超过剩余天赋点数
			curInputNum = Mathf.Min(curInputNum, leftNum);
			
            DataCenter.GeniusData.SetGeniusDataToCopy(CurCfg.Id, curInputNum);
			numInput.text = string.Empty;
            GeniusUI.RefreshAllGenius();
        }
		protected override void OnDelBtn()
		{
			int num = DataCenter.GeniusData.GetGeniusCopyNum(CurCfg.Id);
			if (num <= 0)
			{
				Debug.Log("当前该属性的天赋点是0");
				return;
			}
			DataCenter.GeniusData.AddGeniusDataToCopy(CurCfg.Id, -1);
			GeniusUI.RefreshAllGenius();
		}

		protected override void OnAddBtn()
		{
			if (DataCenter.GeniusData.GetUsedGeniusNumInCopy() >= DataCenter.GeniusData.GetTotalGeniusNum())
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalent11));
				return;
			}
			if (CurCfg.TalentCost != 99999 && DataCenter.GeniusData.GetGeniusCopyNum(CurCfg.Id) >= CurCfg.TalentCost)
			{
				Debug.Log("当前该属性的天赋点已达上限 = " + CurCfg.TalentCost);
				return;
			}
			DataCenter.GeniusData.AddGeniusDataToCopy(CurCfg.Id, 1);
			GeniusUI.RefreshAllGenius();
		}
	}
}
