namespace DTech.GoogleSheetsConfigs
{
	public readonly struct SheetConfigValidationResult
	{
		public bool IsValid { get; }
		public string Error { get; }

		public SheetConfigValidationResult(bool isValid, string error)
		{
			IsValid = isValid;
			Error = error;
		}
	}
}