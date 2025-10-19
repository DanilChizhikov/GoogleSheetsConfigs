using System;

namespace DTech.GoogleSheetsConfigs.Editor
{
	public abstract class ValueConverter
	{
		public abstract Type Type { get; }
		
		public abstract object Convert(string input, Type type);
	}
	
	public abstract class ValueConverter<T> : ValueConverter
	{
		public sealed override Type Type => typeof(T);
		
		public virtual string Convert(object input) => ((T)input).ToString();
	}
}