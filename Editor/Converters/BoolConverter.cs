using System;

namespace DTech.GoogleSheetsConfigs.Editor
{
    internal sealed class BoolConverter : ValueConverter<bool>
    {
        public override object Convert(string input, Type type)
        {
            bool.TryParse(input, out bool result);
            return result;
        }
    }
}