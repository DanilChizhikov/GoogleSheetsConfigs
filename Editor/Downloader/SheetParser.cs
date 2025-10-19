using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class SheetParser
	{
		public List<object> Parse(ScriptableSheet sheet, IList<IList<object>> values)
		{
			if (values == null ||
				values.Count <= 1)
			{
				return new List<object>();
			}

			List<string> headers = values[0].Select(v => v?.ToString() ?? "").ToList();
			Type configType = sheet.ConfigType;
			var configs = new List<object>();

			for (int i = 1; i < values.Count; i++)
			{
				IList<object> row = values[i];
				if (row.All(c => string.IsNullOrEmpty(c?.ToString())))
				{
					continue;
				}

				object instance = Activator.CreateInstance(configType);
				IReadOnlyList<ColumnMember> members = ColumnMemberCache.Get(configType);

				foreach (var member in members)
				{
					int colIndex = headers.FindIndex(h => h.Equals(member.ColumnName, StringComparison.OrdinalIgnoreCase));
					if (colIndex < 0 || colIndex >= row.Count)
					{
						continue;
					}

					string value = row[colIndex]?.ToString();
					if (string.IsNullOrEmpty(value))
					{
						continue;
					}

					try
					{
						object converted = ValueConvertorUtility.Convert(value, member.ValueType);
						member.SetValue(instance, converted);
					}
					catch (Exception ex)
					{
						Debug.LogWarning($"[{sheet.SheetName}] row {i + 1}, col '{member.ColumnName}': {ex.Message}");
					}
				}

				configs.Add(instance);
			}

			return configs;
		}
	}
}