using System;
using System.Reflection;

namespace DTech.GoogleSheetsConfigs.Editor
{
	internal sealed class ColumnProperty : ColumnMember
	{
		private readonly PropertyInfo _propertyInfo;
			
		public override Type ValueType => _propertyInfo.PropertyType;
			
		public ColumnProperty(ColumnAttribute attribute, PropertyInfo propertyInfo) : base(attribute)
		{
			_propertyInfo = propertyInfo;
		}
			
		public override void SetValue(object instance, object value)
		{
			_propertyInfo.SetValue(instance, value);
		}
	}
}