using UnityEngine;
using UnityEditor;
using SP.Framework;

namespace Slot.Editor
{
    [CustomEditor(typeof(REGridLayout))]
    public class REGridLayoutInspector : UnityEditor.Editor
    {
        private REGridLayout layout;
        private bool isDirty = false;
        private float tmpFloat = 0.0f;
        private TextAnchor tmpTextAnchor = TextAnchor.UpperLeft;
        private REGridLayout.Corner tmpCorner = REGridLayout.Corner.UpperLeft;
        private Vector2 hundred = new Vector2(100, 100);
        private Vector2 tmpVector2 = Vector2.zero;
        private REGridLayout.Constraint tmpConstraint = REGridLayout.Constraint.Flexible;
        private int tmpInt = 0;

        private void OnEnable()
        {
            layout = target as REGridLayout;
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.BeginVertical();

            tmpFloat = EditorGUILayout.FloatField("Left", layout.Left);
            if (layout.Left != tmpFloat)
            {
                isDirty = true;
                layout.Left = tmpFloat;
            }
            tmpFloat = EditorGUILayout.FloatField("Right", layout.Right);
            if (layout.Right != tmpFloat)
            {
                isDirty = true;
                layout.Right = tmpFloat;
            }
            tmpFloat = EditorGUILayout.FloatField("Top", layout.Top);
            if (layout.Top != tmpFloat)
            {
                isDirty = true;
                layout.Top = tmpFloat;
            }
            tmpFloat = EditorGUILayout.FloatField("Bottom", layout.Bottom);
            if (layout.Bottom != tmpFloat)
            {
                isDirty = true;
                layout.Bottom = tmpFloat;
            }

            tmpTextAnchor = (TextAnchor)EditorGUILayout.Popup("Child Alignment", (int)layout.ChildAlignment, new string[]
            {
                "UpperLeft",
                "UpperCenter",
                "UpperRight",
                "MiddleLeft",
                "MiddleCenter",
                "MiddleRight",
                "LowerLeft",
                "LowerCenter",
                "LowerRight",
            });

            if (layout.ChildAlignment != tmpTextAnchor)
            {
                isDirty = true;
                layout.ChildAlignment = tmpTextAnchor;
            }

            tmpCorner = (REGridLayout.Corner)EditorGUILayout.Popup("StartCorner", (int)layout.StartCorner,
                new string[]
                {
                    "UpperLeft",
                    "UpperRight",
                    "LowerLeft",
                    "LowerRight",
                });
            if (tmpCorner != layout.StartCorner)
            {
                isDirty = true;
                layout.StartCorner = tmpCorner;
            }

            tmpVector2 = EditorGUILayout.Vector2Field("CellSize", layout.CellSize);
            if (layout.CellSize != tmpVector2)
            {
                if (tmpVector2.x <= 0 || tmpVector2.y <= 0)
                {
                    layout.CellSize = hundred;
                    isDirty = true;
                }
                else
                {
                    layout.CellSize = tmpVector2;
                    isDirty = true;
                }
            }

            tmpVector2 = EditorGUILayout.Vector2Field("Spaceing", layout.Spaceing);
            if (layout.Spaceing != tmpVector2)
            {
                isDirty = true;
                layout.Spaceing = tmpVector2;
            }

            tmpConstraint = (REGridLayout.Constraint)EditorGUILayout.Popup("ConstraintType", (int)layout.ConstraintType, new string[]
            {
                "Flexible",
                "FixedColumnCount",
                "FixedRowCount"
            });

            if (tmpConstraint != layout.ConstraintType)
            {
                isDirty = true;
                layout.ConstraintType = tmpConstraint;
            }

            if (layout.ConstraintType == REGridLayout.Constraint.Flexible)
            {

            }
            else if (layout.ConstraintType == REGridLayout.Constraint.FixedColumnCount)
            {
                tmpInt = EditorGUILayout.IntField("ConstraintCount", layout.ConstraintCount);
                if (tmpInt != layout.ConstraintCount)
                {
                    isDirty = true;
                    layout.ConstraintCount = tmpInt;
                }
            }
            else if (layout.ConstraintType == REGridLayout.Constraint.FixedRowCount)
            {
                tmpInt = EditorGUILayout.IntField("ConstraintCount", layout.ConstraintCount);
                if (tmpInt != layout.ConstraintCount)
                {
                    isDirty = true;
                    layout.ConstraintCount = tmpInt;
                }
            }

            if (GUILayout.Button("孩子变化的时候手动刷新"))
            {
                layout.RefreshLayout();
            }

            if (isDirty)
            {
                EditorUtility.SetDirty(target);
                AssetDatabase.SaveAssets();
            }

            EditorGUILayout.EndVertical();
        }
    }
}
