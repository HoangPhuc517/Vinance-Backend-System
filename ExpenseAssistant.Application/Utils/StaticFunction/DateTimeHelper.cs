using System.Globalization;

namespace ExpenseAssistant.Application.Utils.StaticFunction
{
    public static class DateTimeHelper
    {
        private static readonly CultureInfo ViCulture = new("vi-VN");
        private const string Format = "dd/MM/yyyy";
        private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

        /// <summary>
        /// Chuyển chuỗi "dd/MM/yyyy" sang DateTimeOffset UTC.
        /// - Nếu null hoặc rỗng -> trả về null.
        /// - Nếu sai định dạng -> throw FormatException.
        /// </summary>
        public static DateTimeOffset? ParseToUtc(string? dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString))
                return null;

            if (!DateTime.TryParseExact(
                    dateString,
                    Format,     
                    ViCulture,
                    DateTimeStyles.None,
                    out var localDate))
            {
                throw new FormatException($"Ngày không đúng định dạng ({Format}): {dateString}");
            }

            return new DateTimeOffset(localDate, VietnamOffset).ToUniversalTime();
        }

        /// <summary>
        /// Chuyển DateTimeOffset UTC sang chuỗi "dd/MM/yyyy" theo múi giờ Việt Nam.
        /// </summary>
        public static string ToViDateString(DateTimeOffset date)
        {
            return date.ToOffset(VietnamOffset).ToString(Format, ViCulture);
        }
    }
}
