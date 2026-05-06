using System.Globalization;

namespace AppLongChemFarm.Views
{
    /// <summary>
    /// Принимает X, Y, Size и собирает Rect для AbsoluteLayout.LayoutBounds.
    /// </summary>
    public sealed class PillBoundsConverter : IMultiValueConverter
    {
        public object Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values is null || values.Length < 3) return Rect.Zero;
            double x = ToDouble(values[0]);
            double y = ToDouble(values[1]);
            double s = ToDouble(values[2]);
            return new Rect(x, y, s, s);
        }

        public object[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();

        private static double ToDouble(object? v) =>
            v is null ? 0 : System.Convert.ToDouble(v, CultureInfo.InvariantCulture);
    }

    public sealed class InvertBoolConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is bool b ? !b : value!;

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is bool b ? !b : value!;
    }
}
