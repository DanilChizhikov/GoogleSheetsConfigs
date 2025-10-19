using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class GoogleSheetWindow : EditorWindow
	{
		private const string AssetFolder = "Assets/Resources";
		
		private readonly List<ScriptableSheet> _sheets = new();
		
		private GoogleSheetSettings _settings;
		private Vector2 _scrollPosition;

		[MenuItem("Window/DTech/Google Sheets Configs")]
		private static void ShowWindow()
		{
			var window = GetWindow<GoogleSheetWindow>("Google Sheets Configs");
			window.Show();
		}
		
		private void OnGUI()
		{
			if (_settings == null)
			{
				EditorGUILayout.HelpBox($"Not found {nameof(GoogleSheetSettings)}!", MessageType.Error);
				if (GUILayout.Button($"Create {nameof(GoogleSheetSettings)}"))
				{
					GoogleSheetSettings settings = CreateInstance<GoogleSheetSettings>();
					if (!AssetDatabase.IsValidFolder(AssetFolder))
					{
						AssetDatabase.CreateFolder("Assets", "Resources");
					}
					
					string assetPath = $"{AssetFolder}/{nameof(GoogleSheetSettings)}.asset";
					AssetDatabase.CreateAsset(settings, assetPath);
					AssetDatabase.Refresh();
					EditorUtility.FocusProjectWindow();
					Selection.activeObject = settings;
					_settings = settings;
				}
				
				return;
			}

			using var scope = new EditorGUILayout.ScrollViewScope(_scrollPosition);
			
			foreach (var sheet in _sheets)
			{
				EditorGUILayout.ObjectField(sheet, typeof(ScriptableSheet), false);
			}
			
			_scrollPosition = scope.scrollPosition;

			using (new EditorGUI.DisabledGroupScope(_sheets.Count <= 0))
			{
				if (GUILayout.Button("Update All"))
				{
					foreach (var sheet in _sheets)
					{
						new SheetUpdater(sheet).Update();
					}
				}
			}
		}

		private void OnEnable()
		{
			_settings = GoogleSheetSettings.Instance;
			_sheets.Clear();
			_sheets.AddRange(SheetProvider.GetOrderedSheets());
		}
	}
}