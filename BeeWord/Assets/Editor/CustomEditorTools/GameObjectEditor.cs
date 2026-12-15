using UnityEditor;
using TMPro;
using System.Collections.Generic;
using UnityEngine;

namespace Slot.Editor
{
    public class GameObjectEditer : UnityEditor.Editor
    {
        [MenuItem("GameObject/UI/创建序列帧动画")]
        private static void CreateFrameAnimation()
        {
            FrameAnimationTools.CreateFrameAnimation();
        }

        [MenuItem("GameObject/UI/创建序列帧动画(父节点)")]
        private static void CreateFrameAnimationInParent()
        {
            FrameAnimationTools.CreateFrameAnimation(true);
        }

            //替换资源文件夹中全部Prefab的字体
        [MenuItem("GameObject/UI/替换所有TMP字体的TAG")]
        public static void ChangeFont_Prefab()
        {
            List<TextMeshProUGUI[]> textList = new List<TextMeshProUGUI[]>();
            //获取Asset文件夹下所有Prefab的GUID
            string[] ids = AssetDatabase.FindAssets("t:Prefab");
            string tmpPath;
            GameObject tmpObj;
            TextMeshProUGUI[] tmpArr;
            for (int i = 0; i < ids.Length; i++)
            {
                tmpObj = null;
                tmpArr = null;
                //根据GUID获取路径
                tmpPath = AssetDatabase.GUIDToAssetPath(ids[i]);
                if (!string.IsNullOrEmpty(tmpPath))
                {
                    // if (!tmpPath.Contains("upgrade_slot_ui.prefab"))
                    // {
                    //     continue;
                    // }
                    //根据路径获取Prefab(GameObject)
                    tmpObj = AssetDatabase.LoadAssetAtPath(tmpPath, typeof(GameObject)) as GameObject;
                    if (tmpObj != null)
                    {
                        //获取Prefab及其子物体孙物体.......的所有Text组件
                        tmpArr = tmpObj.GetComponentsInChildren<TextMeshProUGUI>(true);
                        if (tmpArr != null && tmpArr.Length > 0)
                            textList.Add(tmpArr);
                    }
                }
            }
            //替换所有Text组件的字体
            int textCount = 0;
            for (int i = 0; i < textList.Count; i++)
            {
                for (int j = 0; j < textList[i].Length; j++)
                {
                    textCount++;
                    // textList[i][j].font = targetFont;
                    textList[i][j].gameObject.tag = "FontText";
                    Debug.Log("name = " +  textList[i][j].gameObject.name);
                }
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("<color=yellow> 当前ProJect共有：Prefab </color>" + ids.Length + "<color=yellow> 个，带有Text组件Prefab </color>" + textList.Count + "<color=green> 个，Text组件 </color>" + textCount + "<color=green> 个 </color>");
        }
    }
}