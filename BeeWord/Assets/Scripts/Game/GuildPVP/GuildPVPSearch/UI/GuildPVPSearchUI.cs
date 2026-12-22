#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;
using Spine;
using Spine.Unity;

namespace Slot.Game
{
	public class GuildPVPSearchUI : GuildPVPSearchUIBase
	{
		public override bool FullScreen => false;
		public override bool ExitGame => true;
		public string[] searchingNamePool;
		private bool isSearching = false;
		public GameObject petNodeGo;
		public UISpineRoleObject characterSpine; 
		public GameObject effectNodeGo;
		public RectTransform wingPanel;


		public override void Init()
		{
			base.Init();
			ShowAllTitleTxt();
		}

		public override void Refresh()
		{
			isSearching = false;
			effectNodeGo.SetActive(false);
			ShowMyInfo();
			StartCoroutine(EnterShow());
		}

		public override void OnClose()
		{
			base.OnClose();
			effectNodeGo.SetActive(false);
		}

		IEnumerator EnterShow()
		{
		    Searching();
		    yield return new WaitForSeconds(3);
			ShowResult();
			// yield return new WaitForSeconds(12);
		}
		
		//查找
		private void Searching()
		{
			isSearching = true;
			StartCoroutine(ShowSearchingEnemy());
			StartCoroutine(ShowSearchingTips());
		}
		
		private IEnumerator ShowSearchingEnemy()
		{
			while (isSearching)
			{
				e_enemyNameTxt.text = searchingNamePool[Random.Range(0, searchingNamePool.Length)]; //todo 改为读配置或者通信
				e_enemyLvTxt.text = Random.Range(1, 100).ToString();
				e_enemyServerTxt.text = Random.Range(1, 100).ToString();
				e_enemyScoreTxt.text = Random.Range(1, 100).ToString();
				yield return new WaitForSeconds(.15f);
			};
		}

		private IEnumerator ShowSearchingTips()
		{
			string pointsStr = ".";
			while (isSearching)
			{
				//每次循环给pointsStr增加一个“.”,当字符串piontsStr长度大于等于3时，将其置为“”
				pointsStr = pointsStr.Length >= 3 ? "" : pointsStr + ".";
				// e_searchingTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText12) + pointsStr;
				yield return new WaitForSeconds(.3f);
			}
		}
		
		//显示结果
		private void ShowResult()
		{
			RETime.Instance.CreateSchedule(() =>
			{
				CloseUI();
				GuildPVPController.Instance.OpenGuildPVPMainUI();
			}, 2.2f);
			isSearching = false;
			// e_searchingTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText13);
			_ShowResult();
		}
		
		private void _ShowResult()
		{
			effectNodeGo.SetActive(true);
			e_enemyNameTxt.text = DataCenter.GuildPVPData.DefGuildEntity.Name.ToString();
			e_enemyLvTxt.text = DataCenter.GuildPVPData.DefGuildEntity.Level.ToString();
			e_enemyServerTxt.text = DataCenter.GuildPVPData.DefGuildEntity.ServerId.ToString();
			e_enemyScoreTxt.text = DataCenter.GuildPVPData.TargetTeamScore + "";
			e_myScoreTxt.text =  DataCenter.GuildPVPData.SelfScore + "";
		}

		//显示所有标题文本
		private void ShowAllTitleTxt()
		{
			// e_enemyInfoTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText37);
			// e_enemyNameTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS8);
			// e_enemyLvTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS9);
			// e_enemyServerTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText16);
			// e_enemyScoreTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText27);
			// e_myInfoTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText36);
			// e_myScoreTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText17);
		}
		
		//显示自身信息
		private void ShowMyInfo()
		{
			e_myNameTxt.text = DataCenter.RoleData.CurRole.Name;
			e_myLvTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), DataCenter.RoleData.RoleLv);
			// string serverStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText16);
			// e_myServerTxt.text = serverStr + string.Format("S{0}", DataCenter.GuildData.SelfGuild.ServerId) ;
			e_myScoreTxt.text = DataCenter.GuildPVPData.SelfScore + "";
			RefreshPetSpine();
			characterSpine.SetAnimation(0, "idle", true);
            int mountId = DataCenter.MountData.GetMountId();
            var dressArr = GameUtils.GetSelfDressSkinIdsArray();
            characterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(dressArr), mountId);
            characterSpine.SetShadowActive(false);
			RefreshWings();
		}

        private void RefreshWings()
        {
          /*  WingsCfg cfg = DataCenter.WingsData.GetCurWingsCfg();
            if (cfg == null)
                return;
            string gameObjectPath = string.Format(GameConst.WingsUISpinePath, cfg.WingsSpine);
            GameUtils.ClearAllChild(wingPanel);
            InstantiateGameObjectAsync(gameObjectPath, wingPanel, (GameObject wing) =>
			{
                GameUtils.SetSpineAnimation(wing, 0, "animation", true);
			});*/
        }


		private void RefreshPetSpine()
		{
			/*GameUtils.ClearAllChild(petNodeGo.transform);
			var petData = DataCenter.PetData.GetPetData(DataCenter.PetData.CurElves);
			if (petData == null)
			{
				return;
			}
			string spineName = petData.cfg.Model;
			string path = string.Format(GameConst.SpriteUISpinesPath, spineName);
            InstantiateGameObjectAsync(path, (gameObject) =>
            {
                if (GameUtils.IsNull(gameObject))
                    return;
                gameObject.transform.SetParent(petNodeGo.GetComponent<RectTransform>());
                gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
                GameUtils.SetSpineAnimation(gameObject, 0, "idle", true);
             });*/
		}
	}
}

#endif  // [disabled]
