using UnityEditor;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	[CustomEditor(typeof(GoogleSheetSettings))]
	internal sealed class GoogleSheetSettingsEditor : UnityEditor.Editor
	{
		private const string ApplicationNamePropertyName = "_applicationName";
		private const string ClientSecretPropertyName = "_clientSecret";
		
		private SerializedProperty _applicationName;
		private SerializedProperty _clientSecret;

		private void OnEnable()
		{
			_applicationName = serializedObject.FindProperty(ApplicationNamePropertyName);
			_clientSecret = serializedObject.FindProperty(ClientSecretPropertyName);
		}
		
		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			
			SerializedProperty iterator = serializedObject.GetIterator();
			bool enterChildren = true;
			while (iterator.NextVisible(enterChildren))
			{
				enterChildren = false;
				if (iterator.displayName.Equals(_applicationName.displayName))
				{
					EditorGUILayout.HelpBox("Application name for Google Sheets API", MessageType.Info, true);
					EditorGUILayout.PropertyField(iterator, true);
				}
				else if(iterator.displayName.Equals(_clientSecret.displayName))
				{
					iterator.stringValue = EditorGUILayout.PasswordField(iterator.displayName, iterator.stringValue);
				}
				else
				{
					EditorGUILayout.PropertyField(iterator, true);
				}
			}

			using (new EditorGUILayout.VerticalScope("Box"))
			{
				DrawConnectionStatus();
				using (new EditorGUI.DisabledGroupScope(GoogleSheetService.IsAuthed))
				{
					if (GUILayout.Button("Connect to Google"))
					{
						GoogleSheetService.AuthGoogle();
					}
				}
			}
			
			serializedObject.ApplyModifiedProperties();
		}
		
		private void DrawConnectionStatus()
		{
			EditorGUILayout.BeginHorizontal();
			
			Color circleColor = GoogleSheetService.IsAuthed ? Color.green : Color.red;
			float size = 12f;
			
			Rect rect = EditorGUILayout.GetControlRect(false, size);
			rect.width = size;
			rect.height = size;
			EditorGUI.DrawRect(rect, circleColor);
			
			GUILayout.Space(4f);
			
			string statusText = GoogleSheetService.IsAuthed ? "Is Connected" : "Not Connected";
			EditorGUILayout.LabelField(statusText, EditorStyles.boldLabel);

			EditorGUILayout.EndHorizontal();
		}

		private void OnDisable()
		{
			_applicationName = null;
			_clientSecret = null;
		}
	}
}