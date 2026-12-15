#if UNITY_EDITOR && UNITY_2018_3_OR_NEWER
namespace UIWidgets
{
	using UnityEditor;
	using UnityEngine;

	/// <summary>
	/// Project settings.
	/// </summary>
	[InitializeOnLoad]
	public static class ProjectSettings
	{
		static ProjectSettings()
		{
			
		}

		class Styles
		{
			private Styles()
			{
			}

			/// <summary>
			/// TextMeshPro label.
			/// </summary>
			public static GUIContent TMProLabel = new GUIContent("TextMeshPro Support");

			/// <summary>
			/// DataBind label.
			/// </summary>
			public static GUIContent DataBindLabel = new GUIContent("Data Bind for Unity Support");

			/// <summary>
			/// I2Localization label.
			/// </summary>
			public static GUIContent I2LocalizationLabel = new GUIContent("I2 Localization Support");
		}

		static string TMProStatus
		{
			get
			{
				return "Disabled";
			}
		}

		static GUILayoutOption[] nameOptions = new GUILayoutOption[] { GUILayout.Width(170) };

		static GUILayoutOption[] statusOptions = new GUILayoutOption[] { GUILayout.Width(200) };

		static void TMProBlock()
		{
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField(Styles.TMProLabel, nameOptions);
			EditorGUILayout.LabelField(TMProStatus, statusOptions);

			EditorGUILayout.EndHorizontal();
		}

		static string DataBindStatus
		{
			get
			{
				return "Disabled";
			}
		}

		static void DataBindBlock()
		{
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField(Styles.DataBindLabel, nameOptions);
			EditorGUILayout.LabelField(DataBindStatus, statusOptions);
			EditorGUILayout.EndHorizontal();
		}

		static string I2LocalizationStatus
		{
			get
			{
				return "Disabled";
			}
		}

		static void I2LocalizationBlock()
		{
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField(Styles.I2LocalizationLabel, nameOptions);
			EditorGUILayout.LabelField(I2LocalizationStatus, statusOptions);
			
			EditorGUILayout.EndHorizontal();
		}

		/// <summary>
		/// Create settings provider.
		/// </summary>
		/// <returns>Settings provider.</returns>
		[SettingsProvider]
		public static SettingsProvider CreateSettingsProvider()
		{
			var provider = new SettingsProvider("Project/New UI Widgets", SettingsScope.Project)
			{
				guiHandler = (searchContext) =>
				{
					TMProBlock();
					DataBindBlock();
					I2LocalizationBlock();
				},

				keywords = SettingsProvider.GetSearchKeywordsFromGUIContentProperties<Styles>(),
			};

			return provider;
		}
	}
}
#endif