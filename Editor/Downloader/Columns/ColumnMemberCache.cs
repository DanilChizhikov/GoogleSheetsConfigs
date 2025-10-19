using System;
using System.Collections.Generic;
using System.Reflection;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal static class ColumnMemberCache
	{
		private const BindingFlags Flags = BindingFlags.FlattenHierarchy | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
		
		public static IReadOnlyList<ColumnMember> Get(Type configType)
		{
			var result = new List<ColumnMember>();
			SetFields(result, configType);
			SetProperties(result, configType);
			return result;
		}

		private static void SetFields(List<ColumnMember> members, Type configType)
		{
			FieldInfo[] fields = configType.GetFields(Flags);
			foreach (FieldInfo field in fields)
			{
				var attribute = field.GetCustomAttribute<ColumnAttribute>();
				if (attribute == null)
				{
					continue;
				}

				members.Add(new ColumnField(attribute, field));
			}
		}
		
		private static void SetProperties(List<ColumnMember> members, Type configType)
		{
			PropertyInfo[] properties = configType.GetProperties(Flags);
			foreach (PropertyInfo property in properties)
			{
				var attribute = property.GetCustomAttribute<ColumnAttribute>();
				if (attribute == null)
				{
					continue;
				}

				members.Add(new ColumnProperty(attribute, property));
			}
		}
	}
}