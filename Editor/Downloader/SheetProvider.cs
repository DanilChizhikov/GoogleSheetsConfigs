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
			string[] guids = AssetDatabase.FindAssets($"t:{nameof(ScriptableSheet)}");
			foreach (string guid in guids)
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				var sheet = AssetDatabase.LoadAssetAtPath<ScriptableSheet>(path);
				if (sheet != null)
				{
					result.Add(sheet);
				}
			}

			result.Sort(_comparer);
			return result;
		}
	}
}