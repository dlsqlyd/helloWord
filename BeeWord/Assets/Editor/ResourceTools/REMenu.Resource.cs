using UnityEditor;

namespace Slot.Editor
{
    public static partial class REMenu
    {
        [MenuItem("资源工具/字体/生成美术字", priority = 101)]
        private static void OpenArtFontWindow()
        {
            ArtFontEditorWindow.OpenWindow();
        }

        [MenuItem("资源工具/贴图/导入icon", priority = 201)]
        private static void OpenImportIconWindow()
        {
            ImportIconWindow.OpenWindow();
        }

        [MenuItem("资源工具/贴图/导入img", priority = 202)]
        private static void OpenImportImgWindow()
        {
            ImportImgWindow.OpenWindow();
        }

        [MenuItem("资源工具/多语言/修改prefab上的tmp标签", priority = 301)]
        private static void DealLanguageTmp()
        {
            TmpTools.DealLanguageTmp();
        }


        [MenuItem("资源工具/多语言/替换prefab上的tmp字体", priority = 302)]
        private static void ReplaceTmpDeaultFont()
        {
            TmpTools.ReplaceTmpDefaultFont();
        }

        [MenuItem("资源工具/多语言/收集多语言文本集", priority = 303)]
        private static void GenerateStaticText()
        {
            TmpTools.GenerateStaticText();
        }

        [MenuItem("资源工具/马甲/收集类名", priority = 304)]
        private static void GenerateClass()
        {
            MajiaTools.CollectScriptFileName();
            // string str = "AA11aaAAaaaaaAAAAAAaAaAa22222";
            // UnityEngine.Debug.LogError(str.Replace("AA", "CC"));
        }

        [MenuItem("资源工具/马甲/替换类名", priority = 305)]
        private static void ReplaceClass()
        {
            MajiaTools.ReplaceScriptFileName();
            // string temp =  "    public class FashionUI : BaseUI";
            // string newStr = temp.Replace("FashionUI", "ShiZhuangUI");
            // UnityEngine.Debug.LogError("temp = " + temp);
            // UnityEngine.Debug.LogError("newStr = " + newStr);
        }

        [MenuItem("资源工具/预制体图集引用信息", priority = 306)]
        private static void CheckPrefabAtlasClass()
        {
            PrefabRefAtlasCheckTool.OpenWindow(false);
        }


        [MenuItem("资源工具/多语言图集引用信息", priority = 312)]
        private static void CheckLanguageAtlasClass()
        {
            PrefabRefAtlasCheckTool.OpenWindow(true);
        }


        [MenuItem("资源工具/表工具/检查宠物技能", priority = 307)]
        private static void CheckSpriteTool()
        {
            // ExcelCheckTools 依赖已删除的 Config/Proto/Data，整体注解
            // ExcelCheckTools.CheckSpriteTool();
        }
        
        [MenuItem("资源工具/检查UIState组件使用情况", priority = 308)]
        private static void CheckUIStateTool()
        {
            UIStateSpriteLegalityCheckTool.OpenWindow();
        }
        [MenuItem("资源工具/战斗Log对比", priority = 309)]
        private static void CheckBattleLogTool()
        {
            BattleLogTool.OpenWindow();
        }

        [MenuItem("资源工具/表工具/检查技能特效资源", priority = 313)]
        private static void CheckSkillEffectRes()
        {
            // SkillResCheckTool 依赖已删除的 Config/Proto/Data，整体注解
            // SkillResCheckTool.OpenWindow();
        }

        [MenuItem("资源工具/表工具/检查引导路径", priority = 314)]
        private static void CheckGuidePath()
        {
            // GuidePathCheckTool 依赖已删除的 Config/Proto/Data，整体注解
            // GuidePathCheckTool.OpenWindow();
        }

        //根据组件的文件名自动生成部分代码
        [MenuItem("资源工具/ECS组件/刷新", priority = 311)]
        private static void RefreshECSComponent()
        {
            TmpTools.RefreshECSComponent();            
        }

          //根据组件的文件名自动生成部分代码
        [MenuItem("资源工具/序列帧/收集动画帧数", priority = 311)]
        private static void CollectAllFrameCount()
        {
            FrameAnimationTools.CollectAllFrameCount();            
        }

    }
}