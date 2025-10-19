using System;
using System.Globalization;

namespace DTech.GoogleSheetsConfigs.Editor
{
    internal sealed class FloatConverter : ValueConverter<float>
    {
        public override object Convert(string input, Type type)
        {
            var ci = (CultureInfo)CultureInfo.CurrentCulture.Clone();
            ci.NumberFormat.CurrencyDecimalSeparator = ".";
            float.TryParse(input, NumberStyles.Any, ci, out float result);
            return result;
        }

        public override string Convert(object input)
        {
            var ci = (CultureInfo)CultureInfo.CurrentCulture.Clone();
            ci.NumberFormat.CurrencyDecimalSeparator = ".";
            return ((float)input).ToString(ci);
        }
    }
}