using System.Globalization;

namespace dp32trans.Models
{
    public static class Dp32Extensions
    {
        public static string AsHexCode(this uint cell)
        {
            var hex = cell.ToString("X", CultureInfo.InvariantCulture)
                .PadLeft(8, '0');

            return $"{hex.Substring(0, 4)}_{hex.Substring(4)}";
        }

        public static T ToType<T>(this object? obj) where T : class
        {
            if (obj == null) return null;
            return obj as T ?? throw new InvalidOperationException($"{obj.GetType()} can't be converted to {typeof(T)}");
        }
    }
}
