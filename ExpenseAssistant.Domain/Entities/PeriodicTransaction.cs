using ExpenseAssistant.Domain.Bases;

namespace ExpenseAssistant.Domain.Entities
{
    public class PeriodicTransaction : BaseEntity
    {
        public string Note { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset TransactionDate { get; set; }
        public string TypeOfPeriod { get; set; } = string.Empty; // Ví dụ: "Daily", "Weekly", "Monthly", "Yearly"
        public int NumberOfPeriods { get; set; } // Số khoảng thời gian giữa các lần lặp, ví dụ: mỗi 2 tuần, mỗi 3 tháng
        public List<DayOfWeek> DayOfWeeks { get; set; } = new List<DayOfWeek>(); // Nullable để hỗ trợ các loại chu kỳ không cần ngày trong tuần
        public DateTimeOffset? EndDate { get; set; } // Thời gian kết thúc lặp chu kỳ, Nullable để hỗ trợ chu kỳ lặp vô hạn
        public int? NumberOfRepetitions { get; set; } // Số lần lặp chu kỳ, Nullable để hỗ trợ chu kỳ lặp vô hạn
        public int CurrentRepetitionCount { get; set; } = 0; // Đếm số lần đã lặp chu kỳ
        public bool IsActive { get; set; }
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public Guid WalletId { get; set; }
        public User User { get; set; } = null!;

        // Ví dụ lặp số lần nhất định:
        // ------------THÁNG------------
        //
        // Bắt đầu: 01/01/2024, Hàng tháng, Số lần: 3
        // Tạo giao dịch vào: 01/01/2024, 01/02/2024, 01/03/2024
        // TypeOfPeriod = "Monthly",
        // NumberOfPeriods = 1,
        // DayOfWeek = null,
        // EndDate = null
        // NumberOfRepetitions = 3
        //
        // ------------TUẦN------------
        // Bắt đầu: 01/01/2024 (Thứ Hai), Hàng tuần, Số lần: 4
        // Tạo giao dịch vào: 01/01/2024, 08/01/2024, 15/01/2024, 22/01/2024
        // TypeOfPeriod = "Weekly",
        // NumberOfPeriods = 1,
        // DayOfWeek = Monday,
        // EndDate = null
        // NumberOfRepetitions = 4

        // Ví dụ lặp đến ngày kết thúc:
        // Bắt đầu: 01/01/2024, Hàng tháng, Kết thúc: 01/04/2024
        // Tạo giao dịch vào: 01/01/2024, 01/02/2024, 01/03/2024
        // TypeOfPeriod = "Monthly",
        // NumberOfPeriods = 1,
        // DayOfWeek = null,
        // EndDate = 01/04/2024
        // NumberOfRepetitions = null

        // Ví dụ lặp vô hạn:
        // Bắt đầu: 01/01/2024, Hàng tháng
        // Tạo giao dịch vào: 01/01/2024, 01/02/2024, 01/03/2024, ...
        // TypeOfPeriod = "Monthly",
        // NumberOfPeriods = 1,
        // DayOfWeek = null,
        // EndDate = null
        // NumberOfRepetitions = null
    }
}
