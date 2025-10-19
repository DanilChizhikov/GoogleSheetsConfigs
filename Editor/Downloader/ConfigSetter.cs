using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class ConfigSetter
	{
		private const string SetConfigsMethodName = "SetConfigs";
		
		public void Apply(ScriptableSheet sheet, List<object> configs)
		{
			if (configs == null || configs.Count == 0)
			{
				return;
			}

			Type configType = sheet.ConfigType;
			Array array = Array.CreateInstance(configType, configs.Count);
			for (int i = 0; i < configs.Count; i++)
			{
				object config = configs[i];
				array.SetValue(config, i);
			}

			MethodInfo setMethod = sheet.GetType().GetMethod(SetConfigsMethodName, BindingFlags.Instance | BindingFlags.NonPublic);
			if (setMethod == null)
			{
				Debug.LogError($"[{sheet.name}] has no {SetConfigsMethodName}()");
				return;
			}

			setMethod.Invoke(sheet, new object[] { array });
		}
	}
}