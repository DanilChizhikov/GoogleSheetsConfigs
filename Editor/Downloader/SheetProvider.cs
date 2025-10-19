using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal static class SheetProvider
	{
		private static readonly OrderComparer _comparer = new();

		public static IReadOnlyList<ScriptableSheet> GetOrderedSheets()
		{
			List<ScriptableSheet> result = new();
			string[] guids = AssetDatabase.FindAssets($"t:{nameof(ScriptableObject)}");
			foreach (string guid in guids)
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				var scriptableObject = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
				if (scriptableObject is ScriptableSheet sheet)
				{
					result.Add(sheet);
				}
			}

			result.Sort(_comparer);
			return result;
		}
	}
}