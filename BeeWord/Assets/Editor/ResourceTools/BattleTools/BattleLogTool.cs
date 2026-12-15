using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class BattleLogTool : EditorWindow
{ 
    public static void OpenWindow()
    {
        var window = GetWindow<BattleLogTool>();
        window.titleContent = new GUIContent($"战斗日志差异对比工具");
    }
    private string path1 = "拖拽对比文件1到这。";
    private string path2 = "拖拽对比文件2到这。";
    //日志对比的标志位
    private string flag = "LogStart1";
    private void OnGUI()
    {  
        EditorGUILayout.BeginHorizontal();
        Rect rect1 = EditorGUILayout.GetControlRect(GUILayout.Width(255),GUILayout.Height(255));
        //将上面的框作为文本输入框  
        path1 = EditorGUI.TextField(rect1, path1);
        Rect rect2 = EditorGUILayout.GetControlRect(GUILayout.Width(255),GUILayout.Height(255));
        //将上面的框作为文本输入框  
        path2 = EditorGUI.TextField(rect2, path2);
        EditorGUILayout.EndHorizontal(); 
        //处理拖拽
        //如果鼠标正在拖拽中或拖拽结束时，并且鼠标所在位置在文本输入框内  
        if ((Event.current.type == EventType.DragUpdated || Event.current.type == EventType.DragExited))
        {
            if(rect1.Contains(Event.current.mousePosition))
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Generic;
                if (DragAndDrop.paths != null && DragAndDrop.paths.Length > 0)
                {
                    path1 = DragAndDrop.paths[0];
                }
            }
            else if(rect2.Contains(Event.current.mousePosition))
            { 
                DragAndDrop.visualMode = DragAndDropVisualMode.Generic;
                if (DragAndDrop.paths != null && DragAndDrop.paths.Length > 0)
                {
                    path2 = DragAndDrop.paths[0];
                }
            }
        }
        if(GUILayout.Button("对比差异"))
        {
            //一样的文件
            if(path1 == path2)
            { 
                EditorUtility.DisplayDialog("错误","两个对比文件一样，请重新选择不一样的文件进行对比！","确定");
                return;
            }
            LogCompare();
        }
    }

    /// <summary>
    /// 对比数据
    /// </summary>
    private void LogCompare()
    {
        string path1Str = $"{path1}"; 
        string path2Str = $"{path2}";
        var file1Lines = File.ReadAllLines(path1Str).ToList();
        //赛选关键信息
        file1Lines = file1Lines.FindAll(a=> a.IndexOf(flag) >= 0 && a.Split(':').Length == 6);
        var file2Lines = File.ReadAllLines(path2Str).ToList(); 
        //赛选关键信息
        file2Lines = file2Lines.FindAll(b=> b.IndexOf(flag) >= 0 && b.Split(':').Length == 6);
        bool isShow = false;
        for(int i=0;i<file1Lines.Count;i++)
        {
            //对比信息1的长度比对比信息2长
            if(i >= file2Lines.Count)
            {
                EditorUtility.DisplayDialog("提示",$"对比没有发现错误，左边的对比文件长度比右边长，无法再进行对比。","确定");
                isShow = true;
                break;
            }
            string file1LineStr = file1Lines[i];
            string file2LineStr = file2Lines[i];
            string battle1Info = "";
            string battle2Info = "";
            //有战斗信息标志
            if(file1LineStr.IndexOf(flag) >= 0)
            {
                string []infos = file1LineStr.Split(':');
                battle1Info = infos[2];
            }
            if(file2LineStr.IndexOf(flag) >= 0)
            {
                string []infos = file2LineStr.Split(':');
                battle2Info = infos[2];
            }
            //对比数据
            if(battle1Info != battle2Info)
            {
                Debug.Log($"===请注意在{i}行出现了数据不一致===");
                Debug.Log($"===对比文件1信息:{file1LineStr}===");
                Debug.Log($"===对比文件2信息:{file2LineStr}===");
                EditorUtility.DisplayDialog("提示",$"请注意在{i}行出现了数据不一致,详细信息请看控制台。","确定"); 
                isShow = true;
                break;
            }
        }
        if(!isShow)
            EditorUtility.DisplayDialog("提示",$"对比没有发现错误，右边的对比文件长度比左边长，无法再进行对比。","确定");
    }
}
