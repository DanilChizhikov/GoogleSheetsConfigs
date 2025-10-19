using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using UnityEditor;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class SheetDownloader
	{
		private const string RangeTemplate = "{0}!A:AA";
		
		private static readonly OrderComparer _comparer = new OrderComparer();
		
		public async Task DownloadSheets()
		{
			using var cap = new TimeCap();
			GoogleSheetSettings instance = GoogleSheetSettings.Instance;
			if (instance == null)
			{
				Debug.LogError($"{nameof(GoogleSheetSettings)} is not found!");
				return;
			}
			
			GoogleSheetService.AuthGoogle();
			await cap.WaitIfNecessaryAsync();
			IReadOnlyList<ScriptableSheetBase> sheets = GetOrderedSheets();
			await cap.WaitIfNecessaryAsync();
			for (int i = 0; i < sheets.Count; i++)
			{
				await cap.WaitIfNecessaryAsync();
				ScriptableSheetBase sheet = sheets[i];
				try
				{
					bool result = await TryUpdate(sheet);
					if (!result)
					{
						Debug.LogError($"Sheet [{sheet.name}] is not updated");
					}
				}
				catch (Exception exception)
				{
					Debug.LogError($"Could not load sheet [{sheet.name}] with exception: {exception}");
				}
			}
		}

		private static IReadOnlyList<ScriptableSheetBase> GetOrderedSheets()
		{
			var result = new List<ScriptableSheetBase>();
			SetSheets(result);
			result.Sort(_comparer);
			return result;
		}

		private static void SetSheets(List<ScriptableSheetBase> sheets)
		{
			sheets.Clear();
			string[] guids = AssetDatabase.FindAssets($"t:{nameof(ScriptableSheetBase)}");
			foreach (string guid in guids)
			{
				string sheetPath = AssetDatabase.GUIDToAssetPath(guid);
				var sheet = AssetDatabase.LoadAssetAtPath<ScriptableSheetBase>(sheetPath);
				sheets.Add(sheet);
			}
		}

		private async Task<bool> TryUpdate(ScriptableSheetBase sheet)
		{
			IReadOnlyList<ColumnField> fields = GetColumnFields(sheet);
			string range = string.Format(RangeTemplate, sheet.SheetName);
			SpreadsheetsResource.ValuesResource.GetRequest request = GoogleSheetService.GetValuesRequest(sheet.TableId, range);
			IList<IList<object>> result;
			try
			{
				ValueRange response = await request.ExecuteAsync();
				result = response.Values;
			}
			catch (Exception exception)
			{
				Debug.LogError($"Could not load sheet [{sheet.TableId}] with exception: {exception}");
				return false;
			}

			if (result == null ||
				result.Count <= 1)
			{
				Debug.LogWarning($"Sheet {sheet.SheetName} is empty or contains only headers");
				return false;
			}

			try
			{
				List<string> headers = result[0].Cast<string>().ToList();
				for (int rowIndex = 1; rowIndex < result.Count; rowIndex++)
				{
					IList<object> rows = result[rowIndex];
					for (int colIndex = 0; colIndex < Math.Min(rows.Count, headers.Count); colIndex++)
					{
						string columnName = headers[colIndex];
						string cellValue = rows[colIndex]?.ToString();
						ColumnField field = fields.FirstOrDefault(f => f.ColumnName == columnName);
						if (field != null && !string.IsNullOrEmpty(cellValue))
						{
							try
							{
								object convertedValue = ValueConvertorUtility.Convert(cellValue, field.ValueType);
								field.SetValue(convertedValue);
							}
							catch (Exception ex)
							{
								Debug.LogError($"Error setting value '{cellValue}' to column '{columnName}': {ex.Message}");
								return false;
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogError($"Could not update sheet [{sheet.TableId}] with exception: {exception}");
				return false;
			}
			
			EditorUtility.SetDirty(sheet);

			return true;
		}

		private static IReadOnlyList<ColumnField> GetColumnFields(ScriptableSheetBase sheet)
		{
			const BindingFlags Flags = BindingFlags.FlattenHierarchy | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
			FieldInfo[] fields = sheet.GetType().GetFields(Flags);
			var result = new List<ColumnField>();
			foreach (FieldInfo field in fields)
			{
				var attribute = field.GetCustomAttribute<ColumnAttribute>();
				if (attribute == null)
				{
					continue;
				}

				var columnField = new ColumnField(field, attribute, sheet);
				result.Add(columnField);
			}
			
			return result;
		}
		
		private sealed class ColumnField
		{
			private readonly FieldInfo _field;
			private readonly ColumnAttribute _attribute;
			private readonly object _source;

			public Type ValueType => _field.FieldType;
			public string ColumnName => _attribute.ColumnName;

			public ColumnField(FieldInfo field, ColumnAttribute attribute, object source)
			{
				_field = field;
				_attribute = attribute;
				_source = source;
			}

			public void SetValue(object value)
			{
				_field.SetValue(_source, value);
			}
		}
	}
}