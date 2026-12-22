using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public partial class GamemainUI
    {
        private Button hoverReward, slotReward;
        private float nextRewardTap;

        private Button CreateRewardButton(bool hover)
        {
            var go=new GameObject(hover ? "e_hover_reward_btn" : "e_slot_reward_btn",
                typeof(RectTransform),typeof(CanvasRenderer),typeof(BeeRewardBadge),typeof(Button));
            go.layer=e_trayGo.layer;
            var rect=(RectTransform)go.transform;
            rect.SetParent(e_trayGo.transform.parent,false);
            rect.sizeDelta=new Vector2(106,68);
            var button=go.GetComponent<Button>();
            button.targetGraphic=go.GetComponent<BeeRewardBadge>();
            button.navigation=new Navigation { mode=Navigation.Mode.None };
            button.onClick.AddListener(()=>RequestExpansion(hover));

            var label=new GameObject("e_bonus_txt",typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));
            label.layer=go.layer;
            var text=label.GetComponent<TextMeshProUGUI>();
            text.rectTransform.SetParent(rect,false);
            text.rectTransform.sizeDelta=new Vector2(56,44);
            text.rectTransform.anchoredPosition=new Vector2(18,2);
            text.font=e_countTxt.font;
            text.alignment=TextAlignmentOptions.Center;
            text.fontSize=30;
            text.enableAutoSizing=true;
            text.fontSizeMin=18;
            text.fontSizeMax=30;
            text.color=Color.white;
            text.raycastTarget=false;
            text.text=hover ? "+"+BeeRound.HoverIncrement : "+1";
            return button;
        }

        private void SetupRewardButtons()
        {
            if (!hoverReward) hoverReward=CreateRewardButton(true);
            if (!slotReward) slotReward=CreateRewardButton(false);
            var tray=(RectTransform)e_trayGo.transform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(tray);
            float scale=Mathf.Min(1,900f/Mathf.Max(1,tray.rect.width));
            tray.localScale=Vector3.one*scale;
            hoverReward.transform.localPosition=e_hoverGo.transform.localPosition+new Vector3(103,38);
            slotReward.transform.localPosition=tray.localPosition+new Vector3(tray.rect.xMax*scale-12,tray.rect.yMax*scale-7);
            hoverReward.gameObject.SetActive(round.HoverRewards<BeeRound.MaxRewardUses);
            slotReward.gameObject.SetActive(round.SlotRewards<BeeRound.MaxRewardUses);
        }

        private void RequestExpansion(bool hover)
        {
            var session=round;
            if (rebuilding || session==null || session.Complete || session!=BeeGameManager.Instance.Round ||
                Time.unscaledTime<nextRewardTap || AdsController.Instance.IsShowing) return;
            if ((hover ? session.HoverRewards : session.SlotRewards)>=BeeRound.MaxRewardUses) return;
            nextRewardTap=Time.unscaledTime+.5f;
            CancelPreview();
            AdsController.Instance.ShowRewardAds(hover ? AdsController.HoverPlacement : AdsController.SlotPlacement,()=>
            {
                var manager=BeeGameManager.Instance;
                if (manager.Round!=session || !session.TryGrantExpansion(hover)) return;
                // 广告期间界面可能暂时关闭，重建时从本局数据恢复。
                if (!this || !isActiveAndEnabled || session!=round) return;
                if (!hover)
                {
                    var queue=game.slotQueue.slots;
                    var added=queue[queue.Length-1];
                    if (!slots.ContainsKey(added.slotIndex))
                        slots.Add(added.slotIndex,manager.AddSlotView(e_trayGo.transform,added));
                }
                shownAir=-1;
                RefreshCount();
                SetupRewardButtons();
            });
        }
    }
}
