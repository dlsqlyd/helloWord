using DG.Tweening;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using SP.Base;
using SP.Framework;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;
using System;

namespace Slot.Game
{
    public class ActivityshadowMainObj : ActivityshadowMainUIBase
    {
        public Image bg1;
        public Transform[] distantViewTr;   //远景
        public UISpineRoleObject characterSpine;

        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;

        private ShadowEvent.EventEnum curEventEnum = ShadowEvent.EventEnum.Idle;

        private float originPos = 0;
        private float backPos = -170;
        private int sid1;
        private int sid2;
        private int sid3;
        private bool energyOver = false;

        private const float bgWidth = 2888f;
        private float moveBg1offset;
        private int mapCount = 0;
        private bool isBgRun;
        public REScrollRectCommon floorScroll;
        private float beginPosX = 0;
        private float ViewPortWidth = 0;

        private string lastPath = "";
        protected override void OnGiftBtn()
        {
            ActivityShadowController.Instance.OpenGiftUI();
        }

        protected override void OnRankBtn()
        {
            ActivityShadowController.Instance.SendRankShadow(data.ActId);
        }


        protected override void OnBoxBtn()
        {
            ActivityShadowController.Instance.OpenEventBoxUI();
        }

        protected override void OnRecordBtn()
        {
            ActivityShadowController.Instance.SendBattleLog(data.ActId);
        }
        protected override void OnWarriorEnterBtn()
        {
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Shop, 7, 0);
        }

        protected override void OnHelpBtn()
        {
        }

        protected override void OnStaminaBtn()
        {
            CommonPopUIController.Instance.OpenIconTips(e_staminaBtn.GetComponent<Transform>().position, ItemConst.ShadowStaminaID);
        }

        protected override void OnExploreItemAddBtn()
        {
            //ActivityShadowController.Instance.OpenStaminaUI(num =>
            //{
            //    if (num != 0)
            //    {
            //        EquipController.Instance.SendUseItem(ItemConst.ShadowSpinachID, num);
            //    }
            //});
        }

        public override void Init()
        {
            base.Init();
            mapCount = ConfigCenter.ActivityShadowMapCfgColl.Count + 5;
            moveBg1offset = -bgWidth;
            floorScroll.SetOnInstantiateCellAction(OnExclusiveRewardInit);
            floorScroll.SetRefreshAction(OnExclusiveRewardRefresh);
            floorScroll.SetMoveAction(OnMoveAction);
            ScrollRect scrollRect = floorScroll.GetComponent<ScrollRect>();
            ViewPortWidth = scrollRect.viewport.sizeDelta.x;
            lastPath = "";
        }

        private void OnMoveAction(Vector3 pos)
        {
            beginPosX = pos.x;
            RefreshCellScale();
        }

        private void RefreshCellScale()
        {
            var list = floorScroll.GetAllCells();
            for (int i = 0; i < list.Count; i++)
            {
                ActivityshadowSelectLayerObj cell = list[i] as ActivityshadowSelectLayerObj;
                float dis = Math.Abs(-beginPosX + ViewPortWidth / 2 - cell.transform.localPosition.x - 160);
                dis = dis < 0 ? 0 : dis;
                dis = dis > ViewPortWidth / 2 ? ViewPortWidth / 2 : dis;
                float scale = (ViewPortWidth / 2 - dis) / (ViewPortWidth / 2) + 0.1f;
                scale = scale > 1 ? 1 : scale;
                scale = scale < 0.6f ? 0.6f : scale;
                cell.SetLayerScale(scale);
            }
        }

        private void OnExclusiveRewardInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowSelectLayerObj;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        private void OnExclusiveRewardRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowSelectLayerObj;
            if (idx < 2 || idx >= mapCount - 3)
                cell.gameObject.SetActive(false);
            else
            {
                cell.gameObject.SetActive(true);
                var cfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(idx - 1);
                cell.RefreshContent(cfg, data.Floor);
            }
        }



        public override void Refresh()
        {
            if (!this.gameObject.activeSelf)
                return;
            if (data.Floor <= 0)
                return;
            energyOver = false;
            isBgRun = false;
            RefreshLanguage();
            RefreshLayerObj();
            RefreshSelfSpine();
            RefreshEventObj(false);
            RefreshSelfInfo();
            floorScroll.RefillCells(mapCount, data.Floor - 1);
            if (PayController.Instance.IsIOSExamine)
            {
                e_giftBtn.gameObject.SetActive(false);
            }
            e_exploreItemNumTxt.text = $"{data.Stamina}/{ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_max).Value}";
            e_exploreItemTimeTxt.gameObject.SetActive(false);

            //全部领取后不显示通行证按钮
            RefreshWarriorBtn();
            RefreshTime();
        }

        private void RefreshWarriorBtn()
        {
            //全部领取后不显示通行证按钮
            var warriorEntity = DataCenter.WarriorData.GetWarriorEntity(BattlePassType.Shadow);
            if (warriorEntity != null)
            {
                e_warriorEnterBtn.gameObject.SetActive(!warriorEntity.IsGetAll);
            }
        }

        public void RefreshLanguage()
        {
            // e_giftTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShop3);
            // e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
            // e_boxTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips17);
            // e_recordTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips21);
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips1);
            // e_warriorEnterTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBattlePass12);
        }

        public void RefreshLayerObj()
        {
            var cfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(DataCenter.ActivityShadowData.Floor);
            if (cfg == null)
            {
                cfg = ConfigCenter.ActivityShadowMapCfgColl.DataItems[0];
            }
            string bgPathShadow = "newbgs/ui/act_shadow/"; 
            string path = bgPathShadow + cfg.Map1;
            if (lastPath == path)
                return;
            lastPath = path;
            ManagerCenter.ResMgr.LoadAssetAsync<Sprite>($"{path}_{1}.png" ,(sp)=>
            {
                bg1.sprite = sp;
            });
            ManagerCenter.ResMgr.LoadAssetAsync<Sprite>($"{path}_{2}.png",(sp)=>
            {
                Image sp1 = distantViewTr[0].GetComponent<Image>();
                sp1.sprite = sp;
                Image sp2 = distantViewTr[1].GetComponent<Image>();
                sp2.sprite = sp;
            });
        }
        

        private void OnBgMove(Transform[] trs, float x)
        {
            if (x < 0)
            {
                Transform tr1 = trs[0];
                Transform tr2 = trs[1];
                //计算第一个位置
                Vector3 bgPos = tr2.localPosition;
                bgPos.x += x >= 0 ? x * -1 : Math.Abs(x);
                tr2.localPosition = bgPos;
                //计算第二个背景位置
                bgPos.x -= moveBg1offset;
                tr1.localPosition = bgPos;
                if (bgPos.x >= Math.Abs(moveBg1offset))
                {
                    trs[0] = tr2;
                    trs[1] = tr1;
                    bgPos.x = moveBg1offset;
                    tr1.localPosition = bgPos;
                }
            }
            else
            {
                Transform tr1 = trs[0];
                Transform tr2 = trs[1];
                Vector3 bgPos = tr1.localPosition;
                bgPos.x += x >= 0 ? x * -1 : Math.Abs(x);
                tr1.localPosition = bgPos;
                //计算第二个背景位置
                bgPos.x += moveBg1offset;
                tr2.localPosition = bgPos;
                //替换背景位置
                if (bgPos.x <= moveBg1offset)
                {
                    trs[0] = tr2;
                    trs[1] = tr1;
                    bgPos.x = Math.Abs(moveBg1offset);
                    tr2.localPosition = bgPos;
                }
            }
        } 

        private void RefreshSelfSpine()
        {
            characterSpine.SetAnimation(0, "idle", true);
            // int mountId = DataCenter.MountData.GetMountId();
            // characterSpine.ChangeSkin(EquipController.Instance.GetSkinsByEquip(), mountId);
            characterSpine.SetShadowActive(true);
        }


        public void RefreshEventObj(bool playAnim)
        {
            e_exploreObj.gameObject.SetActive(false);
            e_monsterObj.gameObject.SetActive(false);
            e_holeObj.gameObject.SetActive(false);
            e_boxObj.gameObject.SetActive(false);
            e_shopObj.gameObject.SetActive(false);
            e_pvpObj.gameObject.SetActive(false);
            e_PowerGo.SetActive(false);

            characterSpine.gameObject.SetActive(true);
            e_recordBtn.gameObject.SetActive(true);
            if (!data.AllowExplore) //休息
            {
                characterSpine.gameObject.SetActive(false);
                e_recordBtn.gameObject.SetActive(false);
                curEventEnum = ShadowEvent.EventEnum.Rest;
            }
            else
            {
                if (data.CurShadowEvent == null ||
                    data.CurShadowEvent.Complete ||
                    (data.CurShadowEvent.IsFlag && data.CurShadowEvent.Type == (int)ShadowEvent.EventEnum.Monster && ((MonsterShadowEvent)data.CurShadowEvent).CurHp <= 0) ||
                    (data.CurShadowEvent.IsFlag && data.CurShadowEvent.Type == (int)ShadowEvent.EventEnum.Pvp && ((PvpShadowEvent)data.CurShadowEvent).CurHp <= 0)) //探索
                {
                    e_exploreObj.gameObject.SetActive(true);
                    ((ActivityshadowMainUIExploreObj)e_exploreObj).RefreshContent(playAnim);
                    curEventEnum = ShadowEvent.EventEnum.Idle;
                    e_PowerGo.SetActive(true);
                    SetOriginPos();
                }
                else if (data.CurShadowEvent.EventType == ShadowEvent.EventEnum.Monster)
                {
                    e_monsterObj.gameObject.SetActive(true);
                    ((ActivityshadowMainUIMonsterObj)e_monsterObj).RefreshContent(playAnim);
                    curEventEnum = ShadowEvent.EventEnum.Monster;
                    SetBackPos();
                    e_PowerGo.SetActive(true);
                }
                else if (data.CurShadowEvent.EventType == ShadowEvent.EventEnum.Hole)
                {
                    e_holeObj.gameObject.SetActive(true);
                    ((ActivityshadowMainUIHoleObj)e_holeObj).RefreshContent(playAnim);
                    curEventEnum = ShadowEvent.EventEnum.Hole;
                    SetBackPos();
                }
                else if (data.CurShadowEvent.EventType == ShadowEvent.EventEnum.Box)
                {
                    e_boxObj.gameObject.SetActive(true);
                    ((ActivityshadowMainUIBoxObj)e_boxObj).RefreshContent(playAnim);
                    curEventEnum = ShadowEvent.EventEnum.Box;
                    SetBackPos();
                }
                else if (data.CurShadowEvent.EventType == ShadowEvent.EventEnum.Shop)
                {
                    e_shopObj.gameObject.SetActive(true);
                    ((ActivityshadowMainUIShopObj)e_shopObj).RefreshContent(playAnim);
                    curEventEnum = ShadowEvent.EventEnum.Shop;
                    SetBackPos();
                }
                else if (data.CurShadowEvent.EventType == ShadowEvent.EventEnum.Pvp)
                {
                    e_pvpObj.gameObject.SetActive(true);
                    ((ActivityshadowMainUIPvpObj)e_pvpObj).RefreshContent(playAnim);
                    curEventEnum = ShadowEvent.EventEnum.Pvp;
                    SetBackPos();
                    e_PowerGo.SetActive(true);
                }
            }
        }

        public void RefreshSelfInfo()
        {
            // e_selfRankTxt.text = data.SelfRank == 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4) : data.SelfRank.ToString();
        }

        public void ExploreProgress() //探索过程
        {
            if (energyOver)
                return;
            CharacterRun();
            e_PowerGo.SetActive(false);
            BgRun();
            float time = UnityEngine.Random.Range(1f, 3f);
            sid1 = RETime.Instance.CreateSchedule(() =>
            {
                RefreshEventObj(true);
                CharacterBack();
            }, time - 0.4f);

            sid2 = RETime.Instance.CreateSchedule(() =>
            {
                CharacterIdle();
                BgStop();
            }, time);
        }

        public void EventEndProgress() //事件处理结束过程
        {
            RefreshEventObj(false);
            CharacterRun();
            CharacterForward();
            ((ActivityshadowMainUIExploreObj)e_exploreObj).e_exploreBottomGo.SetActive(false);
            sid3 = RETime.Instance.CreateSchedule(() =>
            {
                CharacterIdle();
                ((ActivityshadowMainUIExploreObj)e_exploreObj).e_exploreBottomGo.SetActive(true);
            }, 0.3f);
        }

        private void CharacterRun()
        {
            characterSpine.SetAnimation(0, "run", true);
        }

        private void CharacterIdle()
        {
            characterSpine.SetAnimation(0, "idle", true);
        }

        void Update()
        {
            if (!isBgRun)
                return;
            OnBgMove(distantViewTr, 8f);
        }

        private void CharacterForward()
        {
            SetBackPos();
            characterSpine.GetComponent<RectTransform>().DOAnchorPosX(originPos, 0.5f);
        }

        private void CharacterBack()
        {
            SetOriginPos();
            characterSpine.GetComponent<RectTransform>().DOAnchorPosX(backPos, 0.5f);
        }

        private void BgRun()
        {
            isBgRun = true;
        }

        private void BgStop()
        {
            isBgRun = false;
        }

        private void SetOriginPos()
        {
            var rect = characterSpine.GetComponent<RectTransform>();
            var v = rect.anchoredPosition;
            v.x = originPos;
            rect.anchoredPosition = v;
        }

        private void SetBackPos()
        {
            var rect = characterSpine.GetComponent<RectTransform>();
            var v = rect.anchoredPosition;
            v.x = backPos;
            rect.anchoredPosition = v;
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
            DataEvent.AllActivityContainer.AddListener(AllActivityEventType.ShadowEnergyOver, HandleShadowEnergyOver);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNextEventShadow, HandleNextEventShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDoEventShadow, HandleDoEventShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNextFloorShadow, HandleNextFloorShadow);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.ActivityContainer.AddListener(ActivityGameEventType.ShadowFlagDefeated, HandleShadowFlagDefeated);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleNumChanged);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBattlePassReward, HandleBattlePassSync);

        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
            DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.ShadowEnergyOver, HandleShadowEnergyOver);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNextEventShadow, HandleNextEventShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDoEventShadow, HandleDoEventShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNextFloorShadow, HandleNextFloorShadow);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.ActivityContainer.RemoveListener(ActivityGameEventType.ShadowFlagDefeated, HandleShadowFlagDefeated);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleNumChanged);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBattlePassReward, HandleBattlePassSync);

        }

        private void HandleBattlePassSync(IMessage message)
        {
            var data = message as RspDrawBattlePassReward;
            if (data?.Status != 0)
            {
                return;
            }
            RefreshWarriorBtn();
        }

        private void HandleNumChanged(int id)
        {
            if (id == ItemConst.ShadowStaminaID)
            {
                e_exploreItemNumTxt.text = $"{data.Stamina}/{ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_max).Value}";
            }
        }

        private void RefreshTime()
        {
            // e_exploreEndTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips5, $"<color=#65ED7F>{GameUtils.FormatTime(data.ExploreCd)}</color>");
            if (data.EventGiftCd > 0)
            {
                e_giftTimeTxt.gameObject.SetActive(true);
                e_giftTimeTxt.text = GameUtils.FormatTime(data.EventGiftCd);
            }
            else
            {
                e_giftTimeTxt.gameObject.SetActive(false);
            }
        }

        private void HandleShadowEnergyOver()
        {
            energyOver = true;
            // var boxParam = new MessageBoxParam(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips43), MessageBoxType.OkOnly, () =>
            // {
            //     energyOver = false;
            //     Refresh();
            // });
            // ManagerCenter.UiMgr.ShowMessageBox(boxParam);
        }

        private void HandleNextEventShadow(IMessage iMessage)
        {
            var data = iMessage as RspNextEventShadow;
            if (data.Status == 0)
            {
                ExploreProgress();
            }
        }

        private void HandleDoEventShadow(IMessage iMessage)
        {
            var message = iMessage as RspDoEventShadow;
            if (message.Status == 0)
            {
                RefreshSelfInfo();
                EventEndProgress();
                GameUtils.ShowServerRewards(message.Rewards);
                if (data.CurShadowEvent.EventType == ShadowEvent.EventEnum.Shop && data.CurShadowEvent.Complete)
                {
                    ActivityShadowController.Instance.OpenEventGiftUI();
                }
            }
        }

        private void HandleSyncShadow(IMessage iMessage)
        {
            var message = iMessage as RspSyncShadow;
            if (message.Status == 0)
            {
                if (curEventEnum != ShadowEvent.EventEnum.Rest && !data.AllowExplore)
                {
                    // var boxParam = new MessageBoxParam(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips44), MessageBoxType.OkOnly, () =>
                    // {
                    //     StopAnimation();
                    //     Refresh();
                    // });
                    // ManagerCenter.UiMgr.ShowMessageBox(boxParam);
                }
                else
                {
                    StopAnimation();
                    Refresh();
                }
            }
        }

        private void HandleNextFloorShadow(IMessage iMessage)
        {
            var message = iMessage as RspNextFloorShadow;
            if (message.Status == 0)
            {
                Refresh();
            }
        }

        public override void OnClose()
        {
            StopAnimation();
        }

        private void StopAnimation()
        {
            if (sid1 != 0)
            {
                RETime.Instance.UnSchedule(sid1);
                sid1 = 0;
            }

            if (sid2 != 0)
            {
                RETime.Instance.UnSchedule(sid2);
                sid2 = 0;
            }

            if (sid3 != 0)
            {
                RETime.Instance.UnSchedule(sid3);
                sid3 = 0;
            }

            characterSpine.GetComponent<RectTransform>().DOKill();
            e_bgGo.GetComponent<Animator>().enabled = false;
        }

        private void HandleActivityEnd(int actId)
        {
            // if (DataCenter.ActivityShadowData.ActId == actId)
            // {
            //     var boxParam = new MessageBoxParam(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips27), MessageBoxType.OkOnly, () => { ActivityShadowController.Instance.CloseAll(); });
            //     ManagerCenter.UiMgr.ShowMessageBox(boxParam);
            // }
        }

        private void HandleShadowFlagDefeated()
        {
            if (data.CurShadowEvent.IsFlag)
                ActivityShadowController.Instance.SendDoEventShadow(data.ActId);
        }
    }
}