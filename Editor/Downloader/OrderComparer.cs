using System.Collections.Generic;
using System.Reflection;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class OrderComparer : IComparer<ScriptableSheet>
	{
		public int Compare(ScriptableSheet x, ScriptableSheet y)
		{
			var xOrderAttr = x.GetType().GetCustomAttribute<SheetOrderAttribute>();
			var yOrderAttr = y.GetType().GetCustomAttribute<SheetOrderAttribute>();

			int xOrder = xOrderAttr?.Order ?? int.MaxValue;
			int yOrder = yOrderAttr?.Order ?? int.MaxValue;

			return xOrder.CompareTo(yOrder);
		}
	}
}