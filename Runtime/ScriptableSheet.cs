using System;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs
{
	public abstract class ScriptableSheet : ScriptableObject
	{
		[field: SerializeField] public string TableId { get; private set; }
		[field: SerializeField] public string SheetName { get; private set; }

		#if UNITY_EDITOR
		internal abstract Type ConfigType { get; }
		#endif
	}

	public abstract class ScriptableSheet<TConfig> : ScriptableSheet
	{
		[SerializeField] private TConfig[] _configs = Array.Empty<TConfig>();
		
		public int Count => _configs.Length;
		public TConfig this[int index] => _configs[index];
		
		#if UNITY_EDITOR
		internal override Type ConfigType => typeof(TConfig);
		
		internal void SetConfigs(TConfig[] configs)
		{
			SheetConfigValidationResult result = ValidateConfigs(configs);
			if (!result.IsValid)
			{
				Debug.LogError(result.Error);
				return;
			}

			_configs = configs;
			UnityEditor.EditorUtility.SetDirty(this);
		}
		#endif
		
		protected virtual SheetConfigValidationResult ValidateConfigs(TConfig[] configs)
		{
			return new SheetConfigValidationResult(true, string.Empty);
		}
	}
}