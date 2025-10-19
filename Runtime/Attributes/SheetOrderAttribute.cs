using System;

namespace DTech.GoogleSheetsConfigs
{
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SheetOrderAttribute : Attribute
	{
		public int Order { get; }

		public SheetOrderAttribute(int order)
		{
			Order = order;
		}
	}
}