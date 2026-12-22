#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
    public class CommonStarHObj : CommonStarHObjBase
    {
        private enum StarColor
        {
            Yellow = 5, // 1-5星 黄色
            Pink = 10, // 6-10星 粉色
            Red = 15, // 11-15 红色
            BlackRed = 20, // 16-20 暗红
            Purple = 25, // 21-25 紫色
            DeepPurple = 30, // 26-30 深紫色
        }

        public void SetStarNum(int num, BaseUI ui, bool showEmpty = false)
        {
            if (num <= 0)
            {
                if (showEmpty)
                {
                    ui.SetImageSprite(e_star1Img, GameConst.ImageCommonPath, "common_star4");
                    ui.SetImageSprite(e_star2Img, GameConst.ImageCommonPath, "common_star4");
                    ui.SetImageSprite(e_star3Img, GameConst.ImageCommonPath, "common_star4");
                    ui.SetImageSprite(e_star4Img, GameConst.ImageCommonPath, "common_star4");
                    ui.SetImageSprite(e_star5Img, GameConst.ImageCommonPath, "common_star4");
                }
                else
                {
                    e_star1Img.gameObject.SetActive(false);
                    e_star2Img.gameObject.SetActive(false);
                    e_star3Img.gameObject.SetActive(false);
                    e_star4Img.gameObject.SetActive(false);
                    e_star5Img.gameObject.SetActive(false);
                }
                return;
            }

            if (num <= (int)StarColor.Yellow)
            {
                e_star1Img.gameObject.SetActive(num >= 1);
                e_star2Img.gameObject.SetActive(num >= 2);
                e_star3Img.gameObject.SetActive(num >= 3);
                e_star4Img.gameObject.SetActive(num >= 4);
                e_star5Img.gameObject.SetActive(num >= 5);

                ui.SetImageSprite(e_star1Img, GameConst.ImageCommonPath, "common_star1");
                ui.SetImageSprite(e_star2Img, GameConst.ImageCommonPath, "common_star1");
                ui.SetImageSprite(e_star3Img, GameConst.ImageCommonPath, "common_star1");
                ui.SetImageSprite(e_star4Img, GameConst.ImageCommonPath, "common_star1");
                ui.SetImageSprite(e_star5Img, GameConst.ImageCommonPath, "common_star1");

                return;
            }

            if (num <= (int)StarColor.Pink)
            {
                e_star1Img.gameObject.SetActive(num - 5 >= 1);
                e_star2Img.gameObject.SetActive(num - 5 >= 2);
                e_star3Img.gameObject.SetActive(num - 5 >= 3);
                e_star4Img.gameObject.SetActive(num - 5 >= 4);
                e_star5Img.gameObject.SetActive(num - 5 >= 5);

                ui.SetImageSprite(e_star1Img, GameConst.ImageCommonPath, "common_star2");
                ui.SetImageSprite(e_star2Img, GameConst.ImageCommonPath, "common_star2");
                ui.SetImageSprite(e_star3Img, GameConst.ImageCommonPath, "common_star2");
                ui.SetImageSprite(e_star4Img, GameConst.ImageCommonPath, "common_star2");
                ui.SetImageSprite(e_star5Img, GameConst.ImageCommonPath, "common_star2");

                return;
            }

            if (num <= (int)StarColor.Red)
            {
                e_star1Img.gameObject.SetActive(num - 10 >= 1);
                e_star2Img.gameObject.SetActive(num - 10 >= 2);
                e_star3Img.gameObject.SetActive(num - 10 >= 3);
                e_star4Img.gameObject.SetActive(num - 10 >= 4);
                e_star5Img.gameObject.SetActive(num - 10 >= 5);

                ui.SetImageSprite(e_star1Img, GameConst.ImageCommonPath, "common_star3");
                ui.SetImageSprite(e_star2Img, GameConst.ImageCommonPath, "common_star3");
                ui.SetImageSprite(e_star3Img, GameConst.ImageCommonPath, "common_star3");
                ui.SetImageSprite(e_star4Img, GameConst.ImageCommonPath, "common_star3");
                ui.SetImageSprite(e_star5Img, GameConst.ImageCommonPath, "common_star3");

                return;
            }

            if (num <= (int)StarColor.BlackRed)
            {
                e_star1Img.gameObject.SetActive(num - 15 >= 1);
                e_star2Img.gameObject.SetActive(num - 15 >= 2);
                e_star3Img.gameObject.SetActive(num - 15 >= 3);
                e_star4Img.gameObject.SetActive(num - 15 >= 4);
                e_star5Img.gameObject.SetActive(num - 15 >= 5);

                ui.SetImageSprite(e_star1Img, GameConst.ImageCommonPath, "common_star4");
                ui.SetImageSprite(e_star2Img, GameConst.ImageCommonPath, "common_star4");
                ui.SetImageSprite(e_star3Img, GameConst.ImageCommonPath, "common_star4");
                ui.SetImageSprite(e_star4Img, GameConst.ImageCommonPath, "common_star4");
                ui.SetImageSprite(e_star5Img, GameConst.ImageCommonPath, "common_star4");

                return;
            }

            if (num <= (int)StarColor.Purple)
            {
                e_star1Img.gameObject.SetActive(num - 20 >= 1);
                e_star2Img.gameObject.SetActive(num - 20 >= 2);
                e_star3Img.gameObject.SetActive(num - 20 >= 3);
                e_star4Img.gameObject.SetActive(num - 20 >= 4);
                e_star5Img.gameObject.SetActive(num - 20 >= 5);

                ui.SetImageSprite(e_star1Img, GameConst.ImageCommonPath, "common_star5");
                ui.SetImageSprite(e_star2Img, GameConst.ImageCommonPath, "common_star5");
                ui.SetImageSprite(e_star3Img, GameConst.ImageCommonPath, "common_star5");
                ui.SetImageSprite(e_star4Img, GameConst.ImageCommonPath, "common_star5");
                ui.SetImageSprite(e_star5Img, GameConst.ImageCommonPath, "common_star5");

                return;
            }

            if (num <= (int)StarColor.DeepPurple)
            {
                e_star1Img.gameObject.SetActive(num - 25 >= 1);
                e_star2Img.gameObject.SetActive(num - 25 >= 2);
                e_star3Img.gameObject.SetActive(num - 25 >= 3);
                e_star4Img.gameObject.SetActive(num - 25 >= 4);
                e_star5Img.gameObject.SetActive(num - 25 >= 5);

                ui.SetImageSprite(e_star1Img, GameConst.ImageCommonPath, "common_star6");
                ui.SetImageSprite(e_star2Img, GameConst.ImageCommonPath, "common_star6");
                ui.SetImageSprite(e_star3Img, GameConst.ImageCommonPath, "common_star6");
                ui.SetImageSprite(e_star4Img, GameConst.ImageCommonPath, "common_star6");
                ui.SetImageSprite(e_star5Img, GameConst.ImageCommonPath, "common_star6");

                return;
            }
        }
    }
}

#endif  // [disabled]
