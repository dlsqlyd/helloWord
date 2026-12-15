using UnityEngine; 
using Spine.Unity;
using SP.Base;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using Google.Protobuf;
using SP.Framework;
using DG.Tweening;
using DG.Tweening.Core;
using System.Collections.Generic;
namespace Slot.Game
{
	public class HuntingObj : HuntingObjBase
	{
        public SkeletonGraphic huntShoot;
        public SkeletonGraphic huntBg;
        public GameObject shootEffect;
        public Animator huntingImgAni;
        public GameObject autoBtnEffect;
        public CommonRes3Obj CommonRes3;
        private string spineAttack = "attack";
        private Vector3 huntingImgLocaPos;
        private Vector3 huntingLocalScale;
        private Dictionary<string,bool> loadEffected = new Dictionary<string, bool>();
        
        public override void Init()
        {
            base.Init();
            huntingImgLocaPos = e_huntingImg.transform.localPosition;
            huntingLocalScale = e_huntingImg.transform.localScale;
        }
        public override void Refresh()
        {
            shootEffect.SetActive(false);
            e_svipTxt.text = ConfigCenter.GetGlobalString("ConfHuntText2");
            e_bagTxt.text = ConfigCenter.GetGlobalString("ConfHuntText3");
            e_guildTxt.text = ConfigCenter.GetGlobalString("ConfHuntText4");
            e_clickBtn.enabled = true;
            ReFreshAutoStatu();
            CheckProdu();
            RefreshFinger();
            //
            bool isIOSExamine = PayController.Instance.IsIOSExamine;
            e_svipBtn.gameObject.SetActive(!isIOSExamine);
            e_autoBtn.gameObject.SetActive(!isIOSExamine);
            e_bagBtn.gameObject.SetActive(!isIOSExamine);
        }

        private void RefreshFinger()
        {
            bool isHunting = HuntingController.Instance.IsHunting();
            e_guideFingerGo.SetActive(!isHunting);
        }

        private void CheckProdu()
        {
            e_huntingImg.gameObject.SetActive(false);
            if (DataCenter.HuntingData.HuntStatus == 0 && DataCenter.HuntingData.GetBagAllCount() > 0)
            { 
                int id = DataCenter.HuntingData.GetBagFirstId();
                HuntProductsCfg productsCfg = ConfigCenter.HuntProductsCfgColl.GetDataById(id);
                baseUI.SetImageSprite(e_huntingImg, GameConst.IconHuntingPath, productsCfg.Icon, (img) =>
                {
                    img.SetNativeSize();
                    e_huntingImg.gameObject.SetActive(true);
                });
                GetQltEffect(productsCfg.Quality);
                //已经有猎物直接保存
                HuntingController.Instance.SaveHunting();
            }
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntRecovery, HandleHuntRecovery);                   //狩猎回收
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntChangeStatus, HandleHuntChangeStatus);               //狩猎状态切换
            DataEvent.HuntContainer.AddListener(HuntEventType.HuntingAuto, HandleHuntingAuto);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntRecovery, HandleHuntRecovery);                   //狩猎回收
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntChangeStatus, HandleHuntChangeStatus);               //狩猎状态切换
            DataEvent.HuntContainer.RemoveListener(HuntEventType.HuntingAuto, HandleHuntingAuto);
        }

        private void HandleHuntingAuto()
        {
            ReFreshAutoStatu();
        }

        private void HandleHuntChangeStatus(IMessage message)
        {
            RspHuntChangeStatus data = message as RspHuntChangeStatus;
            if (data.Status != 0)
            {
                return;
            }
            ReFreshAutoStatu();
        }

        private void ReFreshAutoStatu()
        {
            bool isAuto = DataCenter.HuntingData.IsAutoHunting();
            if (DataCenter.HuntingData.HuntStatus == 1 && isAuto)
            {
                autoBtnEffect.SetActive(true);
                e_autoTxt.text = ConfigCenter.GetGlobalString("ConfHuntText10");
            }
            else
            {
                autoBtnEffect.SetActive(false);
                e_autoTxt.text = ConfigCenter.GetGlobalString("ConfHuntText5");
            }
        }

        private void HandleHuntRecovery(IMessage message)
        {
            RspHuntRecovery data = message as RspHuntRecovery;
            if (data.Status != 0)
                return;
            CheckProdu();
        }

        private void HandleHuntPrey(IMessage message)
        {
            RspHuntPrey data = message as RspHuntPrey;
            if (data.Status != 0)
            {
                e_clickBtn.enabled = true;
                return;
            }
            HuntingController.Instance.SaveHunting();
            RefreshFinger();
            e_huntingImg.gameObject.CheckSetActive(false);
            PlayShoot(data.RewardId != 1);
            if (data.RewardId == 1)
            {
                PlayShoot(false); 
                //没有打到
                RETime.Instance.CreateSchedule(() =>
                {
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText6"));
                    e_clickBtn.enabled = true;
                }, 1f);
                return;
            }
            // 
            HuntProductsCfg productsCfg = ConfigCenter.HuntProductsCfgColl.GetDataById(data.RewardId);
            RETime.Instance.CreateSchedule(() =>
            {
                string path = productsCfg.Type == 3 ? GameConst.IconItemPath : GameConst.IconHuntingPath;
                baseUI.SetImageSprite(e_huntingImg, path, productsCfg.Icon, (img) =>
                {
                    img.SetNativeSize();
                    e_huntEffecRtf.SetActive(true);
                    e_huntingImg.gameObject.CheckSetActive(true);
                    if (data.HuntStatus == 0)
                    {
                        huntingImgAni.Play("e_hunting_img");
                    }
                    else
                    {
                        huntingImgAni.Play("e_hunting_img_auto");
                        RETime.Instance.CreateSchedule(() => 
                        {
                            e_huntEffecRtf.SetActive(false);
                        },0.75f);
                    }
                    //
                    FlyHuntingBag();
                });
                if(productsCfg.Type == 3)
                {
                    RETime.Instance.CreateSchedule(() =>
                    {
                        e_huntingImg.gameObject.CheckSetActive(false);
                    }, 1f);
                }
                GetQltEffect(productsCfg.Quality);
                e_clickBtn.enabled = true;
                if (data.HuntStatus == 0 && productsCfg.Type != 3)
                    HuntingController.Instance.OpenHuntingResolveUI(productsCfg.Id);
                huntBg.AnimationState.SetAnimation(0, "idle", true);
                huntShoot.AnimationState.SetAnimation(0, "idle", true);
                bool auto = DataCenter.HuntingData.IsAutoHunting();
                if (!auto && DataCenter.HuntingData.HuntStatus == 1)
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText11"));
            }, 1.0f);
        }

        private void GetQltEffect(int qlt)
        {
            string effectPath = $"prefabs/ui_effect/hunt/ui_prey_quality_effect_{qlt}.prefab";
            if (e_huntEffecRtf == null || baseUI == null)
                return;
            if (e_huntEffecRtf.childCount > 0)
            {
                e_huntEffecRtf.SetShowChild(false);
                bool haveEffect = false;
                for (int i = 0;i< e_huntEffecRtf.childCount;i++)
                {
                    Transform tr = e_huntEffecRtf.GetChild(i);
                    if (tr.name == effectPath)
                    {
                        tr.SetActive(true);
                        haveEffect = true;
                        UIEffect uIEffect = tr.GetComponent<UIEffect>();
                        uIEffect.SetSortingOrderByObj(this.baseUI.BaseCanvas.sortingOrder);
                        break;
                    }
                }
                //已经加载
                if (haveEffect)
                    return;
            }
            if (loadEffected.ContainsKey(effectPath))
                return;
            baseUI.LoadAssetAsync<GameObject>(effectPath, (go) =>
            {
                if (go == null || e_huntEffecRtf == null)
                {
                    baseUI.ReleaseGameObject(go);
                    return;
                }
                GameObject gameObj = GameObject.Instantiate(go, e_huntEffecRtf);
                gameObj.name = effectPath;
                UIEffect uIEffect = gameObj.GetComponent<UIEffect>();
                uIEffect.SetSortingOrderByObj(baseUI.BaseCanvas.sortingOrder);
            });
            loadEffected.Add(effectPath, true);
        }

        //猎物飞到背包
        private void FlyHuntingBag()
        {
            //e_huntingImg.transform.DOScale(0.2f, 0.5f);
            //Tweener tweener = e_huntingImg.transform.DOLocalMove(e_bagBtn.transform.localPosition, 0.5f);
            //tweener.onComplete = () =>
            //{
            //    e_huntingImg.gameObject.SetActive(false);
            //    e_huntingImg.transform.localPosition = huntingImgLocaPos;
            //    e_huntingImg.transform.localScale = huntingLocalScale;
            //};
        }

        protected override void OnClickBtn()
        {
            //停止自动狩猎
            bool isAuto = DataCenter.HuntingData.IsAutoHunting();
            if (isAuto && DataCenter.HuntingData.HuntStatus == 1)
            {
                //暂停自动狩猎
                DataCenter.HuntingData.SaveAutoHunting(0);
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText7"));
                ReFreshAutoStatu();
                return;
            }
            //需要处理才能狩猎
            if (DataCenter.HuntingData.GetBagAllCount() > 0)
            {
                if(DataCenter.HuntingData.HuntStatus == 0)
                {
                    int id = DataCenter.HuntingData.GetBagFirstId();
                    HuntingController.Instance.OpenHuntingResolveUI(id);
                }
                else
                {
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText9"));
                }
                return;
            }
            long itemNum = DataCenter.BagData.GetItemNum(ItemConst.HuntingArrow);
            if (itemNum <= 0)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfCommon3"));
                return;
            }
            //需要先切换状态
            if (DataCenter.HuntingData.HuntStatus == 1)
                HuntingController.Instance.SendReqHuntChangeStatus(0);
            //手动狩猎
            e_clickBtn.enabled = false;
            HuntingController.Instance.SendReqHuntPrey(0);
        }

        private void SetItemTime()
        {
            int maxCount = DataCenter.HuntingData.MaxCount;
            int[] restoreItem = HuntingController.Instance.RestoreItem;
            int nextTime = DataCenter.HuntingData.GetNextRestoreTime();
            CommonRes3.SetDatat(RewardType.Item, ItemConst.HuntingArrow, maxCount, nextTime, restoreItem[0]);
        }

        protected override void OnBagBtn()
        {
            if(!DataCenter.HuntingData.PayPriBuy)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText8"));
                return;
            }
            SetItemTime();
            HuntingController.Instance.OpenHuntingBagUI();
        }

        protected override void OnGuildBtn()
        {
            HuntingController.Instance.OpenHuntingGuildUI();
        }

        protected override void OnSvipBtn()
        {
            HuntingController.Instance.OpenHuntingSvipUI();
        } 

        protected override void OnAutoBtn()
        {
            if(!DataCenter.HuntingData.PayPriBuy)
            {
                HuntingController.Instance.OpenHuntingSvipUI();
                return;
            }
            //停止自动狩猎
            bool isAuto = DataCenter.HuntingData.IsAutoHunting();
            if (isAuto && DataCenter.HuntingData.HuntStatus == 1)
            {
                //暂停自动狩猎
                DataCenter.HuntingData.SaveAutoHunting(0);
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText7"));
                ReFreshAutoStatu();
                return;
            }
            long itemNum = DataCenter.BagData.GetItemNum(ItemConst.HuntingArrow);
            if(itemNum <= 0)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfCommon3"));
                return;
            }
            if (DataCenter.HuntingData.GetBagAllCount() > 0)
            {
                if(DataCenter.HuntingData.HuntStatus == 0)
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText17"));
                else
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText9"));
                return;
            }
            //切换为自动
            if (DataCenter.HuntingData.HuntStatus == 0)
                HuntingController.Instance.SendReqHuntChangeStatus(1);
            //存储为自动
            DataCenter.HuntingData.SaveAutoHunting(1);
            ReFreshAutoStatu();
        }

        //射击
        private void PlayShoot(bool isReward)
        {
            huntShoot.AnimationState.SetAnimation(0, spineAttack, false);
            Random.InitState((int)Time.realtimeSinceStartup);
            string spineName = null;
            int index = 1;
            if (isReward)
            {
                index = Random.Range(1, 5);
                spineName = "award0" + index;
            }
            else
            {
                index = Random.Range(1, 4);
                spineName = "hit0" + index;
            }
            RETime.Instance.CreateBattleSchedule(() =>
            {
                huntBg.AnimationState.SetAnimation(0, spineName, false);
                shootEffect.SetActive(false);
                shootEffect.SetActive(true); 
            }, 0.9f);
        }
    }
}
