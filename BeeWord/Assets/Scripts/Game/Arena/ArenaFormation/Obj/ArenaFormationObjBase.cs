//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaFormationObjBase : UIObject
	{
		public RectTransform e_roleSpineRtf; //root/e_role_spine_rtf
		public RectTransform e_skillsNodeRtf; //root/e_skills_node_rtf
		public RectTransform e_skillsActivedRtf; //root/e_skills_actived_rtf
		public UIClickEvent e_type1Btn; //root/e_skills_actived_rtf/e_type1_btn
		public GameObject e_type1GreyGo; //root/e_skills_actived_rtf/e_type1_btn/e_type1_grey_go
		public TextMeshProUGUI e_type1NumTxt; //root/e_skills_actived_rtf/e_type1_btn/e_type1_num_txt
		public UIClickEvent e_type2Btn; //root/e_skills_actived_rtf/e_type2_btn
		public GameObject e_type2GreyGo; //root/e_skills_actived_rtf/e_type2_btn/e_type2_grey_go
		public TextMeshProUGUI e_type2NumTxt; //root/e_skills_actived_rtf/e_type2_btn/e_type2_num_txt
		public UIClickEvent e_type3Btn; //root/e_skills_actived_rtf/e_type3_btn
		public GameObject e_type3GreyGo; //root/e_skills_actived_rtf/e_type3_btn/e_type3_grey_go
		public TextMeshProUGUI e_type3NumTxt; //root/e_skills_actived_rtf/e_type3_btn/e_type3_num_txt
		public UIClickEvent e_type4Btn; //root/e_skills_actived_rtf/e_type4_btn
		public GameObject e_type4GreyGo; //root/e_skills_actived_rtf/e_type4_btn/e_type4_grey_go
		public TextMeshProUGUI e_type4NumTxt; //root/e_skills_actived_rtf/e_type4_btn/e_type4_num_txt
		public UIClickEvent e_type5Btn; //root/e_skills_actived_rtf/e_type5_btn
		public GameObject e_type5GreyGo; //root/e_skills_actived_rtf/e_type5_btn/e_type5_grey_go
		public TextMeshProUGUI e_type5NumTxt; //root/e_skills_actived_rtf/e_type5_btn/e_type5_num_txt
		public override void Init()
		{
			e_type1Btn.AddClickListener(OnType1Btn);
			e_type2Btn.AddClickListener(OnType2Btn);
			e_type3Btn.AddClickListener(OnType3Btn);
			e_type4Btn.AddClickListener(OnType4Btn);
			e_type5Btn.AddClickListener(OnType5Btn);
		}
		protected virtual void OnType1Btn()
		{
		}
		protected virtual void OnType2Btn()
		{
		}
		protected virtual void OnType3Btn()
		{
		}
		protected virtual void OnType4Btn()
		{
		}
		protected virtual void OnType5Btn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
