using System;

namespace DTech.GoogleSheetsConfigs.Editor
{
    internal sealed class IntConverter : ValueConverter<int>
    {
        public override object Convert(string input, Type type)
        {
            int.TryParse(input, out int result);
            return result;
        }
    }
}