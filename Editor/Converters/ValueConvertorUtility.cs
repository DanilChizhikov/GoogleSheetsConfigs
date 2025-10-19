using System;
using System.Collections.Generic;
using UnityEditor;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal static class ValueConvertorUtility
	{
		private static IReadOnlyDictionary<Type, ValueConverter> Converters
		{
			get
			{
				IReadOnlyList<Type> types = GetConvertorTypes();
				var result = new Dictionary<Type, ValueConverter>(types.Count);
				for (int i = 0; i < types.Count; i++)
				{
					Type type = types[i];
					var converter = (ValueConverter)Activator.CreateInstance(type);
					if (converter != null)
					{
						result.TryAdd(converter.Type, converter);
					}
				}
				
				return result;
			}
		}
		
		public static object Convert(string input, Type type)
		{
			Type converterType = type;
			if (converterType.IsEnum)
			{
				converterType = typeof(Enum);
			}
			
			return Converters.TryGetValue(converterType, out ValueConverter converter) ? converter.Convert(input, type) : null;
		}
		
		private static IReadOnlyList<Type> GetConvertorTypes()
		{
			TypeCache.TypeCollection collection = TypeCache.GetTypesDerivedFrom<ValueConverter>();
			var result = new List<Type>();
			foreach (Type type in collection)
			{
				if (type.IsAbstract)
				{
					continue;
				}
				
				result.Add(type);
			}
			
			return result;
		}
	}
}