namespace ExpenseAssistant.Application.Queries.Expense
{
    public class ExportTransactionHistoryQuery : IRequest<byte[]>
    {
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public ExportTransactionHistoryQuery(string? startDate, string? endDate)
        {
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}
