using System;

namespace DTech.GoogleSheetsConfigs
{
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
	public sealed class ColumnAttribute : Attribute
	{
		public string ColumnName { get; }
		
		public ColumnAttribute(string columnName)
		{
			ColumnName = columnName;
		}
	}
}