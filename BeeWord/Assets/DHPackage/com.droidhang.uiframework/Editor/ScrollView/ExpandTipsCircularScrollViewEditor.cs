using UnityEngine;
using UnityEditor;

namespace DH.UIFramework.Editor
{
    [CustomEditor(typeof(ExpandTipsCircularScrollView))]
    public class ExpandTipsCircularScrollViewEditor : UICircularScrollViewEditor
    {
        static readonly GUIContent m_TipsSpacingLabel = new GUIContent("Tip Spacing", "tip物体相对于cell的间距");

        protected SerializedProperty m_TipsSpacingProp;

        protected ExpandTipsCircularScrollView MTipsLoopScrollView;
        
        protected override void OnEnable()
        {
            base.OnEnable();
            
            m_TipsSpacingProp = serializedObject.FindProperty("m_TipsSpacing");
           
            MTipsLoopScrollView = (ExpandTipsCircularScrollView)target;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            
            EditorGUILayout.PropertyField(m_TipsSpacingProp, m_TipsSpacingLabel);
            
            if (serializedObject.ApplyModifiedProperties() || m_HavePropertiesChanged)
            {
                m_HavePropertiesChanged = false;
                EditorUtility.SetDirty(target);
            }
        }
    }
}
