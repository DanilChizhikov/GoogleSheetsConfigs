using System;

namespace DTech.GoogleSheetsConfigs.Editor
{
    internal sealed class StringConverter : ValueConverter<string>
    {
        public override object Convert(string input, Type type)
        {
            return string.IsNullOrEmpty(input) ? string.Empty : input;
        }
    }
}