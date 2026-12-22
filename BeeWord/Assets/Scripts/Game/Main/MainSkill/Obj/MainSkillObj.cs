#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;
using System.Linq;
using Google.Protobuf;
using Qd.Proto;
namespace Slot.Game
{
	public class MainSkillObj : MainSkillObjBase
	{
		public MainSkillGroupObj[] mainSkillGroupObjs;
        public PassSkillObj[] passSkillObjs;
        public override void Init()
        { 
            base.Init();
        }

        public override void Refresh()
        {
            HeroCfg heroCfg = ConfigCenter.HeroCfgColl.GetDataById(1);
            // for(int i = 0;i<heroCfg.SkillGroup.Count;i++)
            // {
            //     List<int> mainSkill = heroCfg.SkillGroup[i];
            //     MainSkillGroupObj skillGroupObj = mainSkillGroupObjs[i];
            //     skillGroupObj.SetData(mainSkill,i,this.baseUI);
            // }
            // e_contractBtntxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGlyphsContract_Tips1);
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew6");
            e_attrTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew7");
            e_passiveTxt.text = ConfigCenter.GetGlobalString("ConfSkill5");
            e_totemTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew8");
            GameUtils.SetGrey(e_peakBtn.GetComponent<Image>());
            bool isTotemUnlock = false;//FunctionOpenController.Instance.IsUnlock(FunctionType.Totem,false);
            if (!isTotemUnlock)
            {
                GameUtils.SetGrey(e_totemBtn.GetComponent<Image>());
                GameUtils.SetGrey(e_contractBtn.GetComponent<Image>());
                GameUtils.SetGrey(e_contractBtnIcon);
            }
            else
            {
                GameUtils.SetGrey(e_totemBtn.GetComponent<Image>(), false);
                GameUtils.SetGrey(e_contractBtn.GetComponent<Image>(), false);
                GameUtils.SetGrey(e_contractBtnIcon, false);
            }
            // e_totemLockGo.SetActive(!isTotemUnlock);
          /*      FunctionOpenCfg openCfg = ConfigCenter.FunctionOpenCfgColl.GetDataById((int)FunctionType.Totem);
            e_totemLvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon9, GameUtils.GetChapter(openCfg.Stage)); // ConfigCenter.GetGlobalString("ConfDungeon8",openCfg.Level);*/
            bool isUnlock = false;//FunctionOpenController.Instance.IsUnlock(FunctionType.Totem,false);
            e_totemLvTxt.gameObject.SetActive(!isUnlock);
            GameUtils.SetGreyText(e_totemLvTxt,!isUnlock);
            GameUtils.SetGreyText(e_totemTxt,!isUnlock);
            
            for(int i=0;i<passSkillObjs.Length;i++)
            {
                PassSkillObj passSkillObj = passSkillObjs[i];
                passSkillObj.Init();
                FunctionOpenCfg functionOpenCfg = null;
                if(i == 0)
                    functionOpenCfg = ConfigCenter.FunctionOpenCfgColl.GetDataById((int)FunctionType.Pass1Skill);
                else if(i == 1)
                    functionOpenCfg = ConfigCenter.FunctionOpenCfgColl.GetDataById((int)FunctionType.Pass2Skill);
                else
                    functionOpenCfg = ConfigCenter.FunctionOpenCfgColl.GetDataById((int)FunctionType.Pass3Skill);
                passSkillObj.SetLock(functionOpenCfg.Level);
                int index = i;
                passSkillObj.SetBtnClick(()=>
                {
                    if(passSkillObj.IsLock)
                    {
                        ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfDungeon8",functionOpenCfg.Level));
                        return;
                    }
                });
            }
          
        }

        public override void InitEventListener()
        {
            DataEvent.SkillContainer.AddListener(SkillEventType.MainSkillChange,MainSkillChange);
            DataEvent.SkillContainer.AddListener(SkillEventType.PassSkillChange,PassSkillChange);
            DataEvent.SkillContainer.AddListener(SkillEventType.Summon,HandleSummon);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop);  
        }

        public override void RemoveEventListener()
        {
            DataEvent.SkillContainer.RemoveListener(SkillEventType.MainSkillChange,MainSkillChange);
            DataEvent.SkillContainer.RemoveListener(SkillEventType.PassSkillChange,PassSkillChange);
            DataEvent.SkillContainer.RemoveListener(SkillEventType.Summon,HandleSummon);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop);  
        }

     

        public void SendSkillSync()
        {
            ReqSkillSync skillSync = new ReqSkillSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSkillSync, skillSync);
        }

        private void HandleGachaShop(IMessage message)
        {
            RspGachaShop rspGacha = message as RspGachaShop;
            if(rspGacha.Status != 0)
                return;
            Refresh();
        }

        private void HandleSummon()
        {
            Refresh();
        }

        private void PassSkillChange()
        {
            Refresh();
        }

        private void MainSkillChange()
        {
            Refresh();
        }

        //图腾界面
        protected override void OnTotemBtn()
        { 
         /*   if(!FunctionOpenController.Instance.IsUnlock(FunctionType.Totem,true))
            { 
                return;
            }
            GlyphsController.Instance.OpenGlyphsSummonUI();*/
        }

        protected override void OnSkillBtn()
        {
        }

        protected override void OnPeakBtn()
        {
        }

        public override void OnContractBtn()
        {
         /*   if(!FunctionOpenController.Instance.IsUnlock(FunctionType.Totem,true))
            { 
                return;
            }*/
		}

        protected override void OnTipsBtn()
        {
            
        }
    }
}

#endif  // [disabled]
