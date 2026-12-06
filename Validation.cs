using System;

namespace Attendance
{
    /// <summary>Спільні перевірки вхідних даних (виокремлено рефакторингом у ЛР3).</summary>
    internal static class Validation
    {
        internal static string RequireText(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(name + " не може бути порожнім", name);
            return value.Trim();
        }
    }
}
