using System;
using System.Collections.Generic;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class SheetUpdater
	{
		private readonly ScriptableSheet _sheet;
		private readonly GoogleSheetFetcher _fetcher;
		private readonly SheetParser _parser;
		private readonly ConfigSetter _setter;

		public SheetUpdater(ScriptableSheet sheet)
		{
			_sheet = sheet;
			_fetcher = new GoogleSheetFetcher(sheet);
			_parser = new SheetParser();
			_setter = new ConfigSetter();
		}

		public void Update()
		{
			GoogleSheetSettings settings = GoogleSheetSettings.Instance;
			if (settings == null)
			{
				Debug.LogError($"{nameof(GoogleSheetSettings)} not found!");
				return;
			}

			GoogleSheetService.AuthGoogle();
			try
			{
				IList<IList<object>> values = _fetcher.Fetch();
				if (values == null)
				{
					Debug.LogWarning($"[{_sheet.name}] → no data");
					return;
				}
						
				List<object> configs = _parser.Parse(_sheet, values);
				if (configs.Count == 0)
				{
					Debug.LogWarning($"[{_sheet.name}] → empty config list");
					return;
				}
						
				_setter.Apply(_sheet, configs);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Error updating [{_sheet.name}]: {ex}");
			}
		}
	}
}