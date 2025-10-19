using System;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal abstract class ColumnMember
	{
		private readonly ColumnAttribute _attribute;
			
		public abstract Type ValueType { get; }
		public string ColumnName => _attribute.ColumnName;

		public ColumnMember(ColumnAttribute attribute)
		{
			_attribute = attribute;
		}
			
		public abstract void SetValue(object instance, object value);
	}
}