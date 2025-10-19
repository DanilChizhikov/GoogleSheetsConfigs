using System;

namespace DTech.GoogleSheetsConfigs
{
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class ColumnAttribute : Attribute
	{
		public string ColumnName { get; }
		
		public ColumnAttribute(string columnName)
		{
			ColumnName = columnName;
		}
	}
}