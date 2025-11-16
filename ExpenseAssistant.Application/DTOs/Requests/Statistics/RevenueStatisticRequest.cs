using System.ComponentModel.DataAnnotations;

namespace ExpenseAssistant.Application.DTOs.Requests.Statistics
{
    public class RevenueStatisticRequest
    {
        [DataType(DataType.Date)]
        public string? FromDate { get; set; }

        [DataType(DataType.Date)]
        public string? ToDate { get; set; }

        public RevenuePeriodType PeriodType { get; set; } = RevenuePeriodType.Daily;
    }

    public enum RevenuePeriodType
    {
        Daily,
        Weekly,
        Monthly,
        Yearly
    }
}

