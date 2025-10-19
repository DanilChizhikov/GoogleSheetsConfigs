using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class RowConverter
	{
		private readonly List<string> _headers;
		private readonly List<TypeInfo> _typeInfos;

		public RowConverter()
		{
			_headers = new List<string>();
			_typeInfos = new List<TypeInfo>();
		}

		public IReadOnlyList<object> Convert(List<List<object>> table, Type outObjectType)
		{
			var result = new List<object>();
			_headers.Clear();
			_headers.AddRange(table[0].Cast<string>());
			for (int i = 1; i < table.Count; i++)
			{
				object item = GetParsedObject(table[i], outObjectType);
				if (item != null)
				{
					result.Add(item);
				}
			}

			return result;
		}

		private object GetParsedObject(IList<object> values, Type outputType)
		{
			var typeInfo = GetTypeInfo(outputType);
			object item = Activator.CreateInstance(outputType);
			bool isSetup = false;

			if (typeInfo.Fields != null &&
				typeInfo.Fields.Count > 0)
			{

				foreach (var field in typeInfo.Fields)
				{
					if (field.Value.ValueIndex < values.Count)
					{
						object value = ValueConvertorUtility.Convert(values[field.Value.ValueIndex].ToString(), field.Key.FieldType);
						if (value != null)
						{
							field.Key.SetValue(item, value);
							isSetup = true;
						}
					}
				}

			}

			if (typeInfo.DataFields != null &&
				typeInfo.DataFields.Count > 0)
			{
				foreach (var field in typeInfo.DataFields)
				{
					var dataObj = GetParsedObject(values, field.FieldType);
					if (dataObj != null)
					{
						field.SetValue(item, dataObj);
						isSetup = true;
					}
				}
			}

			return isSetup ? item : null;
		}

		private TypeInfo GetTypeInfo(Type type)
		{
			var typeInfo = _typeInfos.FirstOrDefault(x => x.Type == type);
			if (typeInfo != null)
			{
				return typeInfo;
			}

			typeInfo = new TypeInfo(type, new List<KeyValuePair<FieldInfo, ColumnAttribute>>(), new List<FieldInfo>());
			IEnumerable<FieldInfo> fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
				.Where(f => f.IsDefined(typeof(ColumnAttribute), false));

			foreach (FieldInfo field in fields)
			{
				var attribute = (ColumnAttribute)Attribute.GetCustomAttribute(field, typeof(ColumnAttribute));
				if (_headers.Contains(attribute.ColumnName))
				{
					attribute.ValueIndex = _headers.IndexOf(attribute.ColumnName);
					typeInfo.Fields.Add(new KeyValuePair<FieldInfo, ColumnAttribute>(field, attribute));
				}
			}

			_typeInfos.Add(typeInfo);
			return typeInfo;
		}

		private sealed class TypeInfo
		{
			public readonly Type Type;
			public readonly List<KeyValuePair<FieldInfo, ColumnAttribute>> Fields;
			public readonly List<FieldInfo> DataFields;

			public TypeInfo(Type type, List<KeyValuePair<FieldInfo, ColumnAttribute>> fields, List<FieldInfo> dataFields)
			{
				Type = type;
				Fields = fields;
				DataFields = dataFields;
			}
		}
	}
}