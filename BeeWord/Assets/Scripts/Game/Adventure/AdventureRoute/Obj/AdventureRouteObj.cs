using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;
namespace Slot.Game
{
	public class AdventureRouteObj : AdventureRouteObjBase
	{
        public bool IsFree { get; private set; }
        private int refreshVersion;

        public override void Init()
        {
            Recycle();
        }

        public void Refresh(MainChapterCfg cfg, bool notPassed)
        {
            int version = ++refreshVersion;
            IsFree = false;
            e_pathImg.gameObject.SetActive(false);
            // baseUI.SetImageSprite(e_pathImg, GameConst.ImageAdventurePath, cfg.Route, (Image image) =>
            // {
            //     if (version != refreshVersion)
            //     {
            //         return;
            //     }
            //
            //     if (image.sprite == null)
            //     {
            //         RELog.LogError($"Adventure route sprite load failed. levelId: {cfg.Id}, route: {cfg.Route}");
            //         return;
            //     }
            //
            //     image.SetNativeSize();
            //
            //     if (notPassed)
            //     {
            //         // image.color = Color.grey;
            //         image.color = new Color(0.3019758f, 0.3331487f, 0.735849f, 1);
            //     }
            //     else
            //     {
            //         image.color = Color.white;
            //     }
            //
            //     image.gameObject.SetActive(true);
            // });
            //
            // transform.localPosition = new Vector2(cfg.RouteCoordinate[0], cfg.RouteCoordinate[1]);
            transform.name = $"route_{cfg.Id}";
            gameObject.SetActive(true);
        }

        public void Recycle()
        {
            ++refreshVersion;
            IsFree = true;
            e_pathImg.gameObject.SetActive(false);
            gameObject.SetActive(false);
        }
    }
}
