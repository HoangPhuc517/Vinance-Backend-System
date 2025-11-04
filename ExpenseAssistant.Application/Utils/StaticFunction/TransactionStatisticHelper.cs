namespace ExpenseAssistant.Application.Utils.StaticFunction
{
    public static class TransactionStatisticHelper
    {
        /// <summary>
        /// Chia khoảng thời gian thành các ngày (Daily).
        /// </summary>
        public static IEnumerable<(DateTimeOffset Start, DateTimeOffset End, int Index)> SplitIntoDays(DateTimeOffset start, DateTimeOffset end)
        {
            var index = 0;
            var current = start;

            while (current <= end)
            {
                var dayEnd = current.AddDays(1);
                var currentEnd = dayEnd > end ? end : dayEnd;

                yield return (current, currentEnd, index);
                index++;

                current = current.AddDays(1);
            }
        }

        /// <summary>
        /// Chia khoảng thời gian thành các tuần (7 ngày mỗi tuần), chỉ tính theo ngày.
        /// </summary>
        public static IEnumerable<(DateTimeOffset Start, DateTimeOffset End, int Index)> SplitIntoWeeks(DateTimeOffset start, DateTimeOffset end)
        {
            var index = 0;
            var currentStart = start;

            while (currentStart <= end)
            {
                var currentEnd = currentStart.AddDays(6);
                if (currentEnd > end)
                    currentEnd = end;

                yield return (currentStart, currentEnd, index);
                index++;

                currentStart = currentEnd.AddDays(1);
            }
        }

        /// <summary>
        /// Chia khoảng thời gian thành các tháng (theo lịch, chỉ tính theo ngày).
        /// </summary>
        public static IEnumerable<(DateTimeOffset Start, DateTimeOffset End, int Index)> SplitIntoMonths(DateTimeOffset start, DateTimeOffset end)
        {
            var index = 0;
            var currentStart = start;

            while (currentStart <= end)
            {
                var daysInMonth = DateTime.DaysInMonth(currentStart.Year, currentStart.Month);
                var monthEnd = new DateTimeOffset(currentStart.Year, currentStart.Month, daysInMonth, 0, 0, 0, currentStart.Offset);

                var currentEnd = monthEnd > end ? end : monthEnd;

                yield return (currentStart, currentEnd, index);
                index++;

                // Sang tháng kế tiếp (ngày 1)
                var nextMonth = currentStart.AddMonths(1);
                currentStart = new DateTimeOffset(nextMonth.Year, nextMonth.Month, 1, 0, 0, 0, nextMonth.Offset);
            }
        }
    }
}
