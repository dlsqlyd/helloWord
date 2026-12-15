using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class FirstTopUpController : BaseController<FirstTopUpController>
    {
        [Preserve]
        public FirstTopUpController() { }
        //主UI
        private const string uiPath = "prefabs/ui/first_top_up/first_top_up_ui.prefab";

        public bool NeedCheckLoginPopUp;

        public override void InitController()
        {
            base.InitController();
            NeedCheckLoginPopUp = false;
        }

        /// <summary>
        /// 打开UI
        /// </summary>
        public void OpenFirstTopUpUI()
        {
            // ManagerCenter.PopUpMgr.OpenUI(uiPath);
            //ManagerCenter.UiMgr.OpenUI<FirstTopUpUI>(uiPath);
        }

        public void CheckAndOpenFirstTopUpUI()
        {
            if (PayController.Instance.IsIOSExamine) return; // iOS审核模式下不打开弹窗

            // 如果奖励已经领完了则不弹窗
            bool isGoatAll = DataCenter.FirstTopUpData.IsGotAll();
            if (isGoatAll) return;

            if (NeedCheckLoginPopUp) // 首次登录弹窗
            {
                NeedCheckLoginPopUp = false;
                OpenFirstTopUpUI();
                return;
            }

            // string key = "First_Top_ui_controller_2005";
            // int passedKey = DataUtils.GetLocalPrivateIntData(key, 0);
            // Debug.LogError(passedKey);
            // if (passedKey == 0 && DataCenter.AdventureData.BattleChapter == 2005) //2 - 5这一关战斗结束，不论胜负都弹出
            // {
            //     DataUtils.SetLocalPrivateIntData(key, 1);
            //     OpenFirstTopUpUI();
            //     return;
            // }

            if (BattleController.Instance.IsTriggerFail) // 失败检测是否弹出首充礼包
            {
                BattleController.Instance.IsTriggerFail = false;
                // 章节1~5 失败之后都会弹出弹窗
                int chapterId = DataCenter.AdventureData.BattleChapter;
                var chapters = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.firstTopUP).ValueList;
                var isUnlockAll = DataCenter.FirstTopUpData.IsUnlockAll();
                if (chapterId <= chapters[1] && chapterId >= chapters[0] && !isUnlockAll)
                {
                    OpenFirstTopUpUI();
                }
            }
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspInitialChargeDraw, HandleInitialChargeDraw);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspInitialChargeDraw, HandleInitialChargeDraw);
        }

        /// <summary>
        /// 发送领取首充礼物
        /// </summary>
        /// <param name="day"></param>
        public void SendInitialChargeDraw(int day, int rechargeId)
        {
            ReqInitialChargeDraw req = new ReqInitialChargeDraw();
            req.Day = day;
            req.RechargeId = rechargeId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqInitialChargeDraw, req);
        }

        private void HandleInitialChargeDraw(IMessage message)
        {
            RspInitialChargeDraw rsp = message as RspInitialChargeDraw;
            if (rsp.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspInitialChargeDraw, rsp.Status);
                return;
            }
            GameUtils.ShowServerRewards(rsp.Rewards);
        }
    }
}