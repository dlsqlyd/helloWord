using UnityEngine;
using UnityEditor;

namespace DH.UIFramework.Editor
{
    [CustomEditor(typeof(GroupExpandCircularScrollView))]
    public class GroupExpandCircularScrollViewEditor : UICircularScrollViewEditor
    {
        static readonly GUIContent m_IsExpandLabel = new GUIContent("默认展开", "是否默认展开button");
        static readonly GUIContent m_ExpandButtonLabel = new GUIContent("默认展开", "是否默认展开button");
        static readonly GUIContent m_HasExpandTipLabel = new GUIContent("有展开tip", "是否需要展开tip的ob");
        static readonly GUIContent m_TipsSpacingLabel = new GUIContent("Tip Spacing", "tip物体相对于cell的间距");

        protected SerializedProperty m_IsExpandProp;
        protected SerializedProperty m_ExpandButtonProp;
        protected SerializedProperty m_TipsSpacingProp;
        protected SerializedProperty m_HasExpandTipProp;

        protected GroupExpandCircularScrollView m_GroupCircularScrollView;
        
        protected override void OnEnable()
        {
            base.OnEnable();
            
            m_IsExpandProp = serializedObject.FindProperty("m_IsExpand");
            m_ExpandButtonProp = serializedObject.FindProperty("m_ExpandButton");
            m_HasExpandTipProp = serializedObject.FindProperty("m_HasExpandTip");
            m_TipsSpacingProp = serializedObject.FindProperty("m_TipsSpacing");
            
            m_GroupCircularScrollView = (GroupExpandCircularScrollView)target;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            
            EditorGUILayout.PropertyField(m_IsExpandProp, m_IsExpandLabel);

            if (Application.isPlaying)
            {
                EditorGUILayout.PropertyField(m_ExpandButtonProp, m_ExpandButtonLabel);
            } 
            
            EditorGUILayout.PropertyField(m_HasExpandTipProp, m_HasExpandTipLabel);

            if (m_HasExpandTipProp.boolValue)
            {
                EditorGUILayout.PropertyField(m_TipsSpacingProp, m_TipsSpacingLabel);
            }
            
            if (serializedObject.ApplyModifiedProperties() || m_HavePropertiesChanged)
            {
                m_HavePropertiesChanged = false;
                EditorUtility.SetDirty(target);
            }
        }

        protected override void ShowInverseProp()
        {
        }

        protected override void ShowAutoScrollProp()
        {
        }
    }
}
