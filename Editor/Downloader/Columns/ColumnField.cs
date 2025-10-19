using System;
using System.Reflection;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class ColumnField : ColumnMember
	{
		private readonly FieldInfo _fieldInfo;
			
		public override Type ValueType => _fieldInfo.FieldType;
			
		public ColumnField(ColumnAttribute attribute, FieldInfo fieldInfo) : base(attribute)
		{
			_fieldInfo = fieldInfo;
		}
			
		public override void SetValue(object instance, object value)
		{
			_fieldInfo.SetValue(instance, value);
		}
	}
}