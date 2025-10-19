using System;
using System.Collections.Generic;
using System.Linq;
using Google.Apis.Sheets.v4.Data;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class GoogleSheetFetcher
	{
		private const string RangeTemplate = "{0}!A:AA";

		private readonly ScriptableSheet _sheet;

		public GoogleSheetFetcher(ScriptableSheet sheet)
		{
			_sheet = sheet;
		}

		public IList<IList<object>> Fetch()
		{
			string safeName = _sheet.SheetName;
			if (safeName.Any(ch => !char.IsLetterOrDigit(ch) && ch != '_'))
			{
				safeName = $"'{safeName}'";
			}

			string range = string.Format(RangeTemplate, safeName);
			var request = GoogleSheetService.GetValuesRequest(_sheet.TableId, range);

			try
			{
				ValueRange response = request.Execute();
				return response.Values;
			}
			catch (Exception ex)
			{
				Debug.LogError($"Error fetching [{_sheet.SheetName}] → {ex.Message}");
				return null;
			}
		}
	}
}