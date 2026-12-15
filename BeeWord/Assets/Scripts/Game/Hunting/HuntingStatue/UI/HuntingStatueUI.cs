using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using BGame.Battle;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class HuntingStatueUI : HuntingStatueUIBase
	{
        public RewardCell rewardCell;
        public GameObject upgradeEffecGo;
        public GameObject[] attriEffecGo;
        public GameObject[] appedAttrEffecGo;
        private StatueEntity statue;
        private IReadOnlyList<HuntStatueCfg> cfgs;
        private int index;
        private bool rspUp;
        private int needExp;
        public override void Init()
        {
            base.Init();
            // e_upLv1Btn.AddLongClickListener(OnUpLv1Btn, 0.1f, true);
            // e_upLv10Btn.AddLongClickListener(OnUpLv10Btn, 0.1f, true);
            cfgs = ConfigCenter.HuntStatueCfgColl.DataItems;
        }
        public override void Refresh()
        {
            int id = (int)this.uiParams[0];
            for (int i = 0; i < cfgs.Count; i++)
            {
                HuntStatueCfg statueCfg = cfgs[i];
                if (statueCfg.Id == id)
                {
                    index = i;
                    break;
                }
            }
            e_leftBtn.gameObject.SetActive(index > 0);
            e_rightBtn.gameObject.SetActive(index < cfgs.Count - 1);
            foreach(GameObject effect in attriEffecGo)
                effect.SetActive(false);
            upgradeEffecGo.SetActive(false);
            foreach (GameObject effect in appedAttrEffecGo)
                effect.SetActive(false);
            SetData(id,true);
        }

        private int appedAttriVal;
        private void SetData(int id,bool isOpen = false)
        { 
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfHuntText59");
            statue = DataCenter.HuntingData.GetStatueEntity(id);
            rewardCell.SetParentUI(this);
            bool isUnlock = statue.IsUnlock();
            bool isMaxLv = statue.IsMaxLv();
            e_unlockGo.CheckSetActive(!isUnlock);
            e_upLvGo.CheckSetActive(isUnlock && !isMaxLv);
            e_maxLvTxt.gameObject.SetActive(isMaxLv);

            e_unlockTxt.text = ConfigCenter.GetGlobalString("ConfSkill17");
            e_maxLvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText42");
            e_upLv1Txt.text = ConfigCenter.GetGlobalString("ConfHuntText31");
            SetImageSprite(e_statueIconImg, GameConst.ImageHunting, statue.Cfg.Pic);
            int showLv = statue.Lv == 0 ? 1 : statue.Lv;
            e_lvTxt.text = ConfigCenter.GetGlobalString("ConfMain13", showLv);
            e_attrTitleTxt.text = ConfigCenter.GetGlobalString("ConfPartner17");
            e_sliderImg.fillAmount = 1f;
            GameUtils.SetGrey(e_upLv1Btn.GetComponent<Image>(), false);
            GameUtils.SetGreyText(e_upLv1Txt, false);
            if (!isMaxLv)
            {
                needExp = statue.Cfg.StatueExpConsume[showLv] - statue.Cfg.StatueExpConsume[showLv - 1];
                e_sliderImg.fillAmount = statue.Exp * 1.0f / needExp;
                e_sliderTxt.text = $"{statue.Exp} / {needExp}";
                needExp = needExp - statue.Exp;
                long num = DataCenter.BagData.GetItemNum(ItemConst.Sacrifice);
                if (num <= 0)
                {
                    GameUtils.SetGrey(e_upLv1Btn.GetComponent<Image>(), true);
                    GameUtils.SetGreyText(e_upLv1Txt, true);
                }
            }
                else
                {
                    needExp = 0;
                    e_sliderTxt.text = ConfigCenter.GetGlobalString("ConfPlayerLevel3");
                }

            //基础属性
            Dictionary<int, int> baseAttri = statue.GetShowBaseAttr();
            SetAttriData(baseAttri, isOpen);
            //附加属性
            int attriVal = HuntingController.Instance.GetStatueEffect(statue.Cfg.StatueAttachmentLv, statue.Cfg.StatueAddAttri, showLv);
            if (appedAttriVal == 0)
                appedAttriVal = attriVal;
            AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(statue.Cfg.StatueAddAttriId);
            var lang = ConfigCenter.AttributesLanguageCfgColl.GetDataById(statue.Cfg.StatueAddAttriId);
            e_attrNameTxt.text = lang.AttribName;
            e_attrValTxt.text = "+" + (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(attriVal) : $"{attriVal / 10f}%");
            if(attriVal != appedAttriVal)
            {
                if(!isOpen)
                {
                    foreach (GameObject effectObj in appedAttrEffecGo)
                        effectObj.SetActive(false);
                    foreach (GameObject effectObj in appedAttrEffecGo)
                        effectObj.SetActive(true);
                }
                appedAttriVal = attriVal;
            }
            //附加数据 
            int effect = HuntingController.Instance.GetStatueEffect(statue.Cfg.StatueAttachmentLv, statue.Cfg.StatueAddEffect, showLv);
            switch (statue.Cfg.StatueAddEffectId)
            {
                case 1:
                    e_huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText50", effect / 10f);
                    break;
                case 2:
                    e_huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText51", effect / 10f);
                    break;
                case 3:
                    e_huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText52", effect);
                    break;
                case 4:
                    e_huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText53", effect);
                    break;
                case 5:
                    int addNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hunt_effectId_5_num).Value;
                    e_huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText54", effect / 10f, addNum);
                    break;
                case 6:
                    e_huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText55", effect / 10f);
                    break;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_huntNameTxt.rectTransform);
            if (isUnlock)
            {
                for (int i = 0; i < statue.Cfg.StatueAttachmentLv.Count; i++)
                {
                    int changeLv = statue.Cfg.StatueAttachmentLv[i];
                    if (changeLv > statue.Lv)
                    {
                        e_attrEnableTxt.text = ConfigCenter.GetGlobalString("ConfHuntText34", changeLv - statue.Lv);
                        break;
                    }
                }
            }
            else
            {
                //未解锁条件e_unlock_tips_txt
                e_attrEnableTxt.text = ConfigCenter.GetGlobalString("ConfHuntText35");
                if (statue.Cfg.UnlockCondi != null)
                {
                    HuntStatueUnlockType caseIndex = (HuntStatueUnlockType)statue.Cfg.UnlockCondi[0];
                    int caseVal = statue.Cfg.UnlockCondi[1];//
                    switch (caseIndex)
                    {
                        case HuntStatueUnlockType.Lv:
                            e_unlockTipsTxt.text = ConfigCenter.GetGlobalString("ConfHuntText43", caseVal) + $"({DataCenter.RoleData.RoleLv}/{caseVal})";
                            break;
                        case HuntStatueUnlockType.MainLevel:
                            string endChapter = GameUtils.GetChapter(caseVal);
                            int val = 0;
                            if (DataCenter.AdventureData.BattleChapter >= caseVal)
                                val = 1;
                            e_unlockTipsTxt.text = ConfigCenter.GetGlobalString("ConfHuntText44", endChapter) + $"({val}/{1})";
                            break;
                        case HuntStatueUnlockType.ArenaFight:
                            e_unlockTipsTxt.text = ConfigCenter.GetGlobalString("ConfHuntText46", caseVal) + $"({statue.UnlockVal}/{caseVal})";
                            break;
                        case HuntStatueUnlockType.TowerFight:
                            e_unlockTipsTxt.text = ConfigCenter.GetGlobalString("ConfHuntText45", caseVal) + $"({statue.UnlockVal}/{caseVal})";
                            break;
                        case HuntStatueUnlockType.Hunting:
                            e_unlockTipsTxt.text = ConfigCenter.GetGlobalString("ConfHuntText47", caseVal) + $"({statue.UnlockVal}/{caseVal})";
                            break;
                        case HuntStatueUnlockType.StatueLv:
                            e_unlockTipsTxt.text = ConfigCenter.GetGlobalString("ConfHuntText48", caseVal) + $"({statue.UnlockVal}/{caseVal})";
                            break;
                        case HuntStatueUnlockType.StatueItem:
                            int itemId = statue.Cfg.UnlockCondi[2];
                            long itemNum = DataCenter.BagData.GetItemNum(itemId);
                            ItemLanguageCfg languageCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(itemId);
                            e_unlockTipsTxt.text = ConfigCenter.GetGlobalString("ConfHuntText49", caseVal, languageCfg.Name) + $"({itemNum}/{caseVal})"; ;
                            break;
                    }
                }
            }
            e_attrBtnGo.SetActive(!isMaxLv);
            rewardCell.SetClickCall(OnLvReward);
            SetLvReward();
            e_upLvRedGo.SetActive(statue.IsCanLvReward());
            e_unlockRedGo.SetActive(!statue.IsUnlock() && statue.IsCanUnlock());
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_attrValTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_attrNameTxt.rectTransform);
        }

        private void OnLvReward()
        {
            int lv = statue.Lv;
            List<int> lvs = new List<int>();
            for (int i = 1; i <= lv; i++) 
            {
                if(!statue.RewardLv.Contains(i))
                    lvs.Add(i);
            }
            HuntingController.Instance.SendReqHuntStatueLvUpReward(statue.Cfg.Id, lvs);
        }

        private void SetLvReward()
        {
            Reward reward = null;
            bool select = false;
            bool showEffect = false;
            int num = 0;
            if (statue.RewardLv.Count >= statue.Cfg.StatueLvReward.Count)
            {
                reward = statue.Cfg.StatueLvReward[statue.RewardLv.Count-1];
                select = true;
                rewardCell.InitShowTipsClickListener();
            }
            else
            {
                reward = statue.Cfg.StatueLvReward[statue.RewardLv.Count];
                for (int i = statue.RewardLv.Count; i< statue.Lv; i++)
                {
                    num += (int)statue.Cfg.StatueLvReward[i].Count;
                }
                showEffect = num > 0;
                if (!showEffect)
                {
                    int index = statue.RewardLv.Count + 1;
                    if (index >= statue.Cfg.StatueLvReward.Count)
                        index = statue.Cfg.StatueLvReward.Count - 1;
                    num = (int)statue.Cfg.StatueLvReward[index].Count;
                    rewardCell.InitShowTipsClickListener();
                }
                reward = new Reward(reward.Type, reward.Id, num);
            } 
            rewardCell.Refresh(reward,isSelected:(select),isPlayEffect:(showEffect));
        }

        private int lastAtk = 0;
        private int lastHP = 0;
        private int lastAtkSpeed = 0;
        private void SetAttriData(Dictionary<int, int> baseAttri,bool isOpen)
        {
            foreach(int key in baseAttri.Keys)
            {
                AttributeType attribute = (AttributeType)(key / 10);
                AttributesCfg cfg = ConfigCenter.AttributesCfgColl.GetDataById(key);
                AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(key);
                int val = baseAttri[key];
                switch (attribute)
                {
                    case AttributeType.Hp:
                        if (lastHP == 0)
                            lastHP = val;
                        e_attrHpTxt.text = languageCfg.AttribName + "+" +(cfg.AttribType == 1 ? GameUtils.Num2Str(val) : $"{val / 10f}%");
                        if(lastHP != val)
                        {
                            lastHP = val;
                            if (!isOpen)
                            {
                                attriEffecGo[0].SetActive(false);
                                attriEffecGo[0].SetActive(true);
                            } 
                        }
                        break;
                    case AttributeType.AdDmg:
                        if (lastAtk == 0)
                            lastAtk = val;
                        e_attrAtkTxt.text = languageCfg.AttribName + "+" + (cfg.AttribType == 1 ? GameUtils.Num2Str(val) : $"{val / 10f}%");
                        if (lastAtk != val)
                        {
                            lastAtk = val;
                            if (!isOpen)
                            {
                                attriEffecGo[1].SetActive(false);
                                attriEffecGo[1].SetActive(true);
                            }
                        }
                        break;
                    case AttributeType.AtkSpeed:
                        if (lastAtkSpeed == 0)
                            lastAtkSpeed = val;
                        e_attrDefTxt.text = languageCfg.AttribName + "+" + (cfg.AttribType == 1 ? GameUtils.Num2Str(val) : $"{val / 10f}%");
                        if (lastAtkSpeed != val)
                        {
                            lastAtkSpeed = val;
                            if (!isOpen)
                            {
                                attriEffecGo[2].SetActive(false);
                                attriEffecGo[2].SetActive(true);
                            }
                        }
                        break;
                }
            }
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueLvUpReward, HandleHuntStatueLvUpReward);               //狩猎雕像升级奖励
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueLvUpReward, HandleHuntStatueLvUpReward);               //狩猎雕像升级奖励
        }

        void HandleHuntStatueLvUpReward(IMessage msg)
        {
            RspHuntStatueLvUpReward data = msg as RspHuntStatueLvUpReward;
            if (data?.Status != 0)
            {
                return;
            }
            SetData(cfgs[index].Id);
        }

        private void HandleHuntStatueUnlock(IMessage message)
        {
            RspHuntStatueUnlock data = message as RspHuntStatueUnlock;
            if (data.Status != 0)
            {
                return;
            }
            SetData(cfgs[index].Id);
        }

        private void HandleHuntPrey(IMessage message)
        {
            RspHuntPrey data = message as RspHuntPrey;
            if (data.Status != 0)
            {
                return;
            }
            if (statue.UnlockType == HuntStatueUnlockType.Hunting)
                SetData(cfgs[index].Id);
        }

        private void HandleHuntStatueLvUp(IMessage message)
        {
            rspUp = false;
            RspHuntStatueLvUp data = message as RspHuntStatueLvUp;
            if (data.Status != 0)
            { 
                return;
            }
            SetData(cfgs[index].Id);
            upgradeEffecGo.SetActive(false);
            upgradeEffecGo.SetActive(true);
        }

        protected override void OnUnlockBtn()
        {
            if (!statue.IsCanUnlock())
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText56"));
                return;
            }
            int id = cfgs[index].Id;
            HuntingController.Instance.SendReqHuntStatueUnlock(id);
        }

        protected override void OnUpLv1Btn()
        {
            if (rspUp)
                return;
            long num = DataCenter.BagData.GetItemNum(ItemConst.Sacrifice);
            if (num < 1)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfCommon3"));
                return;
            }
        
            var info = new CommonRewardCountSettingInfo();
            RewardData reward = new RewardData(RewardType.Item, ItemConst.Sacrifice, num);
            string name = ConfigCenter.ItemLanguageCfgColl.GetDataById(ItemConst.Sacrifice).Name;
            long maxnum = needExp < num ? needExp : num;
            info.SetData(maxnum, maxnum, 1, 1, reward);
            string tips = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfItem9), num);
            info.SetUIData(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips), tips, (long useNum) => { 
                int id = cfgs[index].Id;
                Debug.Log(". num == " + useNum);
                HuntingController.Instance.SendReqHuntStatueLvUp(id, (int)useNum);
                rspUp = true;
            }, () =>
            { 
                
            });
            CommonPopUIController.Instance.OpenCommonRewardCountSettingUI(info);
        }

        // protected override void OnUpLv10Btn()
        // {
        //     long num = DataCenter.BagData.GetItemNum(ItemConst.Sacrifice);
        //     if (num < 10)
        //     {
        //         ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfCommon3"));
        //         return;
        //     }
        //     int id = cfgs[index].Id;
        //     HuntingController.Instance.SendReqHuntStatueLvUp(id, 10);
        // }

        protected override void OnAttrBtn()
        {
            int id = cfgs[index].Id;
            HuntingController.Instance.OpenHuntingAttriUI(id);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnTipsBtn()
        {
            string title = ConfigCenter.GetGlobalString("ConfHuntText38");
            int id = cfgs[index].Id;
        }

        protected override void OnLeftBtn()
        {
            int val = index - 1;
            e_leftBtn.gameObject.SetActive(val > 0);
            e_rightBtn.gameObject.SetActive(val < cfgs.Count);
            if (val < 0)
                return;
            index = val;
            int id = cfgs[index].Id;
            SetData(id,true);
        }

        protected override void OnRightBtn()
        {
            int val = index + 1;
            e_leftBtn.gameObject.SetActive(val > 0);
            e_rightBtn.gameObject.SetActive(val < cfgs.Count -1);
            if (val >= cfgs.Count)
                return;
            index = val;
            int id = cfgs[index].Id;
            SetData(id, true);
        }
    }
}
