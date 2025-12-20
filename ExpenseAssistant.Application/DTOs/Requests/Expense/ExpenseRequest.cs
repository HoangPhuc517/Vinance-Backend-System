namespace ExpenseAssistant.Application.DTOs.Requests.Expense
{
    public class ExpenseRequest
    {
        public CategoryType? CategoryType { get; set; } = null;
        public string? Keyword { get; set; } = null;
        public decimal? MinAmount { get; set; } = null;
        public decimal? MaxAmount { get; set; } = null;
        [DataType(DataType.Date)]
        public string? StartDate { get; set; } = null;
        [DataType(DataType.Date)]
        public string? EndDate { get; set; } = null;
        public Guid? CategoryId { get; set; } = null;
        public Guid? WalletId { get; set; } = null;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool? orderByDate { get; set; } = false;  
    }
}
