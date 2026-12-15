using UnityEngine;
using UnityEditor;
using Slot.Game;

namespace Slot.Editor
{
    public class BattleAreaSlotScene : UnityEditor.Editor
    {
        void OnSceneGUI()
        {
            // var areaSlot = (BattleAreaSlot)target;
            // var center = areaSlot.transform.position;
            // var p1 = new Vector3(center.x - areaSlot.width / 2, center.y - areaSlot.height / 2, center.z);
            // var p2 = new Vector3(center.x - areaSlot.width / 2, center.y + areaSlot.height / 2, center.z);
            // var p3 = new Vector3(center.x + areaSlot.width / 2, center.y + areaSlot.height / 2, center.z);
            // var p4 = new Vector3(center.x + areaSlot.width / 2, center.y - areaSlot.height / 2, center.z);

            // Handles.color = Color.green;
            // var guiStyle = new GUIStyle();
            // guiStyle.normal.textColor = Color.green;
            // Handles.Label(areaSlot.transform.position, "区域内随机挂点", guiStyle);
            // Handles.DrawLine(p1, p2, 2);
            // Handles.DrawLine(p2, p3, 2);
            // Handles.DrawLine(p3, p4, 2);
            // Handles.DrawLine(p4, p1, 2);
        }
    }
}