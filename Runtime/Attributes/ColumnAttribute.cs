using System;

namespace DTech.GoogleSheetsConfigs
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class ColumnAttribute : Attribute
	{
		public string ColumnName { get; }

		public int ValueIndex { get; set; }
		
		public ColumnAttribute(string columnName)
		{
			ColumnName = columnName;
		}
	}
}