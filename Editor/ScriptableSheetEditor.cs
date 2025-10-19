using UnityEditor;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	[CustomEditor(typeof(ScriptableSheet), true)]
	public class ScriptableSheetEditor : UnityEditor.Editor
	{
		private const string TableIdPropertyName = "<TableId>k__BackingField";
		private const string SheetNamePropertyName = "<SheetName>k__BackingField";

		private SheetUpdater _updater;
		
		private SerializedProperty _tableId;
		private SerializedProperty _sheetName;
		
		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			EditorGUILayout.BeginVertical("box");
			
			EditorGUILayout.PropertyField(_tableId);
			EditorGUILayout.PropertyField(_sheetName);
			
			if (GUILayout.Button("Update"))
			{
				_updater.Update();
			}
			
			EditorGUILayout.EndVertical();
			EditorGUILayout.Space();
			
			SerializedProperty iterator = serializedObject.GetIterator();
			bool enterChildren = true;
			while (iterator.NextVisible(enterChildren))
			{
				enterChildren = false;
				if (iterator.displayName.Equals(_tableId.displayName) ||
					iterator.displayName.Equals(_sheetName.displayName))
				{
					continue;
				}
				
				EditorGUILayout.PropertyField(iterator, true);
			}
			
			serializedObject.ApplyModifiedProperties();
		}

		protected virtual void OnEnable()
		{
			_tableId = serializedObject.FindProperty(TableIdPropertyName);
			_sheetName = serializedObject.FindProperty(SheetNamePropertyName);
			_updater = new SheetUpdater((ScriptableSheet)target);
		}
	}
}