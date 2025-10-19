using UnityEngine;

namespace DTech.GoogleSheetsConfigs
{
	public abstract class ScriptableSheetBase : ScriptableObject
	{
		[field: SerializeField] public string TableId { get; private set; }
		[field: SerializeField] public string SheetName { get; private set; }

		public abstract SheetConfigValidationResult Validate();
	}
}